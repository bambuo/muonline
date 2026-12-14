# RDPipelineColorBlendStateAttachment

Inherits: RefCounted < Object

Pipeline color blend state attachment (used by RenderingDevice).

## Description

Controls how blending between source and destination fragments is performed when using RenderingDevice.

For reference, this is how common user-facing blend modes are implemented in Godot's 2D renderer:

Mix:

```gdscript
var attachment = RDPipelineColorBlendStateAttachment.new()
attachment.enable_blend = true
attachment.color_blend_op = RenderingDevice.BLEND_OP_ADD
attachment.src_color_blend_factor = RenderingDevice.BLEND_FACTOR_SRC_ALPHA
attachment.dst_color_blend_factor = RenderingDevice.BLEND_FACTOR_ONE_MINUS_SRC_ALPHA
attachment.alpha_blend_op = RenderingDevice.BLEND_OP_ADD
attachment.src_alpha_blend_factor = RenderingDevice.BLEND_FACTOR_ONE
attachment.dst_alpha_blend_factor = RenderingDevice.BLEND_FACTOR_ONE_MINUS_SRC_ALPHA
```

Add:

```gdscript
var attachment = RDPipelineColorBlendStateAttachment.new()
attachment.enable_blend = true
attachment.alpha_blend_op = RenderingDevice.BLEND_OP_ADD
attachment.color_blend_op = RenderingDevice.BLEND_OP_ADD
attachment.src_color_blend_factor = RenderingDevice.BLEND_FACTOR_SRC_ALPHA
attachment.dst_color_blend_factor = RenderingDevice.BLEND_FACTOR_ONE
attachment.src_alpha_blend_factor = RenderingDevice.BLEND_FACTOR_SRC_ALPHA
attachment.dst_alpha_blend_factor = RenderingDevice.BLEND_FACTOR_ONE
```

Subtract:

```gdscript
var attachment = RDPipelineColorBlendStateAttachment.new()
attachment.enable_blend = true
attachment.alpha_blend_op = RenderingDevice.BLEND_OP_REVERSE_SUBTRACT
attachment.color_blend_op = RenderingDevice.BLEND_OP_REVERSE_SUBTRACT
attachment.src_color_blend_factor = RenderingDevice.BLEND_FACTOR_SRC_ALPHA
attachment.dst_color_blend_factor = RenderingDevice.BLEND_FACTOR_ONE
attachment.src_alpha_blend_factor = RenderingDevice.BLEND_FACTOR_SRC_ALPHA
attachment.dst_alpha_blend_factor = RenderingDevice.BLEND_FACTOR_ONE
```

Multiply:

```gdscript
var attachment = RDPipelineColorBlendStateAttachment.new()
attachment.enable_blend = true
attachment.alpha_blend_op = RenderingDevice.BLEND_OP_ADD
attachment.color_blend_op = RenderingDevice.BLEND_OP_ADD
attachment.src_color_blend_factor = RenderingDevice.BLEND_FACTOR_DST_COLOR
attachment.dst_color_blend_factor = RenderingDevice.BLEND_FACTOR_ZERO
attachment.src_alpha_blend_factor = RenderingDevice.BLEND_FACTOR_DST_ALPHA
attachment.dst_alpha_blend_factor = RenderingDevice.BLEND_FACTOR_ZERO
```

Pre-multiplied alpha:

```gdscript
var attachment = RDPipelineColorBlendStateAttachment.new()
attachment.enable_blend = true
attachment.alpha_blend_op = RenderingDevice.BLEND_OP_ADD
attachment.color_blend_op = RenderingDevice.BLEND_OP_ADD
attachment.src_color_blend_factor = RenderingDevice.BLEND_FACTOR_ONE
attachment.dst_color_blend_factor = RenderingDevice.BLEND_FACTOR_ONE_MINUS_SRC_ALPHA
attachment.src_alpha_blend_factor = RenderingDevice.BLEND_FACTOR_ONE
attachment.dst_alpha_blend_factor = RenderingDevice.BLEND_FACTOR_ONE_MINUS_SRC_ALPHA
```

## Properties

BlendOperation | alpha_blend_op | 0
BlendOperation | color_blend_op | 0
BlendFactor | dst_alpha_blend_factor | 0
BlendFactor | dst_color_blend_factor | 0
bool | enable_blend | false
BlendFactor | src_alpha_blend_factor | 0
BlendFactor | src_color_blend_factor | 0
bool | write_a | true
bool | write_b | true
bool | write_g | true
bool | write_r | true

## Methods

void | set_as_mix()

---

## Property Descriptions

BlendOperation alpha_blend_op = 0 

- void set_alpha_blend_op(value: BlendOperation)
- BlendOperation get_alpha_blend_op()

The blend mode to use for the alpha channel.

---

BlendOperation color_blend_op = 0 

- void set_color_blend_op(value: BlendOperation)
- BlendOperation get_color_blend_op()

The blend mode to use for the red/green/blue color channels.

---

BlendFactor dst_alpha_blend_factor = 0 

- void set_dst_alpha_blend_factor(value: BlendFactor)
- BlendFactor get_dst_alpha_blend_factor()

Controls how the blend factor for the alpha channel is determined based on the destination's fragments.

---

BlendFactor dst_color_blend_factor = 0 

- void set_dst_color_blend_factor(value: BlendFactor)
- BlendFactor get_dst_color_blend_factor()

Controls how the blend factor for the color channels is determined based on the destination's fragments.

---

bool enable_blend = false 

- void set_enable_blend(value: bool)
- bool get_enable_blend()

If true, performs blending between the source and destination according to the factors defined in src_color_blend_factor, dst_color_blend_factor, src_alpha_blend_factor and dst_alpha_blend_factor. The blend modes color_blend_op and alpha_blend_op are also taken into account, with write_r, write_g, write_b and write_a controlling the output.

---

BlendFactor src_alpha_blend_factor = 0 

- void set_src_alpha_blend_factor(value: BlendFactor)
- BlendFactor get_src_alpha_blend_factor()

Controls how the blend factor for the alpha channel is determined based on the source's fragments.

---

BlendFactor src_color_blend_factor = 0 

- void set_src_color_blend_factor(value: BlendFactor)
- BlendFactor get_src_color_blend_factor()

Controls how the blend factor for the color channels is determined based on the source's fragments.

---

bool write_a = true 

- void set_write_a(value: bool)
- bool get_write_a()

If true, writes the new alpha channel to the final result.

---

bool write_b = true 

- void set_write_b(value: bool)
- bool get_write_b()

If true, writes the new blue color channel to the final result.

---

bool write_g = true 

- void set_write_g(value: bool)
- bool get_write_g()

If true, writes the new green color channel to the final result.

---

bool write_r = true 

- void set_write_r(value: bool)
- bool get_write_r()

If true, writes the new red color channel to the final result.

---

## Method Descriptions

void set_as_mix() 

Convenience method to perform standard mix blending with straight (non-premultiplied) alpha. This sets enable_blend to true, src_color_blend_factor to RenderingDevice.BLEND_FACTOR_SRC_ALPHA, dst_color_blend_factor to RenderingDevice.BLEND_FACTOR_ONE_MINUS_SRC_ALPHA, src_alpha_blend_factor to RenderingDevice.BLEND_FACTOR_SRC_ALPHA and dst_alpha_blend_factor to RenderingDevice.BLEND_FACTOR_ONE_MINUS_SRC_ALPHA.
# RDPipelineDepthStencilState

Inherits: RefCounted < Object

Pipeline depth/stencil state (used by RenderingDevice).

## Description

RDPipelineDepthStencilState controls the way depth and stencil comparisons are performed when sampling those values using RenderingDevice.

## Properties

CompareOperator | back_op_compare | 7
int | back_op_compare_mask | 0
StencilOperation | back_op_depth_fail | 1
StencilOperation | back_op_fail | 1
StencilOperation | back_op_pass | 1
int | back_op_reference | 0
int | back_op_write_mask | 0
CompareOperator | depth_compare_operator | 7
float | depth_range_max | 0.0
float | depth_range_min | 0.0
bool | enable_depth_range | false
bool | enable_depth_test | false
bool | enable_depth_write | false
bool | enable_stencil | false
CompareOperator | front_op_compare | 7
int | front_op_compare_mask | 0
StencilOperation | front_op_depth_fail | 1
StencilOperation | front_op_fail | 1
StencilOperation | front_op_pass | 1
int | front_op_reference | 0
int | front_op_write_mask | 0

---

## Property Descriptions

CompareOperator back_op_compare = 7 

- void set_back_op_compare(value: CompareOperator)
- CompareOperator get_back_op_compare()

The method used for comparing the previous back stencil value and back_op_reference.

---

int back_op_compare_mask = 0 

- void set_back_op_compare_mask(value: int)
- int get_back_op_compare_mask()

Selects which bits from the back stencil value will be compared.

---

StencilOperation back_op_depth_fail = 1 

- void set_back_op_depth_fail(value: StencilOperation)
- StencilOperation get_back_op_depth_fail()

The operation to perform on the stencil buffer for back pixels that pass the stencil test but fail the depth test.

---

StencilOperation back_op_fail = 1 

- void set_back_op_fail(value: StencilOperation)
- StencilOperation get_back_op_fail()

The operation to perform on the stencil buffer for back pixels that fail the stencil test.

---

StencilOperation back_op_pass = 1 

- void set_back_op_pass(value: StencilOperation)
- StencilOperation get_back_op_pass()

The operation to perform on the stencil buffer for back pixels that pass the stencil test.

---

int back_op_reference = 0 

- void set_back_op_reference(value: int)
- int get_back_op_reference()

The value the previous back stencil value will be compared to.

---

int back_op_write_mask = 0 

- void set_back_op_write_mask(value: int)
- int get_back_op_write_mask()

Selects which bits from the back stencil value will be changed.

---

CompareOperator depth_compare_operator = 7 

- void set_depth_compare_operator(value: CompareOperator)
- CompareOperator get_depth_compare_operator()

The method used for comparing the previous and current depth values.

---

float depth_range_max = 0.0 

- void set_depth_range_max(value: float)
- float get_depth_range_max()

The maximum depth that returns true for enable_depth_range.

---

float depth_range_min = 0.0 

- void set_depth_range_min(value: float)
- float get_depth_range_min()

The minimum depth that returns true for enable_depth_range.

---

bool enable_depth_range = false 

- void set_enable_depth_range(value: bool)
- bool get_enable_depth_range()

If true, each depth value will be tested to see if it is between depth_range_min and depth_range_max. If it is outside of these values, it is discarded.

---

bool enable_depth_test = false 

- void set_enable_depth_test(value: bool)
- bool get_enable_depth_test()

If true, enables depth testing which allows objects to be automatically occluded by other objects based on their depth. This also allows objects to be partially occluded by other objects. If false, objects will appear in the order they were drawn (like in Godot's 2D renderer).

---

bool enable_depth_write = false 

- void set_enable_depth_write(value: bool)
- bool get_enable_depth_write()

If true, writes to the depth buffer whenever the depth test returns true. Only works when enable_depth_test is also true.

---

bool enable_stencil = false 

- void set_enable_stencil(value: bool)
- bool get_enable_stencil()

If true, enables stencil testing. There are separate stencil buffers for front-facing triangles and back-facing triangles. See properties that begin with "front_op" and properties with "back_op" for each.

---

CompareOperator front_op_compare = 7 

- void set_front_op_compare(value: CompareOperator)
- CompareOperator get_front_op_compare()

The method used for comparing the previous front stencil value and front_op_reference.

---

int front_op_compare_mask = 0 

- void set_front_op_compare_mask(value: int)
- int get_front_op_compare_mask()

Selects which bits from the front stencil value will be compared.

---

StencilOperation front_op_depth_fail = 1 

- void set_front_op_depth_fail(value: StencilOperation)
- StencilOperation get_front_op_depth_fail()

The operation to perform on the stencil buffer for front pixels that pass the stencil test but fail the depth test.

---

StencilOperation front_op_fail = 1 

- void set_front_op_fail(value: StencilOperation)
- StencilOperation get_front_op_fail()

The operation to perform on the stencil buffer for front pixels that fail the stencil test.

---

StencilOperation front_op_pass = 1 

- void set_front_op_pass(value: StencilOperation)
- StencilOperation get_front_op_pass()

The operation to perform on the stencil buffer for front pixels that pass the stencil test.

---

int front_op_reference = 0 

- void set_front_op_reference(value: int)
- int get_front_op_reference()

The value the previous front stencil value will be compared to.

---

int front_op_write_mask = 0 

- void set_front_op_write_mask(value: int)
- int get_front_op_write_mask()

Selects which bits from the front stencil value will be changed.
# RDPipelineMultisampleState

Inherits: RefCounted < Object

Pipeline multisample state (used by RenderingDevice).

## Description

RDPipelineMultisampleState is used to control how multisample or supersample antialiasing is being performed when rendering using RenderingDevice.

## Properties

bool | enable_alpha_to_coverage | false
bool | enable_alpha_to_one | false
bool | enable_sample_shading | false
float | min_sample_shading | 0.0
TextureSamples | sample_count | 0
Array[int] | sample_masks | []

---

## Property Descriptions

bool enable_alpha_to_coverage = false 

- void set_enable_alpha_to_coverage(value: bool)
- bool get_enable_alpha_to_coverage()

If true, alpha to coverage is enabled. This generates a temporary coverage value based on the alpha component of the fragment's first color output. This allows alpha transparency to make use of multisample antialiasing.

---

bool enable_alpha_to_one = false 

- void set_enable_alpha_to_one(value: bool)
- bool get_enable_alpha_to_one()

If true, alpha is forced to either 0.0 or 1.0. This allows hardening the edges of antialiased alpha transparencies. Only relevant if enable_alpha_to_coverage is true.

---

bool enable_sample_shading = false 

- void set_enable_sample_shading(value: bool)
- bool get_enable_sample_shading()

If true, enables per-sample shading which replaces MSAA by SSAA. This provides higher quality antialiasing that works with transparent (alpha scissor) edges. This has a very high performance cost. See also min_sample_shading. See the per-sample shading Vulkan documentation [https://registry.khronos.org/vulkan/specs/1.3-extensions/html/vkspec.html#primsrast-sampleshading] for more details.

---

float min_sample_shading = 0.0 

- void set_min_sample_shading(value: float)
- float get_min_sample_shading()

The multiplier of sample_count that determines how many samples are performed for each fragment. Must be between 0.0 and 1.0 (inclusive). Only effective if enable_sample_shading is true. If min_sample_shading is 1.0, fragment invocation must only read from the coverage index sample. Tile image access must not be used if enable_sample_shading is not 1.0.

---

TextureSamples sample_count = 0 

- void set_sample_count(value: TextureSamples)
- TextureSamples get_sample_count()

The number of MSAA samples (or SSAA samples if enable_sample_shading is true) to perform. Higher values result in better antialiasing, at the cost of performance.

---

Array[int] sample_masks = [] 

- void set_sample_masks(value: Array[int])
- Array[int] get_sample_masks()

The sample mask array. See the sample mask Vulkan documentation [https://registry.khronos.org/vulkan/specs/1.3-extensions/html/vkspec.html#fragops-samplemask] for more details.
# RDPipelineRasterizationState

Inherits: RefCounted < Object

Pipeline rasterization state (used by RenderingDevice).

## Description

This object is used by RenderingDevice.

## Properties

PolygonCullMode | cull_mode | 0
float | depth_bias_clamp | 0.0
float | depth_bias_constant_factor | 0.0
bool | depth_bias_enabled | false
float | depth_bias_slope_factor | 0.0
bool | discard_primitives | false
bool | enable_depth_clamp | false
PolygonFrontFace | front_face | 0
float | line_width | 1.0
int | patch_control_points | 1
bool | wireframe | false

---

## Property Descriptions

PolygonCullMode cull_mode = 0 

- void set_cull_mode(value: PolygonCullMode)
- PolygonCullMode get_cull_mode()

The cull mode to use when drawing polygons, which determines whether front faces or backfaces are hidden.

---

float depth_bias_clamp = 0.0 

- void set_depth_bias_clamp(value: float)
- float get_depth_bias_clamp()

A limit for how much each depth value can be offset. If negative, it serves as a minimum value, but if positive, it serves as a maximum value.

---

float depth_bias_constant_factor = 0.0 

- void set_depth_bias_constant_factor(value: float)
- float get_depth_bias_constant_factor()

A constant offset added to each depth value. Applied after depth_bias_slope_factor.

---

bool depth_bias_enabled = false 

- void set_depth_bias_enabled(value: bool)
- bool get_depth_bias_enabled()

If true, each generated depth value will by offset by some amount. The specific amount is generated per polygon based on the values of depth_bias_slope_factor and depth_bias_constant_factor.

---

float depth_bias_slope_factor = 0.0 

- void set_depth_bias_slope_factor(value: float)
- float get_depth_bias_slope_factor()

A constant scale applied to the slope of each polygons' depth. Applied before depth_bias_constant_factor.

---

bool discard_primitives = false 

- void set_discard_primitives(value: bool)
- bool get_discard_primitives()

If true, primitives are discarded immediately before the rasterization stage.

---

bool enable_depth_clamp = false 

- void set_enable_depth_clamp(value: bool)
- bool get_enable_depth_clamp()

If true, clamps depth values according to the minimum and maximum depth of the associated viewport.

---

PolygonFrontFace front_face = 0 

- void set_front_face(value: PolygonFrontFace)
- PolygonFrontFace get_front_face()

The winding order to use to determine which face of a triangle is considered its front face.

---

float line_width = 1.0 

- void set_line_width(value: float)
- float get_line_width()

The line width to use when drawing lines (in pixels). Thick lines may not be supported on all hardware.

---

int patch_control_points = 1 

- void set_patch_control_points(value: int)
- int get_patch_control_points()

The number of control points to use when drawing a patch with tessellation enabled. Higher values result in higher quality at the cost of performance.

---

bool wireframe = false 

- void set_wireframe(value: bool)
- bool get_wireframe()

If true, performs wireframe rendering for triangles instead of flat or textured rendering.
# RDPipelineShader

Experimental: This class may be changed or removed in future versions.

Inherits: RefCounted < Object

Pipeline shader (used by RenderingDevice).

## Description

Wraps a shader resource and allows specialization constants to be applied at pipeline creation time.

Used by RenderingDevice.raytracing_pipeline_create() for ray generation, miss, and hit shaders. The pipeline selects the required shader stage automatically.

## Properties

RID | shader | RID()
Array[RDPipelineSpecializationConstant] | specialization_constants | []

---

## Property Descriptions

RID shader = RID() 

- void set_shader(value: RID)
- RID get_shader()

Shader resource. The required stage is selected by the pipeline.

---

Array[RDPipelineSpecializationConstant] specialization_constants = [] 

- void set_specialization_constants(value: Array[RDPipelineSpecializationConstant])
- Array[RDPipelineSpecializationConstant] get_specialization_constants()

Specialization constants applied to the selected shader stage at pipeline creation time.
# RDPipelineSpecializationConstant

Inherits: RefCounted < Object

Pipeline specialization constant (used by RenderingDevice).

## Description

A specialization constant is a way to create additional variants of shaders without actually increasing the number of shader versions that are compiled. This allows improving performance by reducing the number of shader versions and reducing if branching, while still allowing shaders to be flexible for different use cases.

This object is used by RenderingDevice.

## Properties

int | constant_id | 0
Variant | value |

---

## Property Descriptions

int constant_id = 0 

- void set_constant_id(value: int)
- int get_constant_id()

The identifier of the specialization constant. This is a value starting from 0 and that increments for every different specialization constant for a given shader.

---

Variant value 

- void set_value(value: Variant)
- Variant get_value()

The specialization constant's value. Only bool, int and float types are valid for specialization constants.
# RDSamplerState

Inherits: RefCounted < Object

Sampler state (used by RenderingDevice).

## Description

This object is used by RenderingDevice.

## Properties

float | anisotropy_max | 1.0
SamplerBorderColor | border_color | 2
CompareOperator | compare_op | 7
bool | enable_compare | false
float | lod_bias | 0.0
SamplerFilter | mag_filter | 0
float | max_lod | 1e+20
SamplerFilter | min_filter | 0
float | min_lod | 0.0
SamplerFilter | mip_filter | 0
SamplerRepeatMode | repeat_u | 2
SamplerRepeatMode | repeat_v | 2
SamplerRepeatMode | repeat_w | 2
bool | unnormalized_uvw | false
bool | use_anisotropy | false

---

## Property Descriptions

float anisotropy_max = 1.0 

- void set_anisotropy_max(value: float)
- float get_anisotropy_max()

Maximum anisotropy that can be used when sampling. Only effective if use_anisotropy is true. Higher values result in a sharper sampler at oblique angles, at the cost of performance (due to memory bandwidth). This value may be limited by the graphics hardware in use. Most graphics hardware only supports values up to 16.0.

If anisotropy_max is 1.0, forcibly disables anisotropy even if use_anisotropy is true.

---

SamplerBorderColor border_color = 2 

- void set_border_color(value: SamplerBorderColor)
- SamplerBorderColor get_border_color()

The border color that will be returned when sampling outside the sampler's bounds and the repeat_u, repeat_v or repeat_w modes have repeating disabled.

---

CompareOperator compare_op = 7 

- void set_compare_op(value: CompareOperator)
- CompareOperator get_compare_op()

The compare operation to use. Only effective if enable_compare is true.

---

bool enable_compare = false 

- void set_enable_compare(value: bool)
- bool get_enable_compare()

If true, returned values will be based on the comparison operation defined in compare_op. This is a hardware-based approach and is therefore faster than performing this manually in a shader. For example, compare operations are used for shadow map rendering by comparing depth values from a shadow sampler.

---

float lod_bias = 0.0 

- void set_lod_bias(value: float)
- float get_lod_bias()

The mipmap LOD bias to use. Positive values will make the sampler blurrier at a given distance, while negative values will make the sampler sharper at a given distance (at the risk of looking grainy). Recommended values are between -0.5 and 0.0. Only effective if the sampler has mipmaps available.

---

SamplerFilter mag_filter = 0 

- void set_mag_filter(value: SamplerFilter)
- SamplerFilter get_mag_filter()

The sampler's magnification filter. It is the filtering method used when sampling texels that appear bigger than on-screen pixels.

---

float max_lod = 1e+20 

- void set_max_lod(value: float)
- float get_max_lod()

The maximum mipmap LOD bias to display (lowest resolution). Only effective if the sampler has mipmaps available.

---

SamplerFilter min_filter = 0 

- void set_min_filter(value: SamplerFilter)
- SamplerFilter get_min_filter()

The sampler's minification filter. It is the filtering method used when sampling texels that appear smaller than on-screen pixels.

---

float min_lod = 0.0 

- void set_min_lod(value: float)
- float get_min_lod()

The minimum mipmap LOD bias to display (highest resolution). Only effective if the sampler has mipmaps available.

---

SamplerFilter mip_filter = 0 

- void set_mip_filter(value: SamplerFilter)
- SamplerFilter get_mip_filter()

The filtering method to use for mipmaps.

---

SamplerRepeatMode repeat_u = 2 

- void set_repeat_u(value: SamplerRepeatMode)
- SamplerRepeatMode get_repeat_u()

The repeat mode to use along the U axis of UV coordinates. This affects the returned values if sampling outside the UV bounds.

---

SamplerRepeatMode repeat_v = 2 

- void set_repeat_v(value: SamplerRepeatMode)
- SamplerRepeatMode get_repeat_v()

The repeat mode to use along the V axis of UV coordinates. This affects the returned values if sampling outside the UV bounds.

---

SamplerRepeatMode repeat_w = 2 

- void set_repeat_w(value: SamplerRepeatMode)
- SamplerRepeatMode get_repeat_w()

The repeat mode to use along the W axis of UV coordinates. This affects the returned values if sampling outside the UV bounds. Only effective for 3D samplers.

---

bool unnormalized_uvw = false 

- void set_unnormalized_uvw(value: bool)
- bool get_unnormalized_uvw()

If true, the texture will be sampled with coordinates ranging from 0 to the texture's resolution. Otherwise, the coordinates will be normalized and range from 0 to 1.

---

bool use_anisotropy = false 

- void set_use_anisotropy(value: bool)
- bool get_use_anisotropy()

If true, perform anisotropic sampling. See anisotropy_max.
# RDShaderSource

Inherits: RefCounted < Object

Shader source code (used by RenderingDevice).

## Description

Shader source code in text form.

See also RDShaderFile. RDShaderSource is only meant to be used with the RenderingDevice API. It should not be confused with Godot's own Shader resource, which is what Godot's various nodes use for high-level shader programming.

## Properties

ShaderLanguage | language | 0
String | source_any_hit | ""
String | source_closest_hit | ""
String | source_compute | ""
String | source_fragment | ""
String | source_intersection | ""
String | source_miss | ""
String | source_raygen | ""
String | source_tesselation_control | ""
String | source_tesselation_evaluation | ""
String | source_vertex | ""

## Methods

String | get_stage_source(stage: ShaderStage) const
void | set_stage_source(stage: ShaderStage, source: String)

---

## Property Descriptions

ShaderLanguage language = 0 

- void set_language(value: ShaderLanguage)
- ShaderLanguage get_language()

The language the shader is written in.

---

String source_any_hit = "" 

- void set_stage_source(stage: ShaderStage, source: String)
- String get_stage_source(stage: ShaderStage) const

Source code for the shader's any hit stage.

---

String source_closest_hit = "" 

- void set_stage_source(stage: ShaderStage, source: String)
- String get_stage_source(stage: ShaderStage) const

Source code for the shader's closest hit stage.

---

String source_compute = "" 

- void set_stage_source(stage: ShaderStage, source: String)
- String get_stage_source(stage: ShaderStage) const

Source code for the shader's compute stage.

---

String source_fragment = "" 

- void set_stage_source(stage: ShaderStage, source: String)
- String get_stage_source(stage: ShaderStage) const

Source code for the shader's fragment stage.

---

String source_intersection = "" 

- void set_stage_source(stage: ShaderStage, source: String)
- String get_stage_source(stage: ShaderStage) const

Source code for the shader's intersection stage.

---

String source_miss = "" 

- void set_stage_source(stage: ShaderStage, source: String)
- String get_stage_source(stage: ShaderStage) const

Source code for the shader's miss stage.

---

String source_raygen = "" 

- void set_stage_source(stage: ShaderStage, source: String)
- String get_stage_source(stage: ShaderStage) const

Source code for the shader's ray generation stage.

---

String source_tesselation_control = "" 

- void set_stage_source(stage: ShaderStage, source: String)
- String get_stage_source(stage: ShaderStage) const

Source code for the shader's tessellation control stage.

---

String source_tesselation_evaluation = "" 

- void set_stage_source(stage: ShaderStage, source: String)
- String get_stage_source(stage: ShaderStage) const

Source code for the shader's tessellation evaluation stage.

---

String source_vertex = "" 

- void set_stage_source(stage: ShaderStage, source: String)
- String get_stage_source(stage: ShaderStage) const

Source code for the shader's vertex stage.

---

## Method Descriptions

String get_stage_source(stage: ShaderStage) const 

Returns source code for the specified shader stage. Equivalent to getting one of source_compute, source_fragment, source_tesselation_control, source_tesselation_evaluation or source_vertex.

---

void set_stage_source(stage: ShaderStage, source: String) 

Sets source code for the specified shader stage. Equivalent to setting one of source_compute, source_fragment, source_tesselation_control, source_tesselation_evaluation or source_vertex.

Note: If you set the compute shader source code using this method directly, remember to remove the Godot-specific hint #[compute].
# RDTextureFormat

Inherits: RefCounted < Object

Texture format (used by RenderingDevice).

## Description

This object is used by RenderingDevice.

## Properties

int | array_layers | 1
int | depth | 1
DataFormat | format | 8
int | height | 1
bool | is_discardable | false
bool | is_resolve_buffer | false
int | mipmaps | 1
TextureSamples | samples | 0
TextureType | texture_type | 1
BitField[TextureUsageBits] | usage_bits | 0
int | width | 1

## Methods

void | add_shareable_format(format: DataFormat)
void | remove_shareable_format(format: DataFormat)

---

## Property Descriptions

int array_layers = 1 

- void set_array_layers(value: int)
- int get_array_layers()

The number of layers in the texture. Only relevant for 2D texture arrays.

---

int depth = 1 

- void set_depth(value: int)
- int get_depth()

The texture's depth (in pixels). This is always 1 for 2D textures.

---

DataFormat format = 8 

- void set_format(value: DataFormat)
- DataFormat get_format()

The texture's pixel data format.

---

int height = 1 

- void set_height(value: int)
- int get_height()

The texture's height (in pixels).

---

bool is_discardable = false 

- void set_is_discardable(value: bool)
- bool get_is_discardable()

If a texture is discardable, its contents do not need to be preserved between frames. This flag is only relevant when the texture is used as target in a draw list.

This information is used by RenderingDevice to figure out if a texture's contents can be discarded, eliminating unnecessary writes to memory and boosting performance.

---

bool is_resolve_buffer = false 

- void set_is_resolve_buffer(value: bool)
- bool get_is_resolve_buffer()

The texture will be used as the destination of a resolve operation.

---

int mipmaps = 1 

- void set_mipmaps(value: int)
- int get_mipmaps()

The number of mipmaps available in the texture.

---

TextureSamples samples = 0 

- void set_samples(value: TextureSamples)
- TextureSamples get_samples()

The number of samples used when sampling the texture.

---

TextureType texture_type = 1 

- void set_texture_type(value: TextureType)
- TextureType get_texture_type()

The texture type.

---

BitField[TextureUsageBits] usage_bits = 0 

- void set_usage_bits(value: BitField[TextureUsageBits])
- BitField[TextureUsageBits] get_usage_bits()

The texture's usage bits, which determine what can be done using the texture.

---

int width = 1 

- void set_width(value: int)
- int get_width()

The texture's width (in pixels).

---

## Method Descriptions

void add_shareable_format(format: DataFormat) 

Adds format as a valid format for the corresponding RDTextureView's RDTextureView.format_override property. If any format is added as shareable, then the main format must also be added.

---

void remove_shareable_format(format: DataFormat) 

Removes format from the list of valid formats that the corresponding RDTextureView's RDTextureView.format_override property can be set to.
# RDTextureView

Inherits: RefCounted < Object

Texture view (used by RenderingDevice).

## Description

This object is used by RenderingDevice.

## Properties

DataFormat | format_override | 232
TextureSwizzle | swizzle_a | 6
TextureSwizzle | swizzle_b | 5
TextureSwizzle | swizzle_g | 4
TextureSwizzle | swizzle_r | 3

---

## Property Descriptions

DataFormat format_override = 232 

- void set_format_override(value: DataFormat)
- DataFormat get_format_override()

Optional override for the data format to return sampled values in. The corresponding RDTextureFormat must have had this added as a shareable format. The default value of RenderingDevice.DATA_FORMAT_MAX does not override the format.

---

TextureSwizzle swizzle_a = 6 

- void set_swizzle_a(value: TextureSwizzle)
- TextureSwizzle get_swizzle_a()

The channel to sample when sampling the alpha channel.

---

TextureSwizzle swizzle_b = 5 

- void set_swizzle_b(value: TextureSwizzle)
- TextureSwizzle get_swizzle_b()

The channel to sample when sampling the blue color channel.

---

TextureSwizzle swizzle_g = 4 

- void set_swizzle_g(value: TextureSwizzle)
- TextureSwizzle get_swizzle_g()

The channel to sample when sampling the green color channel.

---

TextureSwizzle swizzle_r = 3 

- void set_swizzle_r(value: TextureSwizzle)
- TextureSwizzle get_swizzle_r()

The channel to sample when sampling the red color channel.
# RDUniform

Inherits: RefCounted < Object

Shader uniform (used by RenderingDevice).

## Description

This object is used by RenderingDevice.

## Properties

int | binding | 0
UniformType | uniform_type | 3

## Methods

void | add_id(id: RID)
void | clear_ids()
Array[RID] | get_ids() const

---

## Property Descriptions

int binding = 0 

- void set_binding(value: int)
- int get_binding()

The uniform's binding.

---

UniformType uniform_type = 3 

- void set_uniform_type(value: UniformType)
- UniformType get_uniform_type()

The uniform's data type.

---

## Method Descriptions

void add_id(id: RID) 

Binds the given id to the uniform. The data associated with the id is then used when the uniform is passed to a shader.

---

void clear_ids() 

Unbinds all ids currently bound to the uniform.

---

Array[RID] get_ids() const 

Returns an array of all ids currently bound to the uniform.
# RDVertexAttribute

Inherits: RefCounted < Object

Vertex attribute (used by RenderingDevice).

## Description

This object is used by RenderingDevice.

## Properties

int | binding | 4294967295
DataFormat | format | 232
VertexFrequency | frequency | 0
int | location | 0
int | offset | 0
int | stride | 0

---

## Property Descriptions

int binding = 4294967295 

- void set_binding(value: int)
- int get_binding()

The index of the buffer in the vertex buffer array to bind this vertex attribute. When set to -1, it defaults to the index of the attribute.

Note: You cannot mix binding explicitly assigned attributes with implicitly assigned ones (i.e. -1). Either all attributes must have their binding set to -1, or all must have explicit bindings.

---

DataFormat format = 232 

- void set_format(value: DataFormat)
- DataFormat get_format()

The way that this attribute's data is interpreted when sent to a shader.

---

VertexFrequency frequency = 0 

- void set_frequency(value: VertexFrequency)
- VertexFrequency get_frequency()

The rate at which this attribute is pulled from its vertex buffer.

---

int location = 0 

- void set_location(value: int)
- int get_location()

The location in the shader that this attribute is bound to.

---

int offset = 0 

- void set_offset(value: int)
- int get_offset()

The number of bytes between the start of the vertex buffer and the first instance of this attribute.

---

int stride = 0 

- void set_stride(value: int)
- int get_stride()

The number of bytes between the starts of consecutive instances of this attribute.
# RefCounted

Inherits: Object

Inherited By: AESContext, AStar2D, AStar3D, AStarGrid2D, AudioEffectInstance, AudioSample, AudioSamplePlayback, AudioStreamPlayback, CameraFeed, CharFXTransform, ConfigFile, Crypto, DirAccess, DTLSServer, EditorContextMenuPlugin, EditorDebuggerPlugin, EditorDebuggerSession, EditorExportPlatform, EditorExportPlugin, EditorExportPreset, EditorFeatureProfile, EditorFileSystemImportFormatSupportQuery, EditorInspectorPlugin, EditorResourceConversionPlugin, EditorResourcePreviewGenerator, EditorResourceTooltipPlugin, EditorSceneFormatImporter, EditorScenePostImport, EditorScenePostImportPlugin, EditorScript, EditorTranslationParserPlugin, EncodedObjectAsID, ENetConnection, EngineProfiler, Expression, FileAccess, GDScriptTextDocument, GDScriptWorkspace, GLTFObjectModelProperty, HashingContext, HMACContext, HTTPClient, ImageFormatLoader, JavaClass, JavaObject, JavaScriptObject, KinematicCollision2D, KinematicCollision3D, Lightmapper, Logger, MeshConvexDecompositionSettings, MeshDataTool, MultiplayerAPI, Mutex, NavigationPathQueryParameters2D, NavigationPathQueryParameters3D, NavigationPathQueryResult2D, NavigationPathQueryResult3D, Node3DGizmo, OggPacketSequencePlayback, OpenXRAPIExtension, OpenXRFutureResult, OpenXRSpatialCapabilityConfigurationBaseHeader, OpenXRSpatialComponentData, OpenXRStructureBase, PackedDataContainerRef, PacketPeer, PCKPacker, PhysicsPointQueryParameters2D, PhysicsPointQueryParameters3D, PhysicsRayQueryParameters2D, PhysicsRayQueryParameters3D, PhysicsShapeQueryParameters2D, PhysicsShapeQueryParameters3D, PhysicsTestMotionParameters2D, PhysicsTestMotionParameters3D, PhysicsTestMotionResult2D, PhysicsTestMotionResult3D, RandomNumberGenerator, RDAccelerationStructureGeometry, RDAccelerationStructureInstance, RDAttachmentFormat, RDFramebufferPass, RDHitGroup, RDPipelineColorBlendState, RDPipelineColorBlendStateAttachment, RDPipelineDepthStencilState, RDPipelineMultisampleState, RDPipelineRasterizationState, RDPipelineShader, RDPipelineSpecializationConstant, RDSamplerState, RDShaderSource, RDTextureFormat, RDTextureView, RDUniform, RDVertexAttribute, RegEx, RegExMatch, RenderSceneBuffers, RenderSceneBuffersConfiguration, Resource, ResourceFormatLoader, ResourceFormatSaver, ResourceImporter, SceneState, SceneTreeTimer, ScriptBacktrace, Semaphore, SkinReference, SocketServer, StreamPeer, SurfaceTool, TextLine, TextParagraph, TextServer, Thread, TLSOptions, TranslationDomain, TriangleMesh, Tween, Tweener, UDPServer, UPNP, UPNPDevice, WeakRef, WebRTCPeerConnection, XMLParser, XRInterface, XRPose, XRTracker, ZIPPacker, ZIPReader

Base class for reference-counted objects.

## Description

Base class for any object that keeps a reference count. Resource and many other helper objects inherit this class.

Unlike other Object types, RefCounteds keep an internal reference counter so that they are automatically released when no longer in use, and only then. RefCounteds therefore do not need to be freed manually with Object.free().

RefCounted instances caught in a cyclic reference will not be freed automatically. For example, if a node holds a reference to instance A, which directly or indirectly holds a reference back to A, A's reference count will be 2. Destruction of the node will leave A dangling with a reference count of 1, and there will be a memory leak. To prevent this, one of the references in the cycle can be made weak with @GlobalScope.weakref().

In the vast majority of use cases, instantiating and using RefCounted-derived types is all you need to do. The methods provided in this class are only for advanced users, and can cause issues if misused.

Note: In C#, reference-counted objects will not be freed instantly after they are no longer in use. Instead, garbage collection will run periodically and will free reference-counted objects that are no longer in use. This means that unused ones will remain in memory for a while before being removed.

## Tutorials

- When and how to avoid using nodes for everything

## Methods

int | get_reference_count() const
bool | init_ref()
bool | reference()
bool | unreference()

---

## Method Descriptions

int get_reference_count() const 

Returns the current reference count.

---

bool init_ref() 

Initializes the internal reference counter. Use this only if you really know what you are doing.

Returns whether the initialization was successful.

---

bool reference() 

Increments the internal reference counter. Use this only if you really know what you are doing.

Returns true if the increment was successful, false otherwise.

---

bool unreference() 

Decrements the internal reference counter. Use this only if you really know what you are doing.

Returns true if the object should be freed after the decrement, false otherwise.
# RegEx

Inherits: RefCounted < Object

Class for searching text for patterns using regular expressions.

## Description

A regular expression (or regex) is a compact language that can be used to recognize strings that follow a specific pattern, such as URLs, email addresses, complete sentences, etc. For example, a regex of ab[0-9] would find any string that is ab followed by any number from 0 to 9. For a more in-depth look, you can easily find various tutorials and detailed explanations on the Internet.

To begin, the RegEx object needs to be compiled with the search pattern using compile() before it can be used. Alternatively, the static method create_from_string() can be used to create and compile a RegEx object in a single method call.

```gdscript
var regex = RegEx.new()
regex.compile("\\w-(\\d+)")
# Shorthand to create and compile a regex (used in the examples below):
var regex2 = RegEx.create_from_string("\\w-(\\d+)")
```

The search pattern must be escaped first for GDScript before it is escaped for the expression. For example, compile("\\d+") would be read by RegEx as \d+. Similarly, compile("\"(?:\\\\.|[^\"])*\"") would be read as "(?:\\.|[^"])*". In GDScript, you can also use raw string literals (r-strings). For example, compile(r'"(?:\\.|[^"])*"') would be read the same.

Using search(), you can find the pattern within the given text. If a pattern is found, RegExMatch is returned and you can retrieve details of the results using methods such as RegExMatch.get_string() and RegExMatch.get_start().

```gdscript
var regex = RegEx.create_from_string("\\w-(\\d+)")
var result = regex.search("abc n-0123")
if result:
    print(result.get_string()) # Prints "n-0123"
```

The results of capturing groups () can be retrieved by passing the group number to the various methods in RegExMatch. Group 0 is the default and will always refer to the entire pattern. In the above example, calling result.get_string(1) would give you 0123.

This version of RegEx also supports named capturing groups, and the names can be used to retrieve the results. If two or more groups have the same name, the name would only refer to the first one with a match.

```gdscript
var regex = RegEx.create_from_string("d(?[0-9]+)|x(?[0-9a-f]+)")
var result = regex.search("the number is x2f")
if result:
    print(result.get_string("digit")) # Prints "2f"
```

If you need to process multiple results, search_all() generates a list of all non-overlapping results. This can be combined with a for loop for convenience.

```gdscript
# Prints "01 03 0 3f 42"
for result in regex.search_all("d01, d03, d0c, x3f and x42"):
    print(result.get_string("digit"))
```

Example: Split a string using a RegEx:

```gdscript
var regex = RegEx.create_from_string("\\S+") # Negated whitespace character class.
var results = []
for result in regex.search_all("One  Two \n\tThree"):
    results.push_back(result.get_string())
print(results) # Prints ["One", "Two", "Three"]
```

Note: Godot's regex implementation is based on the PCRE2 [https://www.pcre.org/] library. You can view the full pattern reference here [https://www.pcre.org/current/doc/html/pcre2pattern.html].

Tip: You can use Regexr [https://regexr.com/] to test regular expressions online.

## Methods

void | clear()
Error | compile(pattern: String, show_error: bool = true)
RegEx | create_from_string(pattern: String, show_error: bool = true) static
int | get_group_count() const
PackedStringArray | get_names() const
String | get_pattern() const
bool | is_valid() const
RegExMatch | search(subject: String, offset: int = 0, end: int = -1) const
Array[RegExMatch] | search_all(subject: String, offset: int = 0, end: int = -1) const
String | sub(subject: String, replacement: String, all: bool = false, offset: int = 0, end: int = -1) const

---

## Method Descriptions

void clear() 

This method resets the state of the object, as if it was freshly created. Namely, it unassigns the regular expression of this object.

---

Error compile(pattern: String, show_error: bool = true) 

Compiles and assign the search pattern to use. Returns @GlobalScope.OK if the compilation is successful. If compilation fails, returns @GlobalScope.FAILED and when show_error is true, details are printed to standard output.

---

RegEx create_from_string(pattern: String, show_error: bool = true) static 

Creates and compiles a new RegEx object. See also compile().

---

int get_group_count() const 

Returns the number of capturing groups in compiled pattern.

---

PackedStringArray get_names() const 

Returns an array of names of named capturing groups in the compiled pattern. They are ordered by appearance.

---

String get_pattern() const 

Returns the original search pattern that was compiled.

---

bool is_valid() const 

Returns whether this object has a valid search pattern assigned.

---

RegExMatch search(subject: String, offset: int = 0, end: int = -1) const 

Searches the text for the compiled pattern. Returns a RegExMatch container of the first matching result if found, otherwise null.

The region to search within can be specified with offset and end. This is useful when searching for another match in the same subject by calling this method again after a previous success. Note that setting these parameters differs from passing over a shortened string. For example, the start anchor ^ is not affected by offset, and the character before offset will be checked for the word boundary \b.

---

Array[RegExMatch] search_all(subject: String, offset: int = 0, end: int = -1) const 

Searches the text for the compiled pattern. Returns an array of RegExMatch containers for each non-overlapping result. If no results were found, an empty array is returned instead.

The region to search within can be specified with offset and end. This is useful when searching for another match in the same subject by calling this method again after a previous success. Note that setting these parameters differs from passing over a shortened string. For example, the start anchor ^ is not affected by offset, and the character before offset will be checked for the word boundary \b.

---

String sub(subject: String, replacement: String, all: bool = false, offset: int = 0, end: int = -1) const 

Searches the text for the compiled pattern and replaces it with the specified string. Escapes and backreferences such as $1 and $name are expanded and resolved. By default, only the first instance is replaced, but it can be changed for all instances (global replacement).

The region to search within can be specified with offset and end. This is useful when searching for another match in the same subject by calling this method again after a previous success. Note that setting these parameters differs from passing over a shortened string. For example, the start anchor ^ is not affected by offset, and the character before offset will be checked for the word boundary \b.
# RegExMatch

Inherits: RefCounted < Object

Contains the results of a RegEx search.

## Description

Contains the results of a single RegEx match returned by RegEx.search() and RegEx.search_all(). It can be used to find the position and range of the match and its capturing groups, and it can extract its substring for you.

## Properties

Dictionary | names | {}
PackedStringArray | strings | PackedStringArray()
String | subject | ""

## Methods

int | get_end(name: Variant = 0) const
int | get_group_count() const
int | get_start(name: Variant = 0) const
String | get_string(name: Variant = 0) const

---

## Property Descriptions

Dictionary names = {} 

- Dictionary get_names()

A dictionary of named groups and its corresponding group number. Only groups that were matched are included. If multiple groups have the same name, that name would refer to the first matching one.

---

PackedStringArray strings = PackedStringArray() 

- PackedStringArray get_strings()

An Array of the match and its capturing groups.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

String subject = "" 

- String get_subject()

The source string used with the search pattern to find this matching result.

---

## Method Descriptions

int get_end(name: Variant = 0) const 

Returns the end position of the match within the source string. The end position of capturing groups can be retrieved by providing its group number as an integer or its string name (if it's a named group). The default value of 0 refers to the whole pattern.

Returns -1 if the group did not match or doesn't exist.

---

int get_group_count() const 

Returns the number of capturing groups.

---

int get_start(name: Variant = 0) const 

Returns the starting position of the match within the source string. The starting position of capturing groups can be retrieved by providing its group number as an integer or its string name (if it's a named group). The default value of 0 refers to the whole pattern.

Returns -1 if the group did not match or doesn't exist.

---

String get_string(name: Variant = 0) const 

Returns the substring of the match from the source string. Capturing groups can be retrieved by providing its group number as an integer or its string name (if it's a named group). The default value of 0 refers to the whole pattern.

Returns an empty string if the group did not match or doesn't exist.
# RenderData

Inherits: Object

Inherited By: RenderDataExtension, RenderDataRD

Abstract render data object, holds frame data related to rendering a single frame of a viewport.

## Description

Abstract render data object, exists for the duration of rendering a single viewport. See also RenderDataRD, RenderSceneData, and RenderSceneDataRD.

Note: This is an internal rendering server object. Do not instantiate this class from a script.

## Methods

RID | get_camera_attributes() const
RID | get_environment() const
RenderSceneBuffers | get_render_scene_buffers() const
RenderSceneData | get_render_scene_data() const

---

## Method Descriptions

RID get_camera_attributes() const 

Returns the RID of the camera attributes object in the RenderingServer being used to render this viewport.

---

RID get_environment() const 

Returns the RID of the environment object in the RenderingServer being used to render this viewport.

---

RenderSceneBuffers get_render_scene_buffers() const 

Returns the RenderSceneBuffers object managing the scene buffers for rendering this viewport.

---

RenderSceneData get_render_scene_data() const 

Returns the RenderSceneData object managing this frames scene data.
# RenderDataExtension

Inherits: RenderData < Object

This class allows for a RenderData implementation to be made in GDExtension.

## Description

This class allows for a RenderData implementation to be made in GDExtension.

## Methods

RID | _get_camera_attributes() virtual const
RID | _get_environment() virtual const
RenderSceneBuffers | _get_render_scene_buffers() virtual const
RenderSceneData | _get_render_scene_data() virtual const

---

## Method Descriptions

RID _get_camera_attributes() virtual const 

Implement this in GDExtension to return the RID for the implementation's camera attributes object.

---

RID _get_environment() virtual const 

Implement this in GDExtension to return the RID of the implementation's environment object.

---

RenderSceneBuffers _get_render_scene_buffers() virtual const 

Implement this in GDExtension to return the implementation's RenderSceneBuffers object.

---

RenderSceneData _get_render_scene_data() virtual const 

Implement this in GDExtension to return the implementation's RenderSceneDataExtension object.
# RenderDataRD

Inherits: RenderData < Object

Render data implementation for the RenderingDevice based renderers.

## Description

This object manages all render data for the RenderingDevice-based renderers. See also RenderData, RenderSceneData, and RenderSceneDataRD.

Note: This is an internal rendering server object. Do not instantiate this class from a script.
# RenderingDevice

Inherits: Object

Abstraction for working with modern low-level graphics APIs.

## Description

RenderingDevice is an abstraction for working with modern low-level graphics APIs such as Vulkan. Compared to RenderingServer (which works with Godot's own rendering subsystems), RenderingDevice is much lower-level and allows working more directly with the underlying graphics APIs. RenderingDevice is used in Godot to provide support for several modern low-level graphics APIs while reducing the amount of code duplication required. RenderingDevice can also be used in your own projects to perform things that are not exposed by RenderingServer or high-level nodes, such as using compute shaders.

On startup, Godot creates a global RenderingDevice which can be retrieved using RenderingServer.get_rendering_device(). This global RenderingDevice performs drawing to the screen.

Local RenderingDevices: Using RenderingServer.create_local_rendering_device(), you can create "secondary" rendering devices to perform drawing and GPU compute operations on separate threads.

Note: RenderingDevice assumes intermediate knowledge of modern graphics APIs such as Vulkan, Direct3D 12, Metal or WebGPU. These graphics APIs are lower-level than OpenGL or Direct3D 11, requiring you to perform what was previously done by the graphics driver itself. If you have difficulty understanding the concepts used in this class, follow the Vulkan Tutorial [https://vulkan-tutorial.com/] or Vulkan Guide [https://vkguide.dev/]. It's recommended to have existing modern OpenGL or Direct3D 11 knowledge before attempting to learn a low-level graphics API.

Note: RenderingDevice is not available when running in headless mode or when using the Compatibility rendering method.

## Tutorials

- Using compute shaders

## Methods

void | barrier(from: BitField[BarrierMask] = 32767, to: BitField[BarrierMask] = 32767)
Error | blas_build(blas: RID)
RID | blas_create(geometries: Array[RDAccelerationStructureGeometry], flags: BitField[AccelerationStructureFlagBits])
Error | buffer_clear(buffer: RID, offset: int, size_bytes: int)
Error | buffer_copy(src_buffer: RID, dst_buffer: RID, src_offset: int, dst_offset: int, size: int)
PackedByteArray | buffer_get_data(buffer: RID, offset_bytes: int = 0, size_bytes: int = 0)
Error | buffer_get_data_async(buffer: RID, callback: Callable, offset_bytes: int = 0, size_bytes: int = 0)
int | buffer_get_device_address(buffer: RID)
Error | buffer_update(buffer: RID, offset: int, size_bytes: int, data: PackedByteArray)
void | capture_timestamp(name: String)
void | compute_list_add_barrier(compute_list: int)
int | compute_list_begin()
void | compute_list_bind_compute_pipeline(compute_list: int, compute_pipeline: RID)
void | compute_list_bind_uniform_set(compute_list: int, uniform_set: RID, set_index: int)
void | compute_list_dispatch(compute_list: int, x_groups: int, y_groups: int, z_groups: int)
void | compute_list_dispatch_indirect(compute_list: int, buffer: RID, offset: int)
void | compute_list_end()
void | compute_list_set_push_constant(compute_list: int, buffer: PackedByteArray, size_bytes: int)
RID | compute_pipeline_create(shader: RID, specialization_constants: Array[RDPipelineSpecializationConstant] = [])
bool | compute_pipeline_is_valid(compute_pipeline: RID)
RenderingDevice | create_local_device()
void | draw_command_begin_label(name: String, color: Color)
void | draw_command_end_label()
void | draw_command_insert_label(name: String, color: Color)
int | draw_list_begin(framebuffer: RID, draw_flags: BitField[DrawFlags] = 0, clear_color_values: PackedColorArray = PackedColorArray(), clear_depth_value: float = 1.0, clear_stencil_value: int = 0, region: Rect2 = Rect2(0, 0, 0, 0), breadcrumb: int = 0)
int | draw_list_begin_for_screen(screen: int = 0, clear_color: Color = Color(0, 0, 0, 1))
PackedInt64Array | draw_list_begin_split(framebuffer: RID, splits: int, initial_color_action: InitialAction, final_color_action: FinalAction, initial_depth_action: InitialAction, final_depth_action: FinalAction, clear_color_values: PackedColorArray = PackedColorArray(), clear_depth: float = 1.0, clear_stencil: int = 0, region: Rect2 = Rect2(0, 0, 0, 0), storage_textures: Array[RID] = [])
void | draw_list_bind_index_array(draw_list: int, index_array: RID)
void | draw_list_bind_render_pipeline(draw_list: int, render_pipeline: RID)
void | draw_list_bind_uniform_set(draw_list: int, uniform_set: RID, set_index: int)
void | draw_list_bind_vertex_array(draw_list: int, vertex_array: RID)
void | draw_list_bind_vertex_buffers_format(draw_list: int, vertex_format: int, vertex_count: int, vertex_buffers: Array[RID], offsets: PackedInt64Array = PackedInt64Array())
void | draw_list_disable_scissor(draw_list: int)
void | draw_list_draw(draw_list: int, use_indices: bool, instances: int, procedural_vertex_count: int = 0)
void | draw_list_draw_indirect(draw_list: int, use_indices: bool, buffer: RID, offset: int = 0, draw_count: int = 1, stride: int = 0)
void | draw_list_enable_scissor(draw_list: int, rect: Rect2 = Rect2(0, 0, 0, 0))
void | draw_list_end()
void | draw_list_set_blend_constants(draw_list: int, color: Color)
void | draw_list_set_push_constant(draw_list: int, buffer: PackedByteArray, size_bytes: int)
int | draw_list_switch_to_next_pass()
PackedInt64Array | draw_list_switch_to_next_pass_split(splits: int)
RID | framebuffer_create(textures: Array[RID], validate_with_format: int = -1, view_count: int = 1)
RID | framebuffer_create_empty(size: Vector2i, samples: TextureSamples = 0, validate_with_format: int = -1)
RID | framebuffer_create_multipass(textures: Array[RID], passes: Array[RDFramebufferPass], validate_with_format: int = -1, view_count: int = 1)
int | framebuffer_format_create(attachments: Array[RDAttachmentFormat], view_count: int = 1)
int | framebuffer_format_create_empty(samples: TextureSamples = 0)
int | framebuffer_format_create_multipass(attachments: Array[RDAttachmentFormat], passes: Array[RDFramebufferPass], view_count: int = 1)
TextureSamples | framebuffer_format_get_texture_samples(format: int, render_pass: int = 0)
int | framebuffer_get_format(framebuffer: RID)
bool | framebuffer_is_valid(framebuffer: RID) const
void | free_rid(rid: RID)
void | full_barrier()
int | get_captured_timestamp_cpu_time(index: int) const
int | get_captured_timestamp_gpu_time(index: int) const
String | get_captured_timestamp_name(index: int) const
int | get_captured_timestamps_count() const
int | get_captured_timestamps_frame() const
int | get_device_allocation_count() const
int | get_device_allocs_by_object_type(type: int) const
int | get_device_memory_by_object_type(type: int) const
String | get_device_name() const
String | get_device_pipeline_cache_uuid() const
int | get_device_total_memory() const
String | get_device_vendor_name() const
int | get_driver_allocation_count() const
int | get_driver_allocs_by_object_type(type: int) const
String | get_driver_and_device_memory_report() const
int | get_driver_memory_by_object_type(type: int) const
int | get_driver_resource(resource: DriverResource, rid: RID, index: int)
int | get_driver_total_memory() const
int | get_frame_delay() const
int | get_memory_usage(type: MemoryType) const
String | get_perf_report() const
String | get_tracked_object_name(type_index: int) const
int | get_tracked_object_type_count() const
bool | has_feature(feature: Features) const
RID | hit_sbt_create(raytracing_pipeline: RID, initial_hit_group_capacity: int)
int | hit_sbt_range_alloc(hit_sbt: RID, hit_group_count: int)
Error | hit_sbt_range_free(hit_sbt: RID, range: int)
Error | hit_sbt_range_update(hit_sbt: RID, range: int, offset: int, hit_group_indices: PackedInt32Array)
Error | hit_sbt_set_pipeline(hit_sbt: RID, raytracing_pipeline: RID)
RID | index_array_create(index_buffer: RID, index_offset: int, index_count: int)
RID | index_buffer_create(size_indices: int, format: IndexBufferFormat, data: PackedByteArray = PackedByteArray(), use_restart_indices: bool = false, creation_bits: BitField[BufferCreationBits] = 0)
int | limit_get(limit: Limit) const
int | raytracing_list_begin()
void | raytracing_list_bind_raytracing_pipeline(raytracing_list: int, raytracing_pipeline: RID)
void | raytracing_list_bind_uniform_set(raytracing_list: int, uniform_set: RID, set_index: int)
void | raytracing_list_end()
void | raytracing_list_set_push_constant(raytracing_list: int, buffer: PackedByteArray, size_bytes: int)
void | raytracing_list_trace_rays(raytracing_list: int, raygen_shader_index: int, hit_sbt: RID, width: int, height: int, depth: int)
RID | raytracing_pipeline_create(raygen_shaders: Array[RDPipelineShader], miss_shaders: Array[RDPipelineShader], hit_groups: Array[RDHitGroup], max_trace_recursion_depth: int)
bool | raytracing_pipeline_is_valid(raytracing_pipeline: RID)
RID | render_pipeline_create(shader: RID, framebuffer_format: int, vertex_format: int, primitive: RenderPrimitive, rasterization_state: RDPipelineRasterizationState, multisample_state: RDPipelineMultisampleState, stencil_state: RDPipelineDepthStencilState, color_blend_state: RDPipelineColorBlendState, dynamic_state_flags: BitField[PipelineDynamicStateFlags] = 0, for_render_pass: int = 0, specialization_constants: Array[RDPipelineSpecializationConstant] = [])
bool | render_pipeline_is_valid(render_pipeline: RID)
RID | sampler_create(state: RDSamplerState)
bool | sampler_is_format_supported_for_filter(format: DataFormat, sampler_filter: SamplerFilter) const
int | screen_get_framebuffer_format(screen: int = 0) const
int | screen_get_height(screen: int = 0) const
int | screen_get_width(screen: int = 0) const
void | set_resource_name(id: RID, name: String)
PackedByteArray | shader_compile_binary_from_spirv(spirv_data: RDShaderSPIRV, name: String = "")
RDShaderSPIRV | shader_compile_spirv_from_source(shader_source: RDShaderSource, allow_cache: bool = true)
RID | shader_create_from_bytecode(binary_data: PackedByteArray, placeholder_rid: RID = RID())
RID | shader_create_from_spirv(spirv_data: RDShaderSPIRV, name: String = "")
RID | shader_create_placeholder()
int | shader_get_vertex_input_attribute_mask(shader: RID)
RID | storage_buffer_create(size_bytes: int, data: PackedByteArray = PackedByteArray(), usage: BitField[StorageBufferUsage] = 0, creation_bits: BitField[BufferCreationBits] = 0)
void | submit()
void | sync()
RID | texture_buffer_create(size_bytes: int, format: DataFormat, data: PackedByteArray = PackedByteArray())
Error | texture_clear(texture: RID, color: Color, base_mipmap: int, mipmap_count: int, base_layer: int, layer_count: int)
Error | texture_copy(from_texture: RID, to_texture: RID, from_pos: Vector3, to_pos: Vector3, size: Vector3, src_mipmap: int, dst_mipmap: int, src_layer: int, dst_layer: int)
RID | texture_create(format: RDTextureFormat, view: RDTextureView, data: Array[PackedByteArray] = [])
RID | texture_create_from_extension(type: TextureType, format: DataFormat, samples: TextureSamples, usage_flags: BitField[TextureUsageBits], image: int, width: int, height: int, depth: int, layers: int, mipmaps: int = 1)
RID | texture_create_shared(view: RDTextureView, with_texture: RID)
RID | texture_create_shared_from_slice(view: RDTextureView, with_texture: RID, layer: int, mipmap: int, mipmaps: int = 1, slice_type: TextureSliceType = 0)
PackedByteArray | texture_get_data(texture: RID, layer: int)
Error | texture_get_data_async(texture: RID, layer: int, callback: Callable)
RDTextureFormat | texture_get_format(texture: RID)
int | texture_get_native_handle(texture: RID)
bool | texture_is_discardable(texture: RID)
bool | texture_is_format_supported_for_usage(format: DataFormat, usage_flags: BitField[TextureUsageBits]) const
bool | texture_is_shared(texture: RID)
bool | texture_is_valid(texture: RID)
Error | texture_resolve_multisample(from_texture: RID, to_texture: RID)
void | texture_set_discardable(texture: RID, discardable: bool)
Error | texture_update(texture: RID, layer: int, data: PackedByteArray)
Error | tlas_build(tlas: RID, instances: Array[RDAccelerationStructureInstance])
RID | tlas_create(max_instance_count: int, flags: BitField[AccelerationStructureFlagBits])
RID | uniform_buffer_create(size_bytes: int, data: PackedByteArray = PackedByteArray(), creation_bits: BitField[BufferCreationBits] = 0)
RID | uniform_set_create(uniforms: Array[RDUniform], shader: RID, shader_set: int)
bool | uniform_set_is_valid(uniform_set: RID)
RID | vertex_array_create(vertex_count: int, vertex_format: int, src_buffers: Array[RID], offsets: PackedInt64Array = PackedInt64Array())
RID | vertex_buffer_create(size_bytes: int, data: PackedByteArray = PackedByteArray(), creation_bits: BitField[BufferCreationBits] = 0)
int | vertex_format_create(vertex_descriptions: Array[RDVertexAttribute])

---

## Enumerations

enum DeviceType
DeviceType DEVICE_TYPE_OTHER = 0

Rendering device type does not match any of the other enum values or is unknown.

DeviceType DEVICE_TYPE_INTEGRATED_GPU = 1

Rendering device is an integrated GPU, which is typically (but not always) slower than dedicated GPUs (DEVICE_TYPE_DISCRETE_GPU). On Android and iOS, the rendering device type is always considered to be DEVICE_TYPE_INTEGRATED_GPU.

DeviceType DEVICE_TYPE_DISCRETE_GPU = 2

Rendering device is a dedicated GPU, which is typically (but not always) faster than integrated GPUs (DEVICE_TYPE_INTEGRATED_GPU).

DeviceType DEVICE_TYPE_VIRTUAL_GPU = 3

Rendering device is an emulated GPU in a virtual environment. This is typically much slower than the host GPU, which means the expected performance level on a dedicated GPU will be roughly equivalent to DEVICE_TYPE_INTEGRATED_GPU. Virtual machine GPU passthrough (such as VFIO) will not report the device type as DEVICE_TYPE_VIRTUAL_GPU. Instead, the host GPU's device type will be reported as if the GPU was not emulated.

DeviceType DEVICE_TYPE_CPU = 4

Rendering device is provided by software emulation (such as Lavapipe or SwiftShader [https://github.com/google/swiftshader]). This is the slowest kind of rendering device available; it's typically much slower than DEVICE_TYPE_INTEGRATED_GPU.

DeviceType DEVICE_TYPE_MAX = 5

Represents the size of the DeviceType enum.

---

enum DriverResource
DriverResource DRIVER_RESOURCE_LOGICAL_DEVICE = 0

Specific device object based on a physical device (rid parameter is ignored).

- Vulkan: Vulkan device driver resource (VkDevice).
- D3D12: D3D12 device driver resource (ID3D12Device).
- Metal: Metal device driver resource (MTLDevice).

DriverResource DRIVER_RESOURCE_PHYSICAL_DEVICE = 1

Physical device the specific logical device is based on (rid parameter is ignored).

- Vulkan: VkPhysicalDevice.
- D3D12: IDXGIAdapter.

DriverResource DRIVER_RESOURCE_TOPMOST_OBJECT = 2

Top-most graphics API entry object (rid parameter is ignored).

- Vulkan: VkInstance.

DriverResource DRIVER_RESOURCE_COMMAND_QUEUE = 3

The main graphics-compute command queue (rid parameter is ignored).

- Vulkan: VkQueue.
- D3D12: ID3D12CommandQueue.
- Metal: MTLCommandQueue.

DriverResource DRIVER_RESOURCE_QUEUE_FAMILY = 4

The specific family the main queue belongs to (rid parameter is ignored).

- Vulkan: The queue family index, a uint32_t.

DriverResource DRIVER_RESOURCE_TEXTURE = 5

- Vulkan: VkImage.
- D3D12: ID3D12Resource.

DriverResource DRIVER_RESOURCE_TEXTURE_VIEW = 6

The view of an owned or shared texture.

- Vulkan: VkImageView.
- D3D12: ID3D12Resource.

DriverResource DRIVER_RESOURCE_TEXTURE_DATA_FORMAT = 7

The native id of the data format of the texture.

- Vulkan: VkFormat.
- D3D12: DXGI_FORMAT.

DriverResource DRIVER_RESOURCE_SAMPLER = 8

- Vulkan: VkSampler.

DriverResource DRIVER_RESOURCE_UNIFORM_SET = 9

- Vulkan: VkDescriptorSet.

DriverResource DRIVER_RESOURCE_BUFFER = 10

Buffer of any kind of (storage, vertex, etc.).

- Vulkan: VkBuffer.
- D3D12: ID3D12Resource.

DriverResource DRIVER_RESOURCE_COMPUTE_PIPELINE = 11

- Vulkan: VkPipeline.
- Metal: MTLComputePipelineState.

DriverResource DRIVER_RESOURCE_RENDER_PIPELINE = 12

- Vulkan: VkPipeline.
- Metal: MTLRenderPipelineState.

DriverResource DRIVER_RESOURCE_VULKAN_DEVICE = 0

Deprecated: Use DRIVER_RESOURCE_LOGICAL_DEVICE instead.

DriverResource DRIVER_RESOURCE_VULKAN_PHYSICAL_DEVICE = 1

Deprecated: Use DRIVER_RESOURCE_PHYSICAL_DEVICE instead.

DriverResource DRIVER_RESOURCE_VULKAN_INSTANCE = 2

Deprecated: Use DRIVER_RESOURCE_TOPMOST_OBJECT instead.

DriverResource DRIVER_RESOURCE_VULKAN_QUEUE = 3

Deprecated: Use DRIVER_RESOURCE_COMMAND_QUEUE instead.

DriverResource DRIVER_RESOURCE_VULKAN_QUEUE_FAMILY_INDEX = 4

Deprecated: Use DRIVER_RESOURCE_QUEUE_FAMILY instead.

DriverResource DRIVER_RESOURCE_VULKAN_IMAGE = 5

Deprecated: Use DRIVER_RESOURCE_TEXTURE instead.

DriverResource DRIVER_RESOURCE_VULKAN_IMAGE_VIEW = 6

Deprecated: Use DRIVER_RESOURCE_TEXTURE_VIEW instead.

DriverResource DRIVER_RESOURCE_VULKAN_IMAGE_NATIVE_TEXTURE_FORMAT = 7

Deprecated: Use DRIVER_RESOURCE_TEXTURE_DATA_FORMAT instead.

DriverResource DRIVER_RESOURCE_VULKAN_SAMPLER = 8

Deprecated: Use DRIVER_RESOURCE_SAMPLER instead.

DriverResource DRIVER_RESOURCE_VULKAN_DESCRIPTOR_SET = 9

Deprecated: Use DRIVER_RESOURCE_UNIFORM_SET instead.

DriverResource DRIVER_RESOURCE_VULKAN_BUFFER = 10

Deprecated: Use DRIVER_RESOURCE_BUFFER instead.

DriverResource DRIVER_RESOURCE_VULKAN_COMPUTE_PIPELINE = 11

Deprecated: Use DRIVER_RESOURCE_COMPUTE_PIPELINE instead.

DriverResource DRIVER_RESOURCE_VULKAN_RENDER_PIPELINE = 12

Deprecated: Use DRIVER_RESOURCE_RENDER_PIPELINE instead.

---

enum DataFormat
DataFormat DATA_FORMAT_R4G4_UNORM_PACK8 = 0

4-bit-per-channel red/green channel data format, packed into 8 bits. Values are in the [0.0, 1.0] range.

Note: More information on all data formats can be found on the Identification of formats [https://registry.khronos.org/vulkan/specs/1.1/html/vkspec.html#_identification_of_formats] section of the Vulkan specification, as well as the VkFormat [https://registry.khronos.org/vulkan/specs/1.3-extensions/man/html/VkFormat.html] enum.

DataFormat DATA_FORMAT_R4G4B4A4_UNORM_PACK16 = 1

4-bit-per-channel red/green/blue/alpha channel data format, packed into 16 bits. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_B4G4R4A4_UNORM_PACK16 = 2

4-bit-per-channel blue/green/red/alpha channel data format, packed into 16 bits. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_R5G6B5_UNORM_PACK16 = 3

Red/green/blue channel data format with 5 bits of red, 6 bits of green and 5 bits of blue, packed into 16 bits. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_B5G6R5_UNORM_PACK16 = 4

Blue/green/red channel data format with 5 bits of blue, 6 bits of green and 5 bits of red, packed into 16 bits. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_R5G5B5A1_UNORM_PACK16 = 5

Red/green/blue/alpha channel data format with 5 bits of red, 6 bits of green, 5 bits of blue and 1 bit of alpha, packed into 16 bits. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_B5G5R5A1_UNORM_PACK16 = 6

Blue/green/red/alpha channel data format with 5 bits of blue, 6 bits of green, 5 bits of red and 1 bit of alpha, packed into 16 bits. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_A1R5G5B5_UNORM_PACK16 = 7

Alpha/red/green/blue channel data format with 1 bit of alpha, 5 bits of red, 6 bits of green and 5 bits of blue, packed into 16 bits. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_R8_UNORM = 8

8-bit-per-channel unsigned floating-point red channel data format with normalized value. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_R8_SNORM = 9

8-bit-per-channel signed floating-point red channel data format with normalized value. Values are in the [-1.0, 1.0] range.

DataFormat DATA_FORMAT_R8_USCALED = 10

8-bit-per-channel unsigned floating-point red channel data format with scaled value (value is converted from integer to float). Values are in the [0.0, 255.0] range.

DataFormat DATA_FORMAT_R8_SSCALED = 11

8-bit-per-channel signed floating-point red channel data format with scaled value (value is converted from integer to float). Values are in the [-127.0, 127.0] range.

DataFormat DATA_FORMAT_R8_UINT = 12

8-bit-per-channel unsigned integer red channel data format. Values are in the [0, 255] range.

DataFormat DATA_FORMAT_R8_SINT = 13

8-bit-per-channel signed integer red channel data format. Values are in the [-127, 127] range.

DataFormat DATA_FORMAT_R8_SRGB = 14

8-bit-per-channel unsigned floating-point red channel data format with normalized value and nonlinear sRGB encoding. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_R8G8_UNORM = 15

8-bit-per-channel unsigned floating-point red/green channel data format with normalized value. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_R8G8_SNORM = 16

8-bit-per-channel signed floating-point red/green channel data format with normalized value. Values are in the [-1.0, 1.0] range.

DataFormat DATA_FORMAT_R8G8_USCALED = 17

8-bit-per-channel unsigned floating-point red/green channel data format with scaled value (value is converted from integer to float). Values are in the [0.0, 255.0] range.

DataFormat DATA_FORMAT_R8G8_SSCALED = 18

8-bit-per-channel signed floating-point red/green channel data format with scaled value (value is converted from integer to float). Values are in the [-127.0, 127.0] range.

DataFormat DATA_FORMAT_R8G8_UINT = 19

8-bit-per-channel unsigned integer red/green channel data format. Values are in the [0, 255] range.

DataFormat DATA_FORMAT_R8G8_SINT = 20

8-bit-per-channel signed integer red/green channel data format. Values are in the [-127, 127] range.

DataFormat DATA_FORMAT_R8G8_SRGB = 21

8-bit-per-channel unsigned floating-point red/green channel data format with normalized value and nonlinear sRGB encoding. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_R8G8B8_UNORM = 22

8-bit-per-channel unsigned floating-point red/green/blue channel data format with normalized value. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_R8G8B8_SNORM = 23

8-bit-per-channel signed floating-point red/green/blue channel data format with normalized value. Values are in the [-1.0, 1.0] range.

DataFormat DATA_FORMAT_R8G8B8_USCALED = 24

8-bit-per-channel unsigned floating-point red/green/blue channel data format with scaled value (value is converted from integer to float). Values are in the [0.0, 255.0] range.

DataFormat DATA_FORMAT_R8G8B8_SSCALED = 25

8-bit-per-channel signed floating-point red/green/blue channel data format with scaled value (value is converted from integer to float). Values are in the [-127.0, 127.0] range.

DataFormat DATA_FORMAT_R8G8B8_UINT = 26

8-bit-per-channel unsigned integer red/green/blue channel data format. Values are in the [0, 255] range.

DataFormat DATA_FORMAT_R8G8B8_SINT = 27

8-bit-per-channel signed integer red/green/blue channel data format. Values are in the [-127, 127] range.

DataFormat DATA_FORMAT_R8G8B8_SRGB = 28

8-bit-per-channel unsigned floating-point red/green/blue channel data format with normalized value and nonlinear sRGB encoding. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_B8G8R8_UNORM = 29

8-bit-per-channel unsigned floating-point blue/green/red channel data format with normalized value. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_B8G8R8_SNORM = 30

8-bit-per-channel signed floating-point blue/green/red channel data format with normalized value. Values are in the [-1.0, 1.0] range.

DataFormat DATA_FORMAT_B8G8R8_USCALED = 31

8-bit-per-channel unsigned floating-point blue/green/red channel data format with scaled value (value is converted from integer to float). Values are in the [0.0, 255.0] range.

DataFormat DATA_FORMAT_B8G8R8_SSCALED = 32

8-bit-per-channel signed floating-point blue/green/red channel data format with scaled value (value is converted from integer to float). Values are in the [-127.0, 127.0] range.

DataFormat DATA_FORMAT_B8G8R8_UINT = 33

8-bit-per-channel unsigned integer blue/green/red channel data format. Values are in the [0, 255] range.

DataFormat DATA_FORMAT_B8G8R8_SINT = 34

8-bit-per-channel signed integer blue/green/red channel data format. Values are in the [-127, 127] range.

DataFormat DATA_FORMAT_B8G8R8_SRGB = 35

8-bit-per-channel unsigned floating-point blue/green/red data format with normalized value and nonlinear sRGB encoding. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_R8G8B8A8_UNORM = 36

8-bit-per-channel unsigned floating-point red/green/blue/alpha channel data format with normalized value. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_R8G8B8A8_SNORM = 37

8-bit-per-channel signed floating-point red/green/blue/alpha channel data format with normalized value. Values are in the [-1.0, 1.0] range.

DataFormat DATA_FORMAT_R8G8B8A8_USCALED = 38

8-bit-per-channel unsigned floating-point red/green/blue/alpha channel data format with scaled value (value is converted from integer to float). Values are in the [0.0, 255.0] range.

DataFormat DATA_FORMAT_R8G8B8A8_SSCALED = 39

8-bit-per-channel signed floating-point red/green/blue/alpha channel data format with scaled value (value is converted from integer to float). Values are in the [-127.0, 127.0] range.

DataFormat DATA_FORMAT_R8G8B8A8_UINT = 40

8-bit-per-channel unsigned integer red/green/blue/alpha channel data format. Values are in the [0, 255] range.

DataFormat DATA_FORMAT_R8G8B8A8_SINT = 41

8-bit-per-channel signed integer red/green/blue/alpha channel data format. Values are in the [-127, 127] range.

DataFormat DATA_FORMAT_R8G8B8A8_SRGB = 42

8-bit-per-channel unsigned floating-point red/green/blue/alpha channel data format with normalized value and nonlinear sRGB encoding. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_B8G8R8A8_UNORM = 43

8-bit-per-channel unsigned floating-point blue/green/red/alpha channel data format with normalized value. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_B8G8R8A8_SNORM = 44

8-bit-per-channel signed floating-point blue/green/red/alpha channel data format with normalized value. Values are in the [-1.0, 1.0] range.

DataFormat DATA_FORMAT_B8G8R8A8_USCALED = 45

8-bit-per-channel unsigned floating-point blue/green/red/alpha channel data format with scaled value (value is converted from integer to float). Values are in the [0.0, 255.0] range.

DataFormat DATA_FORMAT_B8G8R8A8_SSCALED = 46

8-bit-per-channel signed floating-point blue/green/red/alpha channel data format with scaled value (value is converted from integer to float). Values are in the [-127.0, 127.0] range.

DataFormat DATA_FORMAT_B8G8R8A8_UINT = 47

8-bit-per-channel unsigned integer blue/green/red/alpha channel data format. Values are in the [0, 255] range.

DataFormat DATA_FORMAT_B8G8R8A8_SINT = 48

8-bit-per-channel signed integer blue/green/red/alpha channel data format. Values are in the [-127, 127] range.

DataFormat DATA_FORMAT_B8G8R8A8_SRGB = 49

8-bit-per-channel unsigned floating-point blue/green/red/alpha channel data format with normalized value and nonlinear sRGB encoding. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_A8B8G8R8_UNORM_PACK32 = 50

8-bit-per-channel unsigned floating-point alpha/red/green/blue channel data format with normalized value, packed in 32 bits. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_A8B8G8R8_SNORM_PACK32 = 51

8-bit-per-channel signed floating-point alpha/red/green/blue channel data format with normalized value, packed in 32 bits. Values are in the [-1.0, 1.0] range.

DataFormat DATA_FORMAT_A8B8G8R8_USCALED_PACK32 = 52

8-bit-per-channel unsigned floating-point alpha/red/green/blue channel data format with scaled value (value is converted from integer to float), packed in 32 bits. Values are in the [0.0, 255.0] range.

DataFormat DATA_FORMAT_A8B8G8R8_SSCALED_PACK32 = 53

8-bit-per-channel signed floating-point alpha/red/green/blue channel data format with scaled value (value is converted from integer to float), packed in 32 bits. Values are in the [-127.0, 127.0] range.

DataFormat DATA_FORMAT_A8B8G8R8_UINT_PACK32 = 54

8-bit-per-channel unsigned integer alpha/red/green/blue channel data format, packed in 32 bits. Values are in the [0, 255] range.

DataFormat DATA_FORMAT_A8B8G8R8_SINT_PACK32 = 55

8-bit-per-channel signed integer alpha/red/green/blue channel data format, packed in 32 bits. Values are in the [-127, 127] range.

DataFormat DATA_FORMAT_A8B8G8R8_SRGB_PACK32 = 56

8-bit-per-channel unsigned floating-point alpha/red/green/blue channel data format with normalized value and nonlinear sRGB encoding, packed in 32 bits. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_A2R10G10B10_UNORM_PACK32 = 57

Unsigned floating-point alpha/red/green/blue channel data format with normalized value, packed in 32 bits. Format contains 2 bits of alpha, 10 bits of red, 10 bits of green and 10 bits of blue. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_A2R10G10B10_SNORM_PACK32 = 58

Signed floating-point alpha/red/green/blue channel data format with normalized value, packed in 32 bits. Format contains 2 bits of alpha, 10 bits of red, 10 bits of green and 10 bits of blue. Values are in the [-1.0, 1.0] range.

DataFormat DATA_FORMAT_A2R10G10B10_USCALED_PACK32 = 59

Unsigned floating-point alpha/red/green/blue channel data format with normalized value, packed in 32 bits. Format contains 2 bits of alpha, 10 bits of red, 10 bits of green and 10 bits of blue. Values are in the [0.0, 1023.0] range for red/green/blue and [0.0, 3.0] for alpha.

DataFormat DATA_FORMAT_A2R10G10B10_SSCALED_PACK32 = 60

Signed floating-point alpha/red/green/blue channel data format with normalized value, packed in 32 bits. Format contains 2 bits of alpha, 10 bits of red, 10 bits of green and 10 bits of blue. Values are in the [-511.0, 511.0] range for red/green/blue and [-1.0, 1.0] for alpha.

DataFormat DATA_FORMAT_A2R10G10B10_UINT_PACK32 = 61

Unsigned integer alpha/red/green/blue channel data format with normalized value, packed in 32 bits. Format contains 2 bits of alpha, 10 bits of red, 10 bits of green and 10 bits of blue. Values are in the [0, 1023] range for red/green/blue and [0, 3] for alpha.

DataFormat DATA_FORMAT_A2R10G10B10_SINT_PACK32 = 62

Signed integer alpha/red/green/blue channel data format with normalized value, packed in 32 bits. Format contains 2 bits of alpha, 10 bits of red, 10 bits of green and 10 bits of blue. Values are in the [-511, 511] range for red/green/blue and [-1, 1] for alpha.

DataFormat DATA_FORMAT_A2B10G10R10_UNORM_PACK32 = 63

Unsigned floating-point alpha/blue/green/red channel data format with normalized value, packed in 32 bits. Format contains 2 bits of alpha, 10 bits of blue, 10 bits of green and 10 bits of red. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_A2B10G10R10_SNORM_PACK32 = 64

Signed floating-point alpha/blue/green/red channel data format with normalized value, packed in 32 bits. Format contains 2 bits of alpha, 10 bits of blue, 10 bits of green and 10 bits of red. Values are in the [-1.0, 1.0] range.

DataFormat DATA_FORMAT_A2B10G10R10_USCALED_PACK32 = 65

Unsigned floating-point alpha/blue/green/red channel data format with normalized value, packed in 32 bits. Format contains 2 bits of alpha, 10 bits of blue, 10 bits of green and 10 bits of red. Values are in the [0.0, 1023.0] range for blue/green/red and [0.0, 3.0] for alpha.

DataFormat DATA_FORMAT_A2B10G10R10_SSCALED_PACK32 = 66

Signed floating-point alpha/blue/green/red channel data format with normalized value, packed in 32 bits. Format contains 2 bits of alpha, 10 bits of blue, 10 bits of green and 10 bits of red. Values are in the [-511.0, 511.0] range for blue/green/red and [-1.0, 1.0] for alpha.

DataFormat DATA_FORMAT_A2B10G10R10_UINT_PACK32 = 67

Unsigned integer alpha/blue/green/red channel data format with normalized value, packed in 32 bits. Format contains 2 bits of alpha, 10 bits of blue, 10 bits of green and 10 bits of red. Values are in the [0, 1023] range for blue/green/red and [0, 3] for alpha.

DataFormat DATA_FORMAT_A2B10G10R10_SINT_PACK32 = 68

Signed integer alpha/blue/green/red channel data format with normalized value, packed in 32 bits. Format contains 2 bits of alpha, 10 bits of blue, 10 bits of green and 10 bits of red. Values are in the [-511, 511] range for blue/green/red and [-1, 1] for alpha.

DataFormat DATA_FORMAT_R16_UNORM = 69

16-bit-per-channel unsigned floating-point red channel data format with normalized value. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_R16_SNORM = 70

16-bit-per-channel signed floating-point red channel data format with normalized value. Values are in the [-1.0, 1.0] range.

DataFormat DATA_FORMAT_R16_USCALED = 71

16-bit-per-channel unsigned floating-point red channel data format with scaled value (value is converted from integer to float). Values are in the [0.0, 65535.0] range.

DataFormat DATA_FORMAT_R16_SSCALED = 72

16-bit-per-channel signed floating-point red channel data format with scaled value (value is converted from integer to float). Values are in the [-32767.0, 32767.0] range.

DataFormat DATA_FORMAT_R16_UINT = 73

16-bit-per-channel unsigned integer red channel data format. Values are in the [0.0, 65535] range.

DataFormat DATA_FORMAT_R16_SINT = 74

16-bit-per-channel signed integer red channel data format. Values are in the [-32767, 32767] range.

DataFormat DATA_FORMAT_R16_SFLOAT = 75

16-bit-per-channel signed floating-point red channel data format with the value stored as-is.

DataFormat DATA_FORMAT_R16G16_UNORM = 76

16-bit-per-channel unsigned floating-point red/green channel data format with normalized value. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_R16G16_SNORM = 77

16-bit-per-channel signed floating-point red/green channel data format with normalized value. Values are in the [-1.0, 1.0] range.

DataFormat DATA_FORMAT_R16G16_USCALED = 78

16-bit-per-channel unsigned floating-point red/green channel data format with scaled value (value is converted from integer to float). Values are in the [0.0, 65535.0] range.

DataFormat DATA_FORMAT_R16G16_SSCALED = 79

16-bit-per-channel signed floating-point red/green channel data format with scaled value (value is converted from integer to float). Values are in the [-32767.0, 32767.0] range.

DataFormat DATA_FORMAT_R16G16_UINT = 80

16-bit-per-channel unsigned integer red/green channel data format. Values are in the [0.0, 65535] range.

DataFormat DATA_FORMAT_R16G16_SINT = 81

16-bit-per-channel signed integer red/green channel data format. Values are in the [-32767, 32767] range.

DataFormat DATA_FORMAT_R16G16_SFLOAT = 82

16-bit-per-channel signed floating-point red/green channel data format with the value stored as-is.

DataFormat DATA_FORMAT_R16G16B16_UNORM = 83

16-bit-per-channel unsigned floating-point red/green/blue channel data format with normalized value. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_R16G16B16_SNORM = 84

16-bit-per-channel signed floating-point red/green/blue channel data format with normalized value. Values are in the [-1.0, 1.0] range.

DataFormat DATA_FORMAT_R16G16B16_USCALED = 85

16-bit-per-channel unsigned floating-point red/green/blue channel data format with scaled value (value is converted from integer to float). Values are in the [0.0, 65535.0] range.

DataFormat DATA_FORMAT_R16G16B16_SSCALED = 86

16-bit-per-channel signed floating-point red/green/blue channel data format with scaled value (value is converted from integer to float). Values are in the [-32767.0, 32767.0] range.

DataFormat DATA_FORMAT_R16G16B16_UINT = 87

16-bit-per-channel unsigned integer red/green/blue channel data format. Values are in the [0.0, 65535] range.

DataFormat DATA_FORMAT_R16G16B16_SINT = 88

16-bit-per-channel signed integer red/green/blue channel data format. Values are in the [-32767, 32767] range.

DataFormat DATA_FORMAT_R16G16B16_SFLOAT = 89

16-bit-per-channel signed floating-point red/green/blue channel data format with the value stored as-is.

DataFormat DATA_FORMAT_R16G16B16A16_UNORM = 90

16-bit-per-channel unsigned floating-point red/green/blue/alpha channel data format with normalized value. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_R16G16B16A16_SNORM = 91

16-bit-per-channel signed floating-point red/green/blue/alpha channel data format with normalized value. Values are in the [-1.0, 1.0] range.

DataFormat DATA_FORMAT_R16G16B16A16_USCALED = 92

16-bit-per-channel unsigned floating-point red/green/blue/alpha channel data format with scaled value (value is converted from integer to float). Values are in the [0.0, 65535.0] range.

DataFormat DATA_FORMAT_R16G16B16A16_SSCALED = 93

16-bit-per-channel signed floating-point red/green/blue/alpha channel data format with scaled value (value is converted from integer to float). Values are in the [-32767.0, 32767.0] range.

DataFormat DATA_FORMAT_R16G16B16A16_UINT = 94

16-bit-per-channel unsigned integer red/green/blue/alpha channel data format. Values are in the [0.0, 65535] range.

DataFormat DATA_FORMAT_R16G16B16A16_SINT = 95

16-bit-per-channel signed integer red/green/blue/alpha channel data format. Values are in the [-32767, 32767] range.

DataFormat DATA_FORMAT_R16G16B16A16_SFLOAT = 96

16-bit-per-channel signed floating-point red/green/blue/alpha channel data format with the value stored as-is.

DataFormat DATA_FORMAT_R32_UINT = 97

32-bit-per-channel unsigned integer red channel data format. Values are in the [0, 2^32 - 1] range.

DataFormat DATA_FORMAT_R32_SINT = 98

32-bit-per-channel signed integer red channel data format. Values are in the [2^31 + 1, 2^31 - 1] range.

DataFormat DATA_FORMAT_R32_SFLOAT = 99

32-bit-per-channel signed floating-point red channel data format with the value stored as-is.

DataFormat DATA_FORMAT_R32G32_UINT = 100

32-bit-per-channel unsigned integer red/green channel data format. Values are in the [0, 2^32 - 1] range.

DataFormat DATA_FORMAT_R32G32_SINT = 101

32-bit-per-channel signed integer red/green channel data format. Values are in the [2^31 + 1, 2^31 - 1] range.

DataFormat DATA_FORMAT_R32G32_SFLOAT = 102

32-bit-per-channel signed floating-point red/green channel data format with the value stored as-is.

DataFormat DATA_FORMAT_R32G32B32_UINT = 103

32-bit-per-channel unsigned integer red/green/blue channel data format. Values are in the [0, 2^32 - 1] range.

DataFormat DATA_FORMAT_R32G32B32_SINT = 104

32-bit-per-channel signed integer red/green/blue channel data format. Values are in the [2^31 + 1, 2^31 - 1] range.

DataFormat DATA_FORMAT_R32G32B32_SFLOAT = 105

32-bit-per-channel signed floating-point red/green/blue channel data format with the value stored as-is.

DataFormat DATA_FORMAT_R32G32B32A32_UINT = 106

32-bit-per-channel unsigned integer red/green/blue/alpha channel data format. Values are in the [0, 2^32 - 1] range.

DataFormat DATA_FORMAT_R32G32B32A32_SINT = 107

32-bit-per-channel signed integer red/green/blue/alpha channel data format. Values are in the [2^31 + 1, 2^31 - 1] range.

DataFormat DATA_FORMAT_R32G32B32A32_SFLOAT = 108

32-bit-per-channel signed floating-point red/green/blue/alpha channel data format with the value stored as-is.

DataFormat DATA_FORMAT_R64_UINT = 109

64-bit-per-channel unsigned integer red channel data format. Values are in the [0, 2^64 - 1] range.

DataFormat DATA_FORMAT_R64_SINT = 110

64-bit-per-channel signed integer red channel data format. Values are in the [2^63 + 1, 2^63 - 1] range.

DataFormat DATA_FORMAT_R64_SFLOAT = 111

64-bit-per-channel signed floating-point red channel data format with the value stored as-is.

DataFormat DATA_FORMAT_R64G64_UINT = 112

64-bit-per-channel unsigned integer red/green channel data format. Values are in the [0, 2^64 - 1] range.

DataFormat DATA_FORMAT_R64G64_SINT = 113

64-bit-per-channel signed integer red/green channel data format. Values are in the [2^63 + 1, 2^63 - 1] range.

DataFormat DATA_FORMAT_R64G64_SFLOAT = 114

64-bit-per-channel signed floating-point red/green channel data format with the value stored as-is.

DataFormat DATA_FORMAT_R64G64B64_UINT = 115

64-bit-per-channel unsigned integer red/green/blue channel data format. Values are in the [0, 2^64 - 1] range.

DataFormat DATA_FORMAT_R64G64B64_SINT = 116

64-bit-per-channel signed integer red/green/blue channel data format. Values are in the [2^63 + 1, 2^63 - 1] range.

DataFormat DATA_FORMAT_R64G64B64_SFLOAT = 117

64-bit-per-channel signed floating-point red/green/blue channel data format with the value stored as-is.

DataFormat DATA_FORMAT_R64G64B64A64_UINT = 118

64-bit-per-channel unsigned integer red/green/blue/alpha channel data format. Values are in the [0, 2^64 - 1] range.

DataFormat DATA_FORMAT_R64G64B64A64_SINT = 119

64-bit-per-channel signed integer red/green/blue/alpha channel data format. Values are in the [2^63 + 1, 2^63 - 1] range.

DataFormat DATA_FORMAT_R64G64B64A64_SFLOAT = 120

64-bit-per-channel signed floating-point red/green/blue/alpha channel data format with the value stored as-is.

DataFormat DATA_FORMAT_B10G11R11_UFLOAT_PACK32 = 121

Unsigned floating-point blue/green/red data format with the value stored as-is, packed in 32 bits. The format's precision is 10 bits of blue channel, 11 bits of green channel and 11 bits of red channel.

DataFormat DATA_FORMAT_E5B9G9R9_UFLOAT_PACK32 = 122

Unsigned floating-point exposure/blue/green/red data format with the value stored as-is, packed in 32 bits. The format's precision is 5 bits of exposure, 9 bits of blue channel, 9 bits of green channel and 9 bits of red channel.

DataFormat DATA_FORMAT_D16_UNORM = 123

16-bit unsigned floating-point depth data format with normalized value. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_X8_D24_UNORM_PACK32 = 124

24-bit unsigned floating-point depth data format with normalized value, plus 8 unused bits, packed in 32 bits. Values for depth are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_D32_SFLOAT = 125

32-bit signed floating-point depth data format with the value stored as-is.

DataFormat DATA_FORMAT_S8_UINT = 126

8-bit unsigned integer stencil data format.

DataFormat DATA_FORMAT_D16_UNORM_S8_UINT = 127

16-bit unsigned floating-point depth data format with normalized value, plus 8 bits of stencil in unsigned integer format. Values for depth are in the [0.0, 1.0] range. Values for stencil are in the [0, 255] range.

DataFormat DATA_FORMAT_D24_UNORM_S8_UINT = 128

24-bit unsigned floating-point depth data format with normalized value, plus 8 bits of stencil in unsigned integer format. Values for depth are in the [0.0, 1.0] range. Values for stencil are in the [0, 255] range.

DataFormat DATA_FORMAT_D32_SFLOAT_S8_UINT = 129

32-bit signed floating-point depth data format with the value stored as-is, plus 8 bits of stencil in unsigned integer format. Values for stencil are in the [0, 255] range.

DataFormat DATA_FORMAT_BC1_RGB_UNORM_BLOCK = 130

VRAM-compressed unsigned red/green/blue channel data format with normalized value. Values are in the [0.0, 1.0] range. The format's precision is 5 bits of red channel, 6 bits of green channel and 5 bits of blue channel. Using BC1 texture compression (also known as S3TC DXT1).

DataFormat DATA_FORMAT_BC1_RGB_SRGB_BLOCK = 131

VRAM-compressed unsigned red/green/blue channel data format with normalized value and nonlinear sRGB encoding. Values are in the [0.0, 1.0] range. The format's precision is 5 bits of red channel, 6 bits of green channel, and 5 bits of blue channel. Using BC1 texture compression (also known as S3TC DXT1).

DataFormat DATA_FORMAT_BC1_RGBA_UNORM_BLOCK = 132

VRAM-compressed unsigned red/green/blue/alpha channel data format with normalized value. Values are in the [0.0, 1.0] range. The format's precision is 5 bits of red channel, 6 bits of green channel, 5 bits of blue channel and 1 bit of alpha channel. Using BC1 texture compression (also known as S3TC DXT1).

DataFormat DATA_FORMAT_BC1_RGBA_SRGB_BLOCK = 133

VRAM-compressed unsigned red/green/blue/alpha channel data format with normalized value and nonlinear sRGB encoding. Values are in the [0.0, 1.0] range. The format's precision is 5 bits of red channel, 6 bits of green channel, 5 bits of blue channel, and 1 bit of alpha channel. Using BC1 texture compression (also known as S3TC DXT1).

DataFormat DATA_FORMAT_BC2_UNORM_BLOCK = 134

VRAM-compressed unsigned red/green/blue/alpha channel data format with normalized value. Values are in the [0.0, 1.0] range. The format's precision is 5 bits of red channel, 6 bits of green channel, 5 bits of blue channel and 4 bits of alpha channel. Using BC2 texture compression (also known as S3TC DXT3).

DataFormat DATA_FORMAT_BC2_SRGB_BLOCK = 135

VRAM-compressed unsigned red/green/blue/alpha channel data format with normalized value and nonlinear sRGB encoding. Values are in the [0.0, 1.0] range. The format's precision is 5 bits of red channel, 6 bits of green channel, 5 bits of blue channel, and 4 bits of alpha channel. Using BC2 texture compression (also known as S3TC DXT3).

DataFormat DATA_FORMAT_BC3_UNORM_BLOCK = 136

VRAM-compressed unsigned red/green/blue/alpha channel data format with normalized value. Values are in the [0.0, 1.0] range. The format's precision is 5 bits of red channel, 6 bits of green channel, 5 bits of blue channel and 8 bits of alpha channel. Using BC3 texture compression (also known as S3TC DXT5).

DataFormat DATA_FORMAT_BC3_SRGB_BLOCK = 137

VRAM-compressed unsigned red/green/blue/alpha channel data format with normalized value and nonlinear sRGB encoding. Values are in the [0.0, 1.0] range. The format's precision is 5 bits of red channel, 6 bits of green channel, 5 bits of blue channel, and 8 bits of alpha channel. Using BC3 texture compression (also known as S3TC DXT5).

DataFormat DATA_FORMAT_BC4_UNORM_BLOCK = 138

VRAM-compressed unsigned red channel data format with normalized value. Values are in the [0.0, 1.0] range. The format's precision is 8 bits of red channel. Using BC4 texture compression.

DataFormat DATA_FORMAT_BC4_SNORM_BLOCK = 139

VRAM-compressed signed red channel data format with normalized value. Values are in the [-1.0, 1.0] range. The format's precision is 8 bits of red channel. Using BC4 texture compression.

DataFormat DATA_FORMAT_BC5_UNORM_BLOCK = 140

VRAM-compressed unsigned red/green channel data format with normalized value. Values are in the [0.0, 1.0] range. The format's precision is 8 bits of red channel and 8 bits of green channel. Using BC5 texture compression (also known as S3TC RGTC).

DataFormat DATA_FORMAT_BC5_SNORM_BLOCK = 141

VRAM-compressed signed red/green channel data format with normalized value. Values are in the [-1.0, 1.0] range. The format's precision is 8 bits of red channel and 8 bits of green channel. Using BC5 texture compression (also known as S3TC RGTC).

DataFormat DATA_FORMAT_BC6H_UFLOAT_BLOCK = 142

VRAM-compressed unsigned red/green/blue channel data format with the floating-point value stored as-is. The format's precision is between 10 and 13 bits for the red/green/blue channels. Using BC6H texture compression (also known as BPTC HDR).

DataFormat DATA_FORMAT_BC6H_SFLOAT_BLOCK = 143

VRAM-compressed signed red/green/blue channel data format with the floating-point value stored as-is. The format's precision is between 10 and 13 bits for the red/green/blue channels. Using BC6H texture compression (also known as BPTC HDR).

DataFormat DATA_FORMAT_BC7_UNORM_BLOCK = 144

VRAM-compressed unsigned red/green/blue/alpha channel data format with normalized value. Values are in the [0.0, 1.0] range. The format's precision is between 4 and 7 bits for the red/green/blue channels and between 0 and 8 bits for the alpha channel. Also known as BPTC LDR.

DataFormat DATA_FORMAT_BC7_SRGB_BLOCK = 145

VRAM-compressed unsigned red/green/blue/alpha channel data format with normalized value and nonlinear sRGB encoding. Values are in the [0.0, 1.0] range. The format's precision is between 4 and 7 bits for the red/green/blue channels and between 0 and 8 bits for the alpha channel. Also known as BPTC LDR.

DataFormat DATA_FORMAT_ETC2_R8G8B8_UNORM_BLOCK = 146

VRAM-compressed unsigned red/green/blue channel data format with normalized value. Values are in the [0.0, 1.0] range. Using ETC2 texture compression.

DataFormat DATA_FORMAT_ETC2_R8G8B8_SRGB_BLOCK = 147

VRAM-compressed unsigned red/green/blue channel data format with normalized value and nonlinear sRGB encoding. Values are in the [0.0, 1.0] range. Using ETC2 texture compression.

DataFormat DATA_FORMAT_ETC2_R8G8B8A1_UNORM_BLOCK = 148

VRAM-compressed unsigned red/green/blue/alpha channel data format with normalized value. Values are in the [0.0, 1.0] range. Red/green/blue use 8 bit of precision each, with alpha using 1 bit of precision. Using ETC2 texture compression.

DataFormat DATA_FORMAT_ETC2_R8G8B8A1_SRGB_BLOCK = 149

VRAM-compressed unsigned red/green/blue/alpha channel data format with normalized value and nonlinear sRGB encoding. Values are in the [0.0, 1.0] range. Red/green/blue use 8 bit of precision each, with alpha using 1 bit of precision. Using ETC2 texture compression.

DataFormat DATA_FORMAT_ETC2_R8G8B8A8_UNORM_BLOCK = 150

VRAM-compressed unsigned red/green/blue/alpha channel data format with normalized value. Values are in the [0.0, 1.0] range. Red/green/blue use 8 bits of precision each, with alpha using 8 bits of precision. Using ETC2 texture compression.

DataFormat DATA_FORMAT_ETC2_R8G8B8A8_SRGB_BLOCK = 151

VRAM-compressed unsigned red/green/blue/alpha channel data format with normalized value and nonlinear sRGB encoding. Values are in the [0.0, 1.0] range. Red/green/blue use 8 bits of precision each, with alpha using 8 bits of precision. Using ETC2 texture compression.

DataFormat DATA_FORMAT_EAC_R11_UNORM_BLOCK = 152

11-bit VRAM-compressed unsigned red channel data format with normalized value. Values are in the [0.0, 1.0] range. Using ETC2 texture compression.

DataFormat DATA_FORMAT_EAC_R11_SNORM_BLOCK = 153

11-bit VRAM-compressed signed red channel data format with normalized value. Values are in the [-1.0, 1.0] range. Using ETC2 texture compression.

DataFormat DATA_FORMAT_EAC_R11G11_UNORM_BLOCK = 154

11-bit VRAM-compressed unsigned red/green channel data format with normalized value. Values are in the [0.0, 1.0] range. Using ETC2 texture compression.

DataFormat DATA_FORMAT_EAC_R11G11_SNORM_BLOCK = 155

11-bit VRAM-compressed signed red/green channel data format with normalized value. Values are in the [-1.0, 1.0] range. Using ETC2 texture compression.

DataFormat DATA_FORMAT_ASTC_4x4_UNORM_BLOCK = 156

VRAM-compressed unsigned floating-point data format with normalized value, packed in 4×4 blocks (highest quality). Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_4x4_SRGB_BLOCK = 157

VRAM-compressed unsigned floating-point data format with normalized value and nonlinear sRGB encoding, packed in 4×4 blocks (highest quality). Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_5x4_UNORM_BLOCK = 158

VRAM-compressed unsigned floating-point data format with normalized value, packed in 5×4 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_5x4_SRGB_BLOCK = 159

VRAM-compressed unsigned floating-point data format with normalized value and nonlinear sRGB encoding, packed in 5×4 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_5x5_UNORM_BLOCK = 160

VRAM-compressed unsigned floating-point data format with normalized value, packed in 5×5 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_5x5_SRGB_BLOCK = 161

VRAM-compressed unsigned floating-point data format with normalized value and nonlinear sRGB encoding, packed in 5×5 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_6x5_UNORM_BLOCK = 162

VRAM-compressed unsigned floating-point data format with normalized value, packed in 6×5 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_6x5_SRGB_BLOCK = 163

VRAM-compressed unsigned floating-point data format with normalized value and nonlinear sRGB encoding, packed in 6×5 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_6x6_UNORM_BLOCK = 164

VRAM-compressed unsigned floating-point data format with normalized value, packed in 6×6 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_6x6_SRGB_BLOCK = 165

VRAM-compressed unsigned floating-point data format with normalized value and nonlinear sRGB encoding, packed in 6×6 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_8x5_UNORM_BLOCK = 166

VRAM-compressed unsigned floating-point data format with normalized value, packed in 8×5 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_8x5_SRGB_BLOCK = 167

VRAM-compressed unsigned floating-point data format with normalized value and nonlinear sRGB encoding, packed in 8×5 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_8x6_UNORM_BLOCK = 168

VRAM-compressed unsigned floating-point data format with normalized value, packed in 8×6 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_8x6_SRGB_BLOCK = 169

VRAM-compressed unsigned floating-point data format with normalized value and nonlinear sRGB encoding, packed in 8×6 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_8x8_UNORM_BLOCK = 170

VRAM-compressed unsigned floating-point data format with normalized value, packed in 8×8 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_8x8_SRGB_BLOCK = 171

VRAM-compressed unsigned floating-point data format with normalized value and nonlinear sRGB encoding, packed in 8×8 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_10x5_UNORM_BLOCK = 172

VRAM-compressed unsigned floating-point data format with normalized value, packed in 10×5 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_10x5_SRGB_BLOCK = 173

VRAM-compressed unsigned floating-point data format with normalized value and nonlinear sRGB encoding, packed in 10×5 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_10x6_UNORM_BLOCK = 174

VRAM-compressed unsigned floating-point data format with normalized value, packed in 10×6 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_10x6_SRGB_BLOCK = 175

VRAM-compressed unsigned floating-point data format with normalized value and nonlinear sRGB encoding, packed in 10×6 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_10x8_UNORM_BLOCK = 176

VRAM-compressed unsigned floating-point data format with normalized value, packed in 10×8 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_10x8_SRGB_BLOCK = 177

VRAM-compressed unsigned floating-point data format with normalized value and nonlinear sRGB encoding, packed in 10×8 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_10x10_UNORM_BLOCK = 178

VRAM-compressed unsigned floating-point data format with normalized value, packed in 10×10 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_10x10_SRGB_BLOCK = 179

VRAM-compressed unsigned floating-point data format with normalized value and nonlinear sRGB encoding, packed in 10×10 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_12x10_UNORM_BLOCK = 180

VRAM-compressed unsigned floating-point data format with normalized value, packed in 12×10 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_12x10_SRGB_BLOCK = 181

VRAM-compressed unsigned floating-point data format with normalized value and nonlinear sRGB encoding, packed in 12×10 blocks. Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_12x12_UNORM_BLOCK = 182

VRAM-compressed unsigned floating-point data format with normalized value, packed in 12 blocks (lowest quality). Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_ASTC_12x12_SRGB_BLOCK = 183

VRAM-compressed unsigned floating-point data format with normalized value and nonlinear sRGB encoding, packed in 12 blocks (lowest quality). Values are in the [0.0, 1.0] range. Using ASTC compression.

DataFormat DATA_FORMAT_G8B8G8R8_422_UNORM = 184

8-bit-per-channel unsigned floating-point green/blue/red channel data format with normalized value. Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal resolution (i.e. 2 horizontally adjacent pixels will share the same value for the blue/red channel).

DataFormat DATA_FORMAT_B8G8R8G8_422_UNORM = 185

8-bit-per-channel unsigned floating-point blue/green/red channel data format with normalized value. Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal resolution (i.e. 2 horizontally adjacent pixels will share the same value for the blue/red channel).

DataFormat DATA_FORMAT_G8_B8_R8_3PLANE_420_UNORM = 186

8-bit-per-channel unsigned floating-point green/blue/red channel data with normalized value, stored across 3 separate planes (green + blue + red). Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal and vertical resolution (i.e. 2×2 adjacent pixels will share the same value for the blue/red channel).

DataFormat DATA_FORMAT_G8_B8R8_2PLANE_420_UNORM = 187

8-bit-per-channel unsigned floating-point green/blue/red channel data with normalized value, stored across 2 separate planes (green + blue/red). Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal and vertical resolution (i.e. 2×2 adjacent pixels will share the same value for the blue/red channel).

DataFormat DATA_FORMAT_G8_B8_R8_3PLANE_422_UNORM = 188

8-bit-per-channel unsigned floating-point green/blue/red channel data with normalized value, stored across 2 separate planes (green + blue + red). Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal resolution (i.e. 2 horizontally adjacent pixels will share the same value for the blue/red channel).

DataFormat DATA_FORMAT_G8_B8R8_2PLANE_422_UNORM = 189

8-bit-per-channel unsigned floating-point green/blue/red channel data with normalized value, stored across 2 separate planes (green + blue/red). Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal resolution (i.e. 2 horizontally adjacent pixels will share the same value for the blue/red channel).

DataFormat DATA_FORMAT_G8_B8_R8_3PLANE_444_UNORM = 190

8-bit-per-channel unsigned floating-point green/blue/red channel data with normalized value, stored across 3 separate planes. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_R10X6_UNORM_PACK16 = 191

10-bit-per-channel unsigned floating-point red channel data with normalized value, plus 6 unused bits, packed in 16 bits. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_R10X6G10X6_UNORM_2PACK16 = 192

10-bit-per-channel unsigned floating-point red/green channel data with normalized value, plus 6 unused bits after each channel, packed in 2×16 bits. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_R10X6G10X6B10X6A10X6_UNORM_4PACK16 = 193

10-bit-per-channel unsigned floating-point red/green/blue/alpha channel data with normalized value, plus 6 unused bits after each channel, packed in 4×16 bits. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_G10X6B10X6G10X6R10X6_422_UNORM_4PACK16 = 194

10-bit-per-channel unsigned floating-point green/blue/green/red channel data with normalized value, plus 6 unused bits after each channel, packed in 4×16 bits. Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal resolution (i.e. 2 horizontally adjacent pixels will share the same value for the blue/red channel). The green channel is listed twice, but contains different values to allow it to be represented at full resolution.

DataFormat DATA_FORMAT_B10X6G10X6R10X6G10X6_422_UNORM_4PACK16 = 195

10-bit-per-channel unsigned floating-point blue/green/red/green channel data with normalized value, plus 6 unused bits after each channel, packed in 4×16 bits. Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal resolution (i.e. 2 horizontally adjacent pixels will share the same value for the blue/red channel). The green channel is listed twice, but contains different values to allow it to be represented at full resolution.

DataFormat DATA_FORMAT_G10X6_B10X6_R10X6_3PLANE_420_UNORM_3PACK16 = 196

10-bit-per-channel unsigned floating-point green/blue/red channel data with normalized value, plus 6 unused bits after each channel. Packed in 3×16 bits and stored across 2 separate planes (green + blue + red). Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal and vertical resolution (i.e. 2×2 adjacent pixels will share the same value for the blue/red channel).

DataFormat DATA_FORMAT_G10X6_B10X6R10X6_2PLANE_420_UNORM_3PACK16 = 197

10-bit-per-channel unsigned floating-point green/blue/red channel data with normalized value, plus 6 unused bits after each channel. Packed in 3×16 bits and stored across 2 separate planes (green + blue/red). Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal and vertical resolution (i.e. 2×2 adjacent pixels will share the same value for the blue/red channel).

DataFormat DATA_FORMAT_G10X6_B10X6_R10X6_3PLANE_422_UNORM_3PACK16 = 198

10-bit-per-channel unsigned floating-point green/blue/red channel data with normalized value, plus 6 unused bits after each channel. Packed in 3×16 bits and stored across 3 separate planes (green + blue + red). Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal resolution (i.e. 2 horizontally adjacent pixels will share the same value for the blue/red channel).

DataFormat DATA_FORMAT_G10X6_B10X6R10X6_2PLANE_422_UNORM_3PACK16 = 199

10-bit-per-channel unsigned floating-point green/blue/red channel data with normalized value, plus 6 unused bits after each channel. Packed in 3×16 bits and stored across 3 separate planes (green + blue/red). Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal resolution (i.e. 2 horizontally adjacent pixels will share the same value for the blue/red channel).

DataFormat DATA_FORMAT_G10X6_B10X6_R10X6_3PLANE_444_UNORM_3PACK16 = 200

10-bit-per-channel unsigned floating-point green/blue/red channel data with normalized value, plus 6 unused bits after each channel. Packed in 3×16 bits and stored across 3 separate planes (green + blue + red). Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_R12X4_UNORM_PACK16 = 201

12-bit-per-channel unsigned floating-point red channel data with normalized value, plus 6 unused bits, packed in 16 bits. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_R12X4G12X4_UNORM_2PACK16 = 202

12-bit-per-channel unsigned floating-point red/green channel data with normalized value, plus 6 unused bits after each channel, packed in 2×16 bits. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_R12X4G12X4B12X4A12X4_UNORM_4PACK16 = 203

12-bit-per-channel unsigned floating-point red/green/blue/alpha channel data with normalized value, plus 6 unused bits after each channel, packed in 4×16 bits. Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_G12X4B12X4G12X4R12X4_422_UNORM_4PACK16 = 204

12-bit-per-channel unsigned floating-point green/blue/green/red channel data with normalized value, plus 6 unused bits after each channel, packed in 4×16 bits. Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal resolution (i.e. 2 horizontally adjacent pixels will share the same value for the blue/red channel). The green channel is listed twice, but contains different values to allow it to be represented at full resolution.

DataFormat DATA_FORMAT_B12X4G12X4R12X4G12X4_422_UNORM_4PACK16 = 205

12-bit-per-channel unsigned floating-point blue/green/red/green channel data with normalized value, plus 6 unused bits after each channel, packed in 4×16 bits. Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal resolution (i.e. 2 horizontally adjacent pixels will share the same value for the blue/red channel). The green channel is listed twice, but contains different values to allow it to be represented at full resolution.

DataFormat DATA_FORMAT_G12X4_B12X4_R12X4_3PLANE_420_UNORM_3PACK16 = 206

12-bit-per-channel unsigned floating-point green/blue/red channel data with normalized value, plus 6 unused bits after each channel. Packed in 3×16 bits and stored across 2 separate planes (green + blue + red). Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal and vertical resolution (i.e. 2×2 adjacent pixels will share the same value for the blue/red channel).

DataFormat DATA_FORMAT_G12X4_B12X4R12X4_2PLANE_420_UNORM_3PACK16 = 207

12-bit-per-channel unsigned floating-point green/blue/red channel data with normalized value, plus 6 unused bits after each channel. Packed in 3×16 bits and stored across 2 separate planes (green + blue/red). Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal and vertical resolution (i.e. 2×2 adjacent pixels will share the same value for the blue/red channel).

DataFormat DATA_FORMAT_G12X4_B12X4_R12X4_3PLANE_422_UNORM_3PACK16 = 208

12-bit-per-channel unsigned floating-point green/blue/red channel data with normalized value, plus 6 unused bits after each channel. Packed in 3×16 bits and stored across 3 separate planes (green + blue + red). Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal resolution (i.e. 2 horizontally adjacent pixels will share the same value for the blue/red channel).

DataFormat DATA_FORMAT_G12X4_B12X4R12X4_2PLANE_422_UNORM_3PACK16 = 209

12-bit-per-channel unsigned floating-point green/blue/red channel data with normalized value, plus 6 unused bits after each channel. Packed in 3×16 bits and stored across 3 separate planes (green + blue/red). Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal resolution (i.e. 2 horizontally adjacent pixels will share the same value for the blue/red channel).

DataFormat DATA_FORMAT_G12X4_B12X4_R12X4_3PLANE_444_UNORM_3PACK16 = 210

12-bit-per-channel unsigned floating-point green/blue/red channel data with normalized value, plus 6 unused bits after each channel. Packed in 3×16 bits and stored across 3 separate planes (green + blue + red). Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_G16B16G16R16_422_UNORM = 211

16-bit-per-channel unsigned floating-point green/blue/red channel data format with normalized value. Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal resolution (i.e. 2 horizontally adjacent pixels will share the same value for the blue/red channel).

DataFormat DATA_FORMAT_B16G16R16G16_422_UNORM = 212

16-bit-per-channel unsigned floating-point blue/green/red channel data format with normalized value. Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal resolution (i.e. 2 horizontally adjacent pixels will share the same value for the blue/red channel).

DataFormat DATA_FORMAT_G16_B16_R16_3PLANE_420_UNORM = 213

16-bit-per-channel unsigned floating-point green/blue/red channel data with normalized value, plus 6 unused bits after each channel. Stored across 2 separate planes (green + blue + red). Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal and vertical resolution (i.e. 2×2 adjacent pixels will share the same value for the blue/red channel).

DataFormat DATA_FORMAT_G16_B16R16_2PLANE_420_UNORM = 214

16-bit-per-channel unsigned floating-point green/blue/red channel data with normalized value, plus 6 unused bits after each channel. Stored across 2 separate planes (green + blue/red). Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal and vertical resolution (i.e. 2×2 adjacent pixels will share the same value for the blue/red channel).

DataFormat DATA_FORMAT_G16_B16_R16_3PLANE_422_UNORM = 215

16-bit-per-channel unsigned floating-point green/blue/red channel data with normalized value, plus 6 unused bits after each channel. Stored across 3 separate planes (green + blue + red). Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal resolution (i.e. 2 horizontally adjacent pixels will share the same value for the blue/red channel).

DataFormat DATA_FORMAT_G16_B16R16_2PLANE_422_UNORM = 216

16-bit-per-channel unsigned floating-point green/blue/red channel data with normalized value, plus 6 unused bits after each channel. Stored across 3 separate planes (green + blue/red). Values are in the [0.0, 1.0] range. Blue and red channel data is stored at halved horizontal resolution (i.e. 2 horizontally adjacent pixels will share the same value for the blue/red channel).

DataFormat DATA_FORMAT_G16_B16_R16_3PLANE_444_UNORM = 217

16-bit-per-channel unsigned floating-point green/blue/red channel data with normalized value, plus 6 unused bits after each channel. Stored across 3 separate planes (green + blue + red). Values are in the [0.0, 1.0] range.

DataFormat DATA_FORMAT_ASTC_4x4_SFLOAT_BLOCK = 218

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

DataFormat DATA_FORMAT_ASTC_5x4_SFLOAT_BLOCK = 219

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

DataFormat DATA_FORMAT_ASTC_5x5_SFLOAT_BLOCK = 220

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

DataFormat DATA_FORMAT_ASTC_6x5_SFLOAT_BLOCK = 221

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

DataFormat DATA_FORMAT_ASTC_6x6_SFLOAT_BLOCK = 222

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

DataFormat DATA_FORMAT_ASTC_8x5_SFLOAT_BLOCK = 223

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

DataFormat DATA_FORMAT_ASTC_8x6_SFLOAT_BLOCK = 224

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

DataFormat DATA_FORMAT_ASTC_8x8_SFLOAT_BLOCK = 225

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

DataFormat DATA_FORMAT_ASTC_10x5_SFLOAT_BLOCK = 226

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

DataFormat DATA_FORMAT_ASTC_10x6_SFLOAT_BLOCK = 227

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

DataFormat DATA_FORMAT_ASTC_10x8_SFLOAT_BLOCK = 228

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

DataFormat DATA_FORMAT_ASTC_10x10_SFLOAT_BLOCK = 229

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

DataFormat DATA_FORMAT_ASTC_12x10_SFLOAT_BLOCK = 230

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

DataFormat DATA_FORMAT_ASTC_12x12_SFLOAT_BLOCK = 231

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

DataFormat DATA_FORMAT_MAX = 232

Represents the size of the DataFormat enum.

---

flags BarrierMask: 

BarrierMask BARRIER_MASK_VERTEX = 1

Vertex shader barrier mask.

BarrierMask BARRIER_MASK_FRAGMENT = 8

Fragment shader barrier mask.

BarrierMask BARRIER_MASK_COMPUTE = 2

Compute barrier mask.

BarrierMask BARRIER_MASK_TRANSFER = 4

Transfer barrier mask.

BarrierMask BARRIER_MASK_RASTER = 9

Raster barrier mask (vertex and fragment). Equivalent to BARRIER_MASK_VERTEX | BARRIER_MASK_FRAGMENT.

BarrierMask BARRIER_MASK_ALL_BARRIERS = 32767

Barrier mask for all types (vertex, fragment, compute, transfer).

BarrierMask BARRIER_MASK_NO_BARRIER = 32768

No barrier for any type.

---

enum TextureType
TextureType TEXTURE_TYPE_1D = 0

1-dimensional texture.

TextureType TEXTURE_TYPE_2D = 1

2-dimensional texture.

TextureType TEXTURE_TYPE_3D = 2

3-dimensional texture.

TextureType TEXTURE_TYPE_CUBE = 3

Cubemap texture.

TextureType TEXTURE_TYPE_1D_ARRAY = 4

Array of 1-dimensional textures.

TextureType TEXTURE_TYPE_2D_ARRAY = 5

Array of 2-dimensional textures.

TextureType TEXTURE_TYPE_CUBE_ARRAY = 6

Array of Cubemap textures.

TextureType TEXTURE_TYPE_MAX = 7

Represents the size of the TextureType enum.

---

enum TextureSamples
TextureSamples TEXTURE_SAMPLES_1 = 0

Perform 1 texture sample (this is the fastest but lowest-quality for antialiasing).

TextureSamples TEXTURE_SAMPLES_2 = 1

Perform 2 texture samples.

TextureSamples TEXTURE_SAMPLES_4 = 2

Perform 4 texture samples.

TextureSamples TEXTURE_SAMPLES_8 = 3

Perform 8 texture samples. Not supported on mobile GPUs (including Apple Silicon).

TextureSamples TEXTURE_SAMPLES_16 = 4

Perform 16 texture samples. Not supported on mobile GPUs and many desktop GPUs.

TextureSamples TEXTURE_SAMPLES_32 = 5

Perform 32 texture samples. Not supported on most GPUs.

TextureSamples TEXTURE_SAMPLES_64 = 6

Perform 64 texture samples (this is the slowest but highest-quality for antialiasing). Not supported on most GPUs.

TextureSamples TEXTURE_SAMPLES_MAX = 7

Represents the size of the TextureSamples enum.

---

flags TextureUsageBits: 

TextureUsageBits TEXTURE_USAGE_SAMPLING_BIT = 1

Texture can be sampled.

TextureUsageBits TEXTURE_USAGE_COLOR_ATTACHMENT_BIT = 2

Texture can be used as a color attachment in a framebuffer.

TextureUsageBits TEXTURE_USAGE_DEPTH_STENCIL_ATTACHMENT_BIT = 4

Texture can be used as a depth/stencil attachment in a framebuffer.

TextureUsageBits TEXTURE_USAGE_DEPTH_RESOLVE_ATTACHMENT_BIT = 4096

Texture can be used as a depth/stencil resolve attachment in a framebuffer.

TextureUsageBits TEXTURE_USAGE_STORAGE_BIT = 8

Texture can be used as a storage image [https://registry.khronos.org/vulkan/specs/1.3-extensions/html/vkspec.html#descriptorsets-storageimage].

TextureUsageBits TEXTURE_USAGE_STORAGE_ATOMIC_BIT = 16

Texture can be used as a storage image [https://registry.khronos.org/vulkan/specs/1.3-extensions/html/vkspec.html#descriptorsets-storageimage] with support for atomic operations.

TextureUsageBits TEXTURE_USAGE_CPU_READ_BIT = 32

Texture can be read back on the CPU using texture_get_data() faster than without this bit, since it is always kept in the system memory.

TextureUsageBits TEXTURE_USAGE_CAN_UPDATE_BIT = 64

Texture can be updated using texture_update().

TextureUsageBits TEXTURE_USAGE_CAN_COPY_FROM_BIT = 128

Texture can be a source for texture_copy().

TextureUsageBits TEXTURE_USAGE_CAN_COPY_TO_BIT = 256

Texture can be a destination for texture_copy().

TextureUsageBits TEXTURE_USAGE_INPUT_ATTACHMENT_BIT = 512

Texture can be used as a input attachment [https://registry.khronos.org/vulkan/specs/1.3-extensions/html/vkspec.html#descriptorsets-inputattachment] in a framebuffer.

---

enum TextureSwizzle
TextureSwizzle TEXTURE_SWIZZLE_IDENTITY = 0

Return the sampled value as-is.

TextureSwizzle TEXTURE_SWIZZLE_ZERO = 1

Always return 0.0 when sampling.

TextureSwizzle TEXTURE_SWIZZLE_ONE = 2

Always return 1.0 when sampling.

TextureSwizzle TEXTURE_SWIZZLE_R = 3

Sample the red color channel.

TextureSwizzle TEXTURE_SWIZZLE_G = 4

Sample the green color channel.

TextureSwizzle TEXTURE_SWIZZLE_B = 5

Sample the blue color channel.

TextureSwizzle TEXTURE_SWIZZLE_A = 6

Sample the alpha channel.

TextureSwizzle TEXTURE_SWIZZLE_MAX = 7

Represents the size of the TextureSwizzle enum.

---

enum TextureSliceType
TextureSliceType TEXTURE_SLICE_2D = 0

2-dimensional texture slice.

TextureSliceType TEXTURE_SLICE_CUBEMAP = 1

Cubemap texture slice.

TextureSliceType TEXTURE_SLICE_3D = 2

3-dimensional texture slice.

---

enum SamplerFilter
SamplerFilter SAMPLER_FILTER_NEAREST = 0

Nearest-neighbor sampler filtering. Sampling at higher resolutions than the source will result in a pixelated look.

SamplerFilter SAMPLER_FILTER_LINEAR = 1

Bilinear sampler filtering. Sampling at higher resolutions than the source will result in a blurry look.

---

enum SamplerRepeatMode
SamplerRepeatMode SAMPLER_REPEAT_MODE_REPEAT = 0

Sample with repeating enabled.

SamplerRepeatMode SAMPLER_REPEAT_MODE_MIRRORED_REPEAT = 1

Sample with mirrored repeating enabled. When sampling outside the [0.0, 1.0] range, return a mirrored version of the sampler. This mirrored version is mirrored again if sampling further away, with the pattern repeating indefinitely.

SamplerRepeatMode SAMPLER_REPEAT_MODE_CLAMP_TO_EDGE = 2

Sample with repeating disabled. When sampling outside the [0.0, 1.0] range, return the color of the last pixel on the edge.

SamplerRepeatMode SAMPLER_REPEAT_MODE_CLAMP_TO_BORDER = 3

Sample with repeating disabled. When sampling outside the [0.0, 1.0] range, return the specified RDSamplerState.border_color.

SamplerRepeatMode SAMPLER_REPEAT_MODE_MIRROR_CLAMP_TO_EDGE = 4

Sample with mirrored repeating enabled, but only once. When sampling in the [-1.0, 0.0] range, return a mirrored version of the sampler. When sampling outside the [-1.0, 1.0] range, return the color of the last pixel on the edge.

SamplerRepeatMode SAMPLER_REPEAT_MODE_MAX = 5

Represents the size of the SamplerRepeatMode enum.

---

enum SamplerBorderColor
SamplerBorderColor SAMPLER_BORDER_COLOR_FLOAT_TRANSPARENT_BLACK = 0

Return a floating-point transparent black color when sampling outside the [0.0, 1.0] range. Only effective if the sampler repeat mode is SAMPLER_REPEAT_MODE_CLAMP_TO_BORDER.

SamplerBorderColor SAMPLER_BORDER_COLOR_INT_TRANSPARENT_BLACK = 1

Return an integer transparent black color when sampling outside the [0.0, 1.0] range. Only effective if the sampler repeat mode is SAMPLER_REPEAT_MODE_CLAMP_TO_BORDER.

SamplerBorderColor SAMPLER_BORDER_COLOR_FLOAT_OPAQUE_BLACK = 2

Return a floating-point opaque black color when sampling outside the [0.0, 1.0] range. Only effective if the sampler repeat mode is SAMPLER_REPEAT_MODE_CLAMP_TO_BORDER.

SamplerBorderColor SAMPLER_BORDER_COLOR_INT_OPAQUE_BLACK = 3

Return an integer opaque black color when sampling outside the [0.0, 1.0] range. Only effective if the sampler repeat mode is SAMPLER_REPEAT_MODE_CLAMP_TO_BORDER.

SamplerBorderColor SAMPLER_BORDER_COLOR_FLOAT_OPAQUE_WHITE = 4

Return a floating-point opaque white color when sampling outside the [0.0, 1.0] range. Only effective if the sampler repeat mode is SAMPLER_REPEAT_MODE_CLAMP_TO_BORDER.

SamplerBorderColor SAMPLER_BORDER_COLOR_INT_OPAQUE_WHITE = 5

Return an integer opaque white color when sampling outside the [0.0, 1.0] range. Only effective if the sampler repeat mode is SAMPLER_REPEAT_MODE_CLAMP_TO_BORDER.

SamplerBorderColor SAMPLER_BORDER_COLOR_MAX = 6

Represents the size of the SamplerBorderColor enum.

---

enum VertexFrequency
VertexFrequency VERTEX_FREQUENCY_VERTEX = 0

Vertex attribute addressing is a function of the vertex. This is used to specify the rate at which vertex attributes are pulled from buffers.

VertexFrequency VERTEX_FREQUENCY_INSTANCE = 1

Vertex attribute addressing is a function of the instance index. This is used to specify the rate at which vertex attributes are pulled from buffers.

---

enum IndexBufferFormat
IndexBufferFormat INDEX_BUFFER_FORMAT_UINT16 = 0

Index buffer in 16-bit unsigned integer format. This limits the maximum index that can be specified to 65535.

IndexBufferFormat INDEX_BUFFER_FORMAT_UINT32 = 1

Index buffer in 32-bit unsigned integer format. This limits the maximum index that can be specified to 4294967295.

---

flags StorageBufferUsage: 

StorageBufferUsage STORAGE_BUFFER_USAGE_DISPATCH_INDIRECT = 1

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

flags BufferCreationBits: 

BufferCreationBits BUFFER_CREATION_DEVICE_ADDRESS_BIT = 1

Optionally, set this flag if you wish to use buffer_get_device_address() functionality. You must first check the GPU supports it:

```
rd = RenderingServer.get_rendering_device()
if rd.has_feature(RenderingDevice.SUPPORTS_BUFFER_DEVICE_ADDRESS):
    storage_buffer = rd.storage_buffer_create(bytes.size(), bytes, RenderingDevice.STORAGE_BUFFER_USAGE_SHADER_DEVICE_ADDRESS)
    storage_buffer_address = rd.buffer_get_device_address(storage_buffer)
```

BufferCreationBits BUFFER_CREATION_AS_STORAGE_BIT = 2

Set this flag so that it is created as storage. This is useful if Compute Shaders need access (for reading or writing) to the buffer, e.g. skeletal animations are processed in Compute Shaders which need access to vertex buffers, to be later consumed by vertex shaders as part of the regular rasterization pipeline.

BufferCreationBits BUFFER_CREATION_ACCELERATION_STRUCTURE_BUILD_INPUT_READ_ONLY_BIT = 8

Experimental: This constant may be changed or removed in future versions.

Allows usage of this buffer as input data for an acceleration structure build operation. You must first check that the GPU supports it:

```
rd = RenderingServer.get_rendering_device()
if rd.has_feature(RenderingDevice.SUPPORTS_RAYTRACING_PIPELINE):
    storage_buffer = rd.storage_buffer_create(bytes.size(), bytes, RenderingDevice.BUFFER_CREATION_ACCELERATION_STRUCTURE_BUILD_INPUT_READ_ONLY_BIT)
```

---

flags AccelerationStructureFlagBits: 

AccelerationStructureFlagBits ACCELERATION_STRUCTURE_ALLOW_UPDATE_BIT = 1

Experimental: This constant may be changed or removed in future versions.

Allows the acceleration structure to be updated after it has been built.

AccelerationStructureFlagBits ACCELERATION_STRUCTURE_ALLOW_COMPACTION_BIT = 2

Experimental: This constant may be changed or removed in future versions.

Allows the acceleration structure to be compacted to reduce memory usage after it has been built.

AccelerationStructureFlagBits ACCELERATION_STRUCTURE_PREFER_FAST_TRACE_BIT = 4

Experimental: This constant may be changed or removed in future versions.

Prioritizes ray traversal performance over build performance when building the acceleration structure.

AccelerationStructureFlagBits ACCELERATION_STRUCTURE_PREFER_FAST_BUILD_BIT = 8

Experimental: This constant may be changed or removed in future versions.

Prioritizes build performance over ray traversal performance when building the acceleration structure.

AccelerationStructureFlagBits ACCELERATION_STRUCTURE_LOW_MEMORY_BIT = 16

Experimental: This constant may be changed or removed in future versions.

Reduces the memory usage of the acceleration structure, potentially at the cost of reduced ray traversal performance.

---

flags AccelerationStructureGeometryFlagBits: 

AccelerationStructureGeometryFlagBits ACCELERATION_STRUCTURE_GEOMETRY_OPAQUE_BIT = 1

Experimental: This constant may be changed or removed in future versions.

An opaque geometry does not invoke the any hit shaders.

AccelerationStructureGeometryFlagBits ACCELERATION_STRUCTURE_GEOMETRY_NO_DUPLICATE_ANY_HIT_INVOCATION_BIT = 2

Experimental: This constant may be changed or removed in future versions.

This geometry only calls the any hit shader a single time for each primitive.

---

flags AccelerationStructureInstanceFlagBits: 

AccelerationStructureInstanceFlagBits ACCELERATION_STRUCTURE_INSTANCE_TRIANGLE_FACING_CULL_DISABLE_BIT = 1

Experimental: This constant may be changed or removed in future versions.

Disables triangle face culling for this instance during ray traversal.

AccelerationStructureInstanceFlagBits ACCELERATION_STRUCTURE_INSTANCE_TRIANGLE_FLIP_FACING_BIT = 2

Experimental: This constant may be changed or removed in future versions.

Flips the triangle facing direction for this instance during ray traversal.

AccelerationStructureInstanceFlagBits ACCELERATION_STRUCTURE_INSTANCE_FORCE_OPAQUE_BIT = 4

Experimental: This constant may be changed or removed in future versions.

Forces all geometries in this instance to be treated as opaque, preventing any hit shaders from being invoked.

AccelerationStructureInstanceFlagBits ACCELERATION_STRUCTURE_INSTANCE_FORCE_NO_OPAQUE_BIT = 8

Experimental: This constant may be changed or removed in future versions.

Forces all geometries in this instance to be treated as non-opaque, allowing any hit shaders to be invoked.

---

enum UniformType
UniformType UNIFORM_TYPE_SAMPLER = 0

Sampler uniform.

UniformType UNIFORM_TYPE_SAMPLER_WITH_TEXTURE = 1

Sampler uniform with a texture.

UniformType UNIFORM_TYPE_TEXTURE = 2

Texture uniform.

UniformType UNIFORM_TYPE_IMAGE = 3

Image uniform.

UniformType UNIFORM_TYPE_TEXTURE_BUFFER = 4

Texture buffer uniform.

UniformType UNIFORM_TYPE_SAMPLER_WITH_TEXTURE_BUFFER = 5

Sampler uniform with a texture buffer.

UniformType UNIFORM_TYPE_IMAGE_BUFFER = 6

Image buffer uniform.

UniformType UNIFORM_TYPE_UNIFORM_BUFFER = 7

Uniform buffer uniform.

UniformType UNIFORM_TYPE_STORAGE_BUFFER = 8

Storage buffer [https://vkguide.dev/docs/chapter-4/storage_buffers/] uniform.

UniformType UNIFORM_TYPE_INPUT_ATTACHMENT = 9

Input attachment uniform.

UniformType UNIFORM_TYPE_UNIFORM_BUFFER_DYNAMIC = 10

Same as UNIFORM_TYPE_UNIFORM_BUFFER but for buffers created with BUFFER_CREATION_DYNAMIC_PERSISTENT_BIT.

Note: This flag is not available to GD users due to being too dangerous (i.e. wrong usage can result in visual glitches).

It's exposed in case GD users receive a buffer created with such flag from Godot.

UniformType UNIFORM_TYPE_STORAGE_BUFFER_DYNAMIC = 11

Same as UNIFORM_TYPE_STORAGE_BUFFER but for buffers created with BUFFER_CREATION_DYNAMIC_PERSISTENT_BIT.

Note: This flag is not available to GD users due to being too dangerous (i.e. wrong usage can result in visual glitches).

It's exposed in case GD users receive a buffer created with such flag from Godot.

UniformType UNIFORM_TYPE_ACCELERATION_STRUCTURE = 12

Acceleration structure uniform.

UniformType UNIFORM_TYPE_MAX = 13

Represents the size of the UniformType enum.

---

enum RenderPrimitive
RenderPrimitive RENDER_PRIMITIVE_POINTS = 0

Point rendering primitive (with constant size, regardless of distance from camera).

RenderPrimitive RENDER_PRIMITIVE_LINES = 1

Line list rendering primitive. Lines are drawn separated from each other.

RenderPrimitive RENDER_PRIMITIVE_LINES_WITH_ADJACENCY = 2

Line list rendering primitive with adjacency. [https://registry.khronos.org/vulkan/specs/1.3-extensions/html/vkspec.html#drawing-line-lists-with-adjacency]

Note: Adjacency is only useful with geometry shaders, which Godot does not expose.

RenderPrimitive RENDER_PRIMITIVE_LINESTRIPS = 3

Line strip rendering primitive. Lines drawn are connected to the previous vertex.

RenderPrimitive RENDER_PRIMITIVE_LINESTRIPS_WITH_ADJACENCY = 4

Line strip rendering primitive with adjacency. [https://registry.khronos.org/vulkan/specs/1.3-extensions/html/vkspec.html#drawing-line-strips-with-adjacency]

Note: Adjacency is only useful with geometry shaders, which Godot does not expose.

RenderPrimitive RENDER_PRIMITIVE_TRIANGLES = 5

Triangle list rendering primitive. Triangles are drawn separated from each other.

RenderPrimitive RENDER_PRIMITIVE_TRIANGLES_WITH_ADJACENCY = 6

Triangle list rendering primitive with adjacency. [https://registry.khronos.org/vulkan/specs/1.3-extensions/html/vkspec.html#drawing-triangle-lists-with-adjacency]

Note: Adjacency is only useful with geometry shaders, which Godot does not expose.

RenderPrimitive RENDER_PRIMITIVE_TRIANGLE_STRIPS = 7

Triangle strip rendering primitive. Triangles drawn are connected to the previous triangle.

RenderPrimitive RENDER_PRIMITIVE_TRIANGLE_STRIPS_WITH_AJACENCY = 8

Triangle strip rendering primitive with adjacency. [https://registry.khronos.org/vulkan/specs/1.3-extensions/html/vkspec.html#drawing-triangle-strips-with-adjacency]

Note: Adjacency is only useful with geometry shaders, which Godot does not expose.

RenderPrimitive RENDER_PRIMITIVE_TRIANGLE_STRIPS_WITH_RESTART_INDEX = 9

Triangle strip rendering primitive with primitive restart enabled. Triangles drawn are connected to the previous triangle, but a primitive restart index can be specified before drawing to create a second triangle strip after the specified index.

Note: Only compatible with indexed draws.

RenderPrimitive RENDER_PRIMITIVE_TESSELATION_PATCH = 10

Tessellation patch rendering primitive. Only useful with tessellation shaders, which can be used to deform these patches.

RenderPrimitive RENDER_PRIMITIVE_MAX = 11

Represents the size of the RenderPrimitive enum.

---

enum PolygonCullMode
PolygonCullMode POLYGON_CULL_DISABLED = 0

Do not use polygon front face or backface culling.

PolygonCullMode POLYGON_CULL_FRONT = 1

Use polygon frontface culling (faces pointing towards the camera are hidden).

PolygonCullMode POLYGON_CULL_BACK = 2

Use polygon backface culling (faces pointing away from the camera are hidden).

---

enum PolygonFrontFace
PolygonFrontFace POLYGON_FRONT_FACE_CLOCKWISE = 0

Clockwise winding order to determine which face of a polygon is its front face.

PolygonFrontFace POLYGON_FRONT_FACE_COUNTER_CLOCKWISE = 1

Counter-clockwise winding order to determine which face of a polygon is its front face.

---

enum StencilOperation
StencilOperation STENCIL_OP_KEEP = 0

Keep the current stencil value.

StencilOperation STENCIL_OP_ZERO = 1

Set the stencil value to 0.

StencilOperation STENCIL_OP_REPLACE = 2

Replace the existing stencil value with the new one.

StencilOperation STENCIL_OP_INCREMENT_AND_CLAMP = 3

Increment the existing stencil value and clamp to the maximum representable unsigned value if reached. Stencil bits are considered as an unsigned integer.

StencilOperation STENCIL_OP_DECREMENT_AND_CLAMP = 4

Decrement the existing stencil value and clamp to the minimum value if reached. Stencil bits are considered as an unsigned integer.

StencilOperation STENCIL_OP_INVERT = 5

Bitwise-invert the existing stencil value.

StencilOperation STENCIL_OP_INCREMENT_AND_WRAP = 6

Increment the stencil value and wrap around to 0 if reaching the maximum representable unsigned. Stencil bits are considered as an unsigned integer.

StencilOperation STENCIL_OP_DECREMENT_AND_WRAP = 7

Decrement the stencil value and wrap around to the maximum representable unsigned if reaching the minimum. Stencil bits are considered as an unsigned integer.

StencilOperation STENCIL_OP_MAX = 8

Represents the size of the StencilOperation enum.

---

enum CompareOperator
CompareOperator COMPARE_OP_NEVER = 0

"Never" comparison (opposite of COMPARE_OP_ALWAYS).

CompareOperator COMPARE_OP_LESS = 1

"Less than" comparison.

CompareOperator COMPARE_OP_EQUAL = 2

"Equal" comparison.

CompareOperator COMPARE_OP_LESS_OR_EQUAL = 3

"Less than or equal" comparison.

CompareOperator COMPARE_OP_GREATER = 4

"Greater than" comparison.

CompareOperator COMPARE_OP_NOT_EQUAL = 5

"Not equal" comparison.

CompareOperator COMPARE_OP_GREATER_OR_EQUAL = 6

"Greater than or equal" comparison.

CompareOperator COMPARE_OP_ALWAYS = 7

"Always" comparison (opposite of COMPARE_OP_NEVER).

CompareOperator COMPARE_OP_MAX = 8

Represents the size of the CompareOperator enum.

---

enum LogicOperation
LogicOperation LOGIC_OP_CLEAR = 0

Clear logic operation (result is always 0). See also LOGIC_OP_SET.

LogicOperation LOGIC_OP_AND = 1

AND logic operation.

LogicOperation LOGIC_OP_AND_REVERSE = 2

AND logic operation with the destination operand being inverted. See also LOGIC_OP_AND_INVERTED.

LogicOperation LOGIC_OP_COPY = 3

Copy logic operation (keeps the source value as-is). See also LOGIC_OP_COPY_INVERTED and LOGIC_OP_NO_OP.

LogicOperation LOGIC_OP_AND_INVERTED = 4

AND logic operation with the source operand being inverted. See also LOGIC_OP_AND_REVERSE.

LogicOperation LOGIC_OP_NO_OP = 5

No-op logic operation (keeps the destination value as-is). See also LOGIC_OP_COPY.

LogicOperation LOGIC_OP_XOR = 6

Exclusive or (XOR) logic operation.

LogicOperation LOGIC_OP_OR = 7

OR logic operation.

LogicOperation LOGIC_OP_NOR = 8

Not-OR (NOR) logic operation.

LogicOperation LOGIC_OP_EQUIVALENT = 9

Not-XOR (XNOR) logic operation.

LogicOperation LOGIC_OP_INVERT = 10

Invert logic operation.

LogicOperation LOGIC_OP_OR_REVERSE = 11

OR logic operation with the destination operand being inverted. See also LOGIC_OP_OR_REVERSE.

LogicOperation LOGIC_OP_COPY_INVERTED = 12

NOT logic operation (inverts the value). See also LOGIC_OP_COPY.

LogicOperation LOGIC_OP_OR_INVERTED = 13

OR logic operation with the source operand being inverted. See also LOGIC_OP_OR_REVERSE.

LogicOperation LOGIC_OP_NAND = 14

Not-AND (NAND) logic operation.

LogicOperation LOGIC_OP_SET = 15

SET logic operation (result is always 1). See also LOGIC_OP_CLEAR.

LogicOperation LOGIC_OP_MAX = 16

Represents the size of the LogicOperation enum.

---

enum BlendFactor
BlendFactor BLEND_FACTOR_ZERO = 0

Constant 0.0 blend factor.

BlendFactor BLEND_FACTOR_ONE = 1

Constant 1.0 blend factor.

BlendFactor BLEND_FACTOR_SRC_COLOR = 2

Color blend factor is source color. Alpha blend factor is source alpha.

BlendFactor BLEND_FACTOR_ONE_MINUS_SRC_COLOR = 3

Color blend factor is 1.0 - source color. Alpha blend factor is 1.0 - source alpha.

BlendFactor BLEND_FACTOR_DST_COLOR = 4

Color blend factor is destination color. Alpha blend factor is destination alpha.

BlendFactor BLEND_FACTOR_ONE_MINUS_DST_COLOR = 5

Color blend factor is 1.0 - destination color. Alpha blend factor is 1.0 - destination alpha.

BlendFactor BLEND_FACTOR_SRC_ALPHA = 6

Color and alpha blend factor is source alpha.

BlendFactor BLEND_FACTOR_ONE_MINUS_SRC_ALPHA = 7

Color and alpha blend factor is 1.0 - source alpha.

BlendFactor BLEND_FACTOR_DST_ALPHA = 8

Color and alpha blend factor is destination alpha.

BlendFactor BLEND_FACTOR_ONE_MINUS_DST_ALPHA = 9

Color and alpha blend factor is 1.0 - destination alpha.

BlendFactor BLEND_FACTOR_CONSTANT_COLOR = 10

Color blend factor is blend constant color. Alpha blend factor is blend constant alpha (see draw_list_set_blend_constants()).

BlendFactor BLEND_FACTOR_ONE_MINUS_CONSTANT_COLOR = 11

Color blend factor is 1.0 - blend constant color. Alpha blend factor is 1.0 - blend constant alpha (see draw_list_set_blend_constants()).

BlendFactor BLEND_FACTOR_CONSTANT_ALPHA = 12

Color and alpha blend factor is blend constant alpha (see draw_list_set_blend_constants()).

BlendFactor BLEND_FACTOR_ONE_MINUS_CONSTANT_ALPHA = 13

Color and alpha blend factor is 1.0 - blend constant alpha (see draw_list_set_blend_constants()).

BlendFactor BLEND_FACTOR_SRC_ALPHA_SATURATE = 14

Color blend factor is min(source alpha, 1.0 - destination alpha). Alpha blend factor is 1.0.

BlendFactor BLEND_FACTOR_SRC1_COLOR = 15

Color blend factor is second source color. Alpha blend factor is second source alpha. Only relevant for dual-source blending.

BlendFactor BLEND_FACTOR_ONE_MINUS_SRC1_COLOR = 16

Color blend factor is 1.0 - second source color. Alpha blend factor is 1.0 - second source alpha. Only relevant for dual-source blending.

BlendFactor BLEND_FACTOR_SRC1_ALPHA = 17

Color and alpha blend factor is second source alpha. Only relevant for dual-source blending.

BlendFactor BLEND_FACTOR_ONE_MINUS_SRC1_ALPHA = 18

Color and alpha blend factor is 1.0 - second source alpha. Only relevant for dual-source blending.

BlendFactor BLEND_FACTOR_MAX = 19

Represents the size of the BlendFactor enum.

---

enum BlendOperation
BlendOperation BLEND_OP_ADD = 0

Additive blending operation (source + destination).

BlendOperation BLEND_OP_SUBTRACT = 1

Subtractive blending operation (source - destination).

BlendOperation BLEND_OP_REVERSE_SUBTRACT = 2

Reverse subtractive blending operation (destination - source).

BlendOperation BLEND_OP_MINIMUM = 3

Minimum blending operation (keep the lowest value of the two).

BlendOperation BLEND_OP_MAXIMUM = 4

Maximum blending operation (keep the highest value of the two).

BlendOperation BLEND_OP_MAX = 5

Represents the size of the BlendOperation enum.

---

flags PipelineDynamicStateFlags: 

PipelineDynamicStateFlags DYNAMIC_STATE_LINE_WIDTH = 1

Allows dynamically changing the width of rendering lines.

PipelineDynamicStateFlags DYNAMIC_STATE_DEPTH_BIAS = 2

Allows dynamically changing the depth bias.

PipelineDynamicStateFlags DYNAMIC_STATE_BLEND_CONSTANTS = 4

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

PipelineDynamicStateFlags DYNAMIC_STATE_DEPTH_BOUNDS = 8

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

PipelineDynamicStateFlags DYNAMIC_STATE_STENCIL_COMPARE_MASK = 16

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

PipelineDynamicStateFlags DYNAMIC_STATE_STENCIL_WRITE_MASK = 32

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

PipelineDynamicStateFlags DYNAMIC_STATE_STENCIL_REFERENCE = 64

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

enum InitialAction
InitialAction INITIAL_ACTION_LOAD = 0

Deprecated: Initial actions are solved automatically by RenderingDevice.

Load the previous contents of the framebuffer.

InitialAction INITIAL_ACTION_CLEAR = 1

Deprecated: Initial actions are solved automatically by RenderingDevice.

Clear the whole framebuffer or its specified region.

InitialAction INITIAL_ACTION_DISCARD = 2

Deprecated: Initial actions are solved automatically by RenderingDevice.

Ignore the previous contents of the framebuffer. This is the fastest option if you'll overwrite all of the pixels and don't need to read any of them.

InitialAction INITIAL_ACTION_MAX = 3

Deprecated: Initial actions are solved automatically by RenderingDevice.

Represents the size of the InitialAction enum.

InitialAction INITIAL_ACTION_CLEAR_REGION = 1

Deprecated: Initial actions are solved automatically by RenderingDevice.

InitialAction INITIAL_ACTION_CLEAR_REGION_CONTINUE = 1

Deprecated: Initial actions are solved automatically by RenderingDevice.

InitialAction INITIAL_ACTION_KEEP = 0

Deprecated: Initial actions are solved automatically by RenderingDevice.

InitialAction INITIAL_ACTION_DROP = 2

Deprecated: Initial actions are solved automatically by RenderingDevice.

InitialAction INITIAL_ACTION_CONTINUE = 0

Deprecated: Initial actions are solved automatically by RenderingDevice.

---

enum FinalAction
FinalAction FINAL_ACTION_STORE = 0

Deprecated: Final actions are solved automatically by RenderingDevice.

Store the result of the draw list in the framebuffer. This is generally what you want to do.

FinalAction FINAL_ACTION_DISCARD = 1

Deprecated: Final actions are solved automatically by RenderingDevice.

Discard the contents of the framebuffer. This is the fastest option if you don't need to use the results of the draw list.

FinalAction FINAL_ACTION_MAX = 2

Deprecated: Final actions are solved automatically by RenderingDevice.

Represents the size of the FinalAction enum.

FinalAction FINAL_ACTION_READ = 0

Deprecated: Final actions are solved automatically by RenderingDevice.

FinalAction FINAL_ACTION_CONTINUE = 0

Deprecated: Final actions are solved automatically by RenderingDevice.

---

enum ShaderStage
ShaderStage SHADER_STAGE_VERTEX = 0

Vertex shader stage. This can be used to manipulate vertices from a shader (but not create new vertices).

ShaderStage SHADER_STAGE_FRAGMENT = 1

Fragment shader stage (called "pixel shader" in Direct3D). This can be used to manipulate pixels from a shader.

ShaderStage SHADER_STAGE_TESSELATION_CONTROL = 2

Tessellation control shader stage. This can be used to create additional geometry from a shader.

ShaderStage SHADER_STAGE_TESSELATION_EVALUATION = 3

Tessellation evaluation shader stage. This can be used to create additional geometry from a shader.

ShaderStage SHADER_STAGE_COMPUTE = 4

Compute shader stage. This can be used to run arbitrary computing tasks in a shader, performing them on the GPU instead of the CPU.

ShaderStage SHADER_STAGE_RAYGEN = 5

Ray generation shader stage. This can be used to generate primary rays.

ShaderStage SHADER_STAGE_ANY_HIT = 6

Any hit shader stage. Invoked when ray intersections are not opaque. This can be used to specify what happens when a ray hits any of the geometry in the scene.

ShaderStage SHADER_STAGE_CLOSEST_HIT = 7

Closest hit shader stage. This can be used to specify what happens when a ray hits the closest geometry in the scene.

ShaderStage SHADER_STAGE_MISS = 8

Miss shader stage. This can be used to specify what happens if a ray does not hit anything in the scene.

ShaderStage SHADER_STAGE_INTERSECTION = 9

Intersection shader stage. The intersection shader for triangles is built-in. This can be used to compute ray intersections with primitives that are not triangles.

ShaderStage SHADER_STAGE_MAX = 10

Represents the size of the ShaderStage enum.

ShaderStage SHADER_STAGE_VERTEX_BIT = 1

Vertex shader stage bit (see also SHADER_STAGE_VERTEX).

ShaderStage SHADER_STAGE_FRAGMENT_BIT = 2

Fragment shader stage bit (see also SHADER_STAGE_FRAGMENT).

ShaderStage SHADER_STAGE_TESSELATION_CONTROL_BIT = 4

Tessellation control shader stage bit (see also SHADER_STAGE_TESSELATION_CONTROL).

ShaderStage SHADER_STAGE_TESSELATION_EVALUATION_BIT = 8

Tessellation evaluation shader stage bit (see also SHADER_STAGE_TESSELATION_EVALUATION).

ShaderStage SHADER_STAGE_COMPUTE_BIT = 16

Compute shader stage bit (see also SHADER_STAGE_COMPUTE).

ShaderStage SHADER_STAGE_RAYGEN_BIT = 32

Ray generation shader stage bit (see also SHADER_STAGE_RAYGEN).

ShaderStage SHADER_STAGE_ANY_HIT_BIT = 64

Any hit shader stage bit (see also SHADER_STAGE_ANY_HIT).

ShaderStage SHADER_STAGE_CLOSEST_HIT_BIT = 128

Closest hit shader stage bit (see also SHADER_STAGE_CLOSEST_HIT).

ShaderStage SHADER_STAGE_MISS_BIT = 256

Miss shader stage bit (see also SHADER_STAGE_MISS).

ShaderStage SHADER_STAGE_INTERSECTION_BIT = 512

Intersection shader stage bit (see also SHADER_STAGE_INTERSECTION).

---

enum ShaderLanguage
ShaderLanguage SHADER_LANGUAGE_GLSL = 0

Khronos' GLSL shading language (used natively by OpenGL and Vulkan). This is the language used for core Godot shaders.

ShaderLanguage SHADER_LANGUAGE_HLSL = 1

Microsoft's High-Level Shading Language (used natively by Direct3D, but can also be used in Vulkan).

---

enum PipelineSpecializationConstantType
PipelineSpecializationConstantType PIPELINE_SPECIALIZATION_CONSTANT_TYPE_BOOL = 0

Boolean specialization constant.

PipelineSpecializationConstantType PIPELINE_SPECIALIZATION_CONSTANT_TYPE_INT = 1

Integer specialization constant.

PipelineSpecializationConstantType PIPELINE_SPECIALIZATION_CONSTANT_TYPE_FLOAT = 2

Floating-point specialization constant.

---

enum Features
Features SUPPORTS_METALFX_SPATIAL = 3

Support for MetalFX spatial upscaling.

Features SUPPORTS_METALFX_TEMPORAL = 4

Support for MetalFX temporal upscaling.

Features SUPPORTS_BUFFER_DEVICE_ADDRESS = 6

Features support for buffer device address extension.

Features SUPPORTS_IMAGE_ATOMIC_32_BIT = 7

Support for 32-bit image atomic operations.

Features SUPPORTS_RAY_QUERY = 11

Support for ray query extension.

Note: This is currently only supported when using Vulkan. This is not supported on macOS and iOS (even on hardware supporting raytracing) due to MoltenVK limitations.

Features SUPPORTS_RAYTRACING_PIPELINE = 12

Support for raytracing pipeline extension.

Note: This is currently only supported when using Vulkan. This is not supported on macOS and iOS (even on hardware supporting raytracing) due to MoltenVK limitations.

Features SUPPORTS_HDR_OUTPUT = 13

Support for high dynamic range (HDR) output.

---

enum Limit
Limit LIMIT_MAX_BOUND_UNIFORM_SETS = 0

Maximum number of uniform sets that can be bound at a given time.

Limit LIMIT_MAX_FRAMEBUFFER_COLOR_ATTACHMENTS = 1

Maximum number of color framebuffer attachments that can be used at a given time.

Limit LIMIT_MAX_TEXTURES_PER_UNIFORM_SET = 2

Maximum number of textures that can be used per uniform set.

Limit LIMIT_MAX_SAMPLERS_PER_UNIFORM_SET = 3

Maximum number of samplers that can be used per uniform set.

Limit LIMIT_MAX_STORAGE_BUFFERS_PER_UNIFORM_SET = 4

Maximum number of storage buffers [https://vkguide.dev/docs/chapter-4/storage_buffers/] per uniform set.

Limit LIMIT_MAX_STORAGE_IMAGES_PER_UNIFORM_SET = 5

Maximum number of storage images per uniform set.

Limit LIMIT_MAX_UNIFORM_BUFFERS_PER_UNIFORM_SET = 6

Maximum number of uniform buffers per uniform set.

Limit LIMIT_MAX_DRAW_INDEXED_INDEX = 7

Maximum index for an indexed draw command.

Limit LIMIT_MAX_FRAMEBUFFER_HEIGHT = 8

Maximum height of a framebuffer (in pixels).

Limit LIMIT_MAX_FRAMEBUFFER_WIDTH = 9

Maximum width of a framebuffer (in pixels).

Limit LIMIT_MAX_TEXTURE_ARRAY_LAYERS = 10

Maximum number of texture array layers.

Limit LIMIT_MAX_TEXTURE_SIZE_1D = 11

Maximum supported 1-dimensional texture size (in pixels on a single axis).

Limit LIMIT_MAX_TEXTURE_SIZE_2D = 12

Maximum supported 2-dimensional texture size (in pixels on a single axis).

Limit LIMIT_MAX_TEXTURE_SIZE_3D = 13

Maximum supported 3-dimensional texture size (in pixels on a single axis).

Limit LIMIT_MAX_TEXTURE_SIZE_CUBE = 14

Maximum supported cubemap texture size (in pixels on a single axis of a single face).

Limit LIMIT_MAX_TEXTURES_PER_SHADER_STAGE = 15

Maximum number of textures per shader stage.

Limit LIMIT_MAX_SAMPLERS_PER_SHADER_STAGE = 16

Maximum number of samplers per shader stage.

Limit LIMIT_MAX_STORAGE_BUFFERS_PER_SHADER_STAGE = 17

Maximum number of storage buffers [https://vkguide.dev/docs/chapter-4/storage_buffers/] per shader stage.

Limit LIMIT_MAX_STORAGE_IMAGES_PER_SHADER_STAGE = 18

Maximum number of storage images per shader stage.

Limit LIMIT_MAX_UNIFORM_BUFFERS_PER_SHADER_STAGE = 19

Maximum number of uniform buffers per uniform set.

Limit LIMIT_MAX_PUSH_CONSTANT_SIZE = 20

Maximum size of a push constant. A lot of devices are limited to 128 bytes, so try to avoid exceeding 128 bytes in push constants to ensure compatibility even if your GPU is reporting a higher value.

Limit LIMIT_MAX_UNIFORM_BUFFER_SIZE = 21

Maximum size of a uniform buffer.

Limit LIMIT_MAX_VERTEX_INPUT_ATTRIBUTE_OFFSET = 22

Maximum vertex input attribute offset.

Limit LIMIT_MAX_VERTEX_INPUT_ATTRIBUTES = 23

Maximum number of vertex input attributes.

Limit LIMIT_MAX_VERTEX_INPUT_BINDINGS = 24

Maximum number of vertex input bindings.

Limit LIMIT_MAX_VERTEX_INPUT_BINDING_STRIDE = 25

Maximum vertex input binding stride.

Limit LIMIT_MIN_UNIFORM_BUFFER_OFFSET_ALIGNMENT = 26

Minimum uniform buffer offset alignment.

Limit LIMIT_MAX_COMPUTE_SHARED_MEMORY_SIZE = 27

Maximum shared memory size for compute shaders.

Limit LIMIT_MAX_COMPUTE_WORKGROUP_COUNT_X = 28

Maximum number of workgroups for compute shaders on the X axis.

Limit LIMIT_MAX_COMPUTE_WORKGROUP_COUNT_Y = 29

Maximum number of workgroups for compute shaders on the Y axis.

Limit LIMIT_MAX_COMPUTE_WORKGROUP_COUNT_Z = 30

Maximum number of workgroups for compute shaders on the Z axis.

Limit LIMIT_MAX_COMPUTE_WORKGROUP_INVOCATIONS = 31

Maximum number of workgroup invocations for compute shaders.

Limit LIMIT_MAX_COMPUTE_WORKGROUP_SIZE_X = 32

Maximum workgroup size for compute shaders on the X axis.

Limit LIMIT_MAX_COMPUTE_WORKGROUP_SIZE_Y = 33

Maximum workgroup size for compute shaders on the Y axis.

Limit LIMIT_MAX_COMPUTE_WORKGROUP_SIZE_Z = 34

Maximum workgroup size for compute shaders on the Z axis.

Limit LIMIT_MAX_VIEWPORT_DIMENSIONS_X = 35

Maximum viewport width (in pixels).

Limit LIMIT_MAX_VIEWPORT_DIMENSIONS_Y = 36

Maximum viewport height (in pixels).

Limit LIMIT_METALFX_TEMPORAL_SCALER_MIN_SCALE = 46

Returns the smallest value for ProjectSettings.rendering/scaling_3d/scale when using the MetalFX temporal upscaler.

Note: The returned value is multiplied by a factor of 1000000 to preserve 6 digits of precision. It must be divided by 1000000.0 to convert the value to a floating point number.

Limit LIMIT_METALFX_TEMPORAL_SCALER_MAX_SCALE = 47

Returns the largest value for ProjectSettings.rendering/scaling_3d/scale when using the MetalFX temporal upscaler.

Note: The returned value is multiplied by a factor of 1000000 to preserve 6 digits of precision. It must be divided by 1000000.0 to convert the value to a floating point number.

---

enum MemoryType
MemoryType MEMORY_TEXTURES = 0

Memory taken by textures.

MemoryType MEMORY_BUFFERS = 1

Memory taken by buffers.

MemoryType MEMORY_TOTAL = 2

Total memory taken. This is greater than the sum of MEMORY_TEXTURES and MEMORY_BUFFERS, as it also includes miscellaneous memory usage.

---

enum BreadcrumbMarker
BreadcrumbMarker NONE = 0

No breadcrumb marker will be added.

BreadcrumbMarker REFLECTION_PROBES = 65536

During a GPU crash in dev or debug mode, Godot's error message will include "REFLECTION_PROBES" for added context as to when the crash occurred.

BreadcrumbMarker SKY_PASS = 131072

During a GPU crash in dev or debug mode, Godot's error message will include "SKY_PASS" for added context as to when the crash occurred.

BreadcrumbMarker LIGHTMAPPER_PASS = 196608

During a GPU crash in dev or debug mode, Godot's error message will include "LIGHTMAPPER_PASS" for added context as to when the crash occurred.

BreadcrumbMarker SHADOW_PASS_DIRECTIONAL = 262144

During a GPU crash in dev or debug mode, Godot's error message will include "SHADOW_PASS_DIRECTIONAL" for added context as to when the crash occurred.

BreadcrumbMarker SHADOW_PASS_CUBE = 327680

During a GPU crash in dev or debug mode, Godot's error message will include "SHADOW_PASS_CUBE" for added context as to when the crash occurred.

BreadcrumbMarker OPAQUE_PASS = 393216

During a GPU crash in dev or debug mode, Godot's error message will include "OPAQUE_PASS" for added context as to when the crash occurred.

BreadcrumbMarker ALPHA_PASS = 458752

During a GPU crash in dev or debug mode, Godot's error message will include "ALPHA_PASS" for added context as to when the crash occurred.

BreadcrumbMarker TRANSPARENT_PASS = 524288

During a GPU crash in dev or debug mode, Godot's error message will include "TRANSPARENT_PASS" for added context as to when the crash occurred.

BreadcrumbMarker POST_PROCESSING_PASS = 589824

During a GPU crash in dev or debug mode, Godot's error message will include "POST_PROCESSING_PASS" for added context as to when the crash occurred.

BreadcrumbMarker BLIT_PASS = 655360

During a GPU crash in dev or debug mode, Godot's error message will include "BLIT_PASS" for added context as to when the crash occurred.

BreadcrumbMarker UI_PASS = 720896

During a GPU crash in dev or debug mode, Godot's error message will include "UI_PASS" for added context as to when the crash occurred.

BreadcrumbMarker DEBUG_PASS = 786432

During a GPU crash in dev or debug mode, Godot's error message will include "DEBUG_PASS" for added context as to when the crash occurred.

---

flags DrawFlags: 

DrawFlags DRAW_DEFAULT_ALL = 0

Do not clear or ignore any attachments.

DrawFlags DRAW_CLEAR_COLOR_0 = 1

Clear the first color attachment.

DrawFlags DRAW_CLEAR_COLOR_1 = 2

Clear the second color attachment.

DrawFlags DRAW_CLEAR_COLOR_2 = 4

Clear the third color attachment.

DrawFlags DRAW_CLEAR_COLOR_3 = 8

Clear the fourth color attachment.

DrawFlags DRAW_CLEAR_COLOR_4 = 16

Clear the fifth color attachment.

DrawFlags DRAW_CLEAR_COLOR_5 = 32

Clear the sixth color attachment.

DrawFlags DRAW_CLEAR_COLOR_6 = 64

Clear the seventh color attachment.

DrawFlags DRAW_CLEAR_COLOR_7 = 128

Clear the eighth color attachment.

DrawFlags DRAW_CLEAR_COLOR_MASK = 255

Mask for clearing all color attachments.

DrawFlags DRAW_CLEAR_COLOR_ALL = 255

Clear all color attachments.

DrawFlags DRAW_IGNORE_COLOR_0 = 256

Ignore the previous contents of the first color attachment.

DrawFlags DRAW_IGNORE_COLOR_1 = 512

Ignore the previous contents of the second color attachment.

DrawFlags DRAW_IGNORE_COLOR_2 = 1024

Ignore the previous contents of the third color attachment.

DrawFlags DRAW_IGNORE_COLOR_3 = 2048

Ignore the previous contents of the fourth color attachment.

DrawFlags DRAW_IGNORE_COLOR_4 = 4096

Ignore the previous contents of the fifth color attachment.

DrawFlags DRAW_IGNORE_COLOR_5 = 8192

Ignore the previous contents of the sixth color attachment.

DrawFlags DRAW_IGNORE_COLOR_6 = 16384

Ignore the previous contents of the seventh color attachment.

DrawFlags DRAW_IGNORE_COLOR_7 = 32768

Ignore the previous contents of the eighth color attachment.

DrawFlags DRAW_IGNORE_COLOR_MASK = 65280

Mask for ignoring all the previous contents of the color attachments.

DrawFlags DRAW_IGNORE_COLOR_ALL = 65280

Ignore the previous contents of all color attachments.

DrawFlags DRAW_CLEAR_DEPTH = 65536

Clear the depth attachment.

DrawFlags DRAW_IGNORE_DEPTH = 131072

Ignore the previous contents of the depth attachment.

DrawFlags DRAW_CLEAR_STENCIL = 262144

Clear the stencil attachment.

DrawFlags DRAW_IGNORE_STENCIL = 524288

Ignore the previous contents of the stencil attachment.

DrawFlags DRAW_CLEAR_ALL = 327935

Clear all attachments.

DrawFlags DRAW_IGNORE_ALL = 720640

Ignore the previous contents of all attachments.

---

## Constants

INVALID_ID = -1 

Returned by functions that return an ID if a value is invalid.

INVALID_FORMAT_ID = -1 

Returned by functions that return a format ID if a value is invalid.

---

## Method Descriptions

void barrier(from: BitField[BarrierMask] = 32767, to: BitField[BarrierMask] = 32767) 

Deprecated: Barriers are automatically inserted by RenderingDevice.

This method does nothing.

---

Error blas_build(blas: RID) 

Experimental: This method may be changed or removed in future versions.

Builds the blas.

---

RID blas_create(geometries: Array[RDAccelerationStructureGeometry], flags: BitField[AccelerationStructureFlagBits]) 

Experimental: This method may be changed or removed in future versions.

Creates a new Bottom-Level Acceleration Structure (BLAS). It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingDevice's free_rid() method.

---

Error buffer_clear(buffer: RID, offset: int, size_bytes: int) 

Clears the contents of the buffer, clearing size_bytes bytes, starting at offset.

Prints an error if:

- the size isn't a multiple of four
- the region specified by offset + size_bytes exceeds the buffer
- a draw list is currently active (created by draw_list_begin())
- a compute list is currently active (created by compute_list_begin())

---

Error buffer_copy(src_buffer: RID, dst_buffer: RID, src_offset: int, dst_offset: int, size: int) 

Copies size bytes from the src_buffer at src_offset into dst_buffer at dst_offset.

Prints an error if:

- size exceeds the size of either src_buffer or dst_buffer at their corresponding offsets
- a draw list is currently active (created by draw_list_begin())
- a compute list is currently active (created by compute_list_begin())

---

PackedByteArray buffer_get_data(buffer: RID, offset_bytes: int = 0, size_bytes: int = 0) 

Returns a copy of the data of the specified buffer, optionally offset_bytes and size_bytes can be set to copy only a portion of the buffer.

Note: This method will block the GPU from working until the data is retrieved. Refer to buffer_get_data_async() for an alternative that returns the data in more performant way.

---

Error buffer_get_data_async(buffer: RID, callback: Callable, offset_bytes: int = 0, size_bytes: int = 0) 

Asynchronous version of buffer_get_data(). RenderingDevice will call callback in a certain amount of frames with the data the buffer had at the time of the request.

Note: At the moment, the delay corresponds to the amount of frames specified by ProjectSettings.rendering/rendering_device/vsync/frame_queue_size.

Note: Downloading large buffers can have a prohibitive cost for real-time even when using the asynchronous method due to hardware bandwidth limitations. When dealing with large resources, you can adjust settings such as ProjectSettings.rendering/rendering_device/staging_buffer/block_size_kb to improve the transfer speed at the cost of extra memory.

```gdscript
func _buffer_get_data_callback(array):
    value = array.decode_u32(0)
...
rd.buffer_get_data_async(buffer, _buffer_get_data_callback)
```

---

int buffer_get_device_address(buffer: RID) 

Returns the address of the given buffer which can be passed to shaders in any way to access underlying data. Buffer must have been created with this feature enabled.

Note: You must check that the GPU supports this functionality by calling has_feature() with SUPPORTS_BUFFER_DEVICE_ADDRESS as a parameter.

---

Error buffer_update(buffer: RID, offset: int, size_bytes: int, data: PackedByteArray) 

Updates a region of size_bytes bytes, starting at offset, in the buffer, with the specified data.

Prints an error if:

- the region specified by offset + size_bytes exceeds the buffer
- a draw list is currently active (created by draw_list_begin())
- a compute list is currently active (created by compute_list_begin())

---

void capture_timestamp(name: String) 

Creates a timestamp marker with the specified name. This is used for performance reporting with the get_captured_timestamp_cpu_time(), get_captured_timestamp_gpu_time() and get_captured_timestamp_name() methods.

---

void compute_list_add_barrier(compute_list: int) 

Raises a Vulkan compute barrier in the specified compute_list.

---

int compute_list_begin() 

Starts a list of compute commands created with the compute_* methods. The returned value should be passed to other compute_list_* functions.

Multiple compute lists cannot be created at the same time; you must finish the previous compute list first using compute_list_end().

A simple compute operation might look like this (code is not a complete example):

```gdscript
var rd = RenderingDevice.new()
var compute_list = rd.compute_list_begin()
rd.compute_list_bind_compute_pipeline(compute_list, compute_shader_dilate_pipeline)
rd.compute_list_bind_uniform_set(compute_list, compute_base_uniform_set, 0)
rd.compute_list_bind_uniform_set(compute_list, dilate_uniform_set, 1)
for i in atlas_slices:
    rd.compute_list_set_push_constant(compute_list, push_constant, push_constant.size())
    rd.compute_list_dispatch(compute_list, group_size.x, group_size.y, group_size.z)
    # No barrier, let them run all together.
rd.compute_list_end()
```

---

void compute_list_bind_compute_pipeline(compute_list: int, compute_pipeline: RID) 

Tells the GPU what compute pipeline to use when processing the compute list. If the shader has changed since the last time this function was called, Godot will unbind all descriptor sets and will re-bind them inside compute_list_dispatch().

---

void compute_list_bind_uniform_set(compute_list: int, uniform_set: RID, set_index: int) 

Binds the uniform_set to this compute_list. Godot ensures that all textures in the uniform set have the correct Vulkan access masks. If Godot had to change access masks of textures, it will raise a Vulkan image memory barrier.

---

void compute_list_dispatch(compute_list: int, x_groups: int, y_groups: int, z_groups: int) 

Submits the compute list for processing on the GPU. This is the compute equivalent to draw_list_draw().

---

void compute_list_dispatch_indirect(compute_list: int, buffer: RID, offset: int) 

Submits the compute list for processing on the GPU with the given group counts stored in the buffer at offset. Buffer must have been created with STORAGE_BUFFER_USAGE_DISPATCH_INDIRECT flag.

---

void compute_list_end() 

Finishes a list of compute commands created with the compute_* methods.

---

void compute_list_set_push_constant(compute_list: int, buffer: PackedByteArray, size_bytes: int) 

Sets the push constant data to buffer for the specified compute_list. The shader determines how this binary data is used. The buffer's size in bytes must also be specified in size_bytes (this can be obtained by calling the PackedByteArray.size() method on the passed buffer).

---

RID compute_pipeline_create(shader: RID, specialization_constants: Array[RDPipelineSpecializationConstant] = []) 

Creates a new compute pipeline. It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingDevice's free_rid() method.

This will be freed automatically when the shader is freed.

---

bool compute_pipeline_is_valid(compute_pipeline: RID) 

Returns true if the compute pipeline specified by the compute_pipeline RID is valid, false otherwise.

---

RenderingDevice create_local_device() 

Create a new local RenderingDevice. This is most useful for performing compute operations on the GPU independently from the rest of the engine.

---

void draw_command_begin_label(name: String, color: Color) 

Create a command buffer debug label region that can be displayed in third-party tools such as RenderDoc [https://renderdoc.org/]. All regions must be ended with a draw_command_end_label() call. When viewed from the linear series of submissions to a single queue, calls to draw_command_begin_label() and draw_command_end_label() must be matched and balanced.

The VK_EXT_DEBUG_UTILS_EXTENSION_NAME Vulkan extension must be available and enabled for command buffer debug label region to work. See also draw_command_end_label().

---

void draw_command_end_label() 

Ends the command buffer debug label region started by a draw_command_begin_label() call.

---

void draw_command_insert_label(name: String, color: Color) 

Deprecated: Inserting labels no longer applies due to command reordering.

This method does nothing.

---

int draw_list_begin(framebuffer: RID, draw_flags: BitField[DrawFlags] = 0, clear_color_values: PackedColorArray = PackedColorArray(), clear_depth_value: float = 1.0, clear_stencil_value: int = 0, region: Rect2 = Rect2(0, 0, 0, 0), breadcrumb: int = 0) 

Starts a list of raster drawing commands created with the draw_* methods. The returned value should be passed to other draw_list_* functions.

Multiple draw lists cannot be created at the same time; you must finish the previous draw list first using draw_list_end().

A simple drawing operation might look like this (code is not a complete example):

```gdscript
var rd = RenderingDevice.new()
var clear_colors = PackedColorArray([Color(0, 0, 0, 0), Color(0, 0, 0, 0), Color(0, 0, 0, 0)])
var draw_list = rd.draw_list_begin(framebuffers[i], RenderingDevice.CLEAR_COLOR_ALL, clear_colors, true, 1.0f, true, 0, Rect2(), RenderingDevice.OPAQUE_PASS)
# Draw opaque.
rd.draw_list_bind_render_pipeline(draw_list, raster_pipeline)
rd.draw_list_bind_uniform_set(draw_list, raster_base_uniform, 0)
rd.draw_list_set_push_constant(draw_list, raster_push_constant, raster_push_constant.size())
rd.draw_list_draw(draw_list, false, 1, slice_triangle_count[i] * 3)
# Draw wire.
rd.draw_list_bind_render_pipeline(draw_list, raster_pipeline_wire)
rd.draw_list_bind_uniform_set(draw_list, raster_base_uniform, 0)
rd.draw_list_set_push_constant(draw_list, raster_push_constant, raster_push_constant.size())
rd.draw_list_draw(draw_list, false, 1, slice_triangle_count[i] * 3)
rd.draw_list_end()
```

The draw_flags indicates if the texture attachments of the framebuffer should be cleared or ignored. Only one of the two flags can be used for each individual attachment. Ignoring an attachment means that any contents that existed before the draw list will be completely discarded, reducing the memory bandwidth used by the render pass but producing garbage results if the pixels aren't replaced. The default behavior allows the engine to figure out the right operation to use if the texture is discardable, which can result in increased performance. See RDTextureFormat or texture_set_discardable().

The breadcrumb parameter can be an arbitrary 32-bit integer that is useful to diagnose GPU crashes. If Godot is built in dev or debug mode; when the GPU crashes Godot will dump all shaders that were being executed at the time of the crash and the breadcrumb is useful to diagnose what passes did those shaders belong to.

It does not affect rendering behavior and can be set to 0. It is recommended to use BreadcrumbMarker enumerations for consistency but it's not required. It is also possible to use bitwise operations to add extra data. e.g.

```gdscript
rd.draw_list_begin(fb[i], RenderingDevice.CLEAR_COLOR_ALL, clear_colors, true, 1.0f, true, 0, Rect2(), RenderingDevice.OPAQUE_PASS | 5)
```

---

int draw_list_begin_for_screen(screen: int = 0, clear_color: Color = Color(0, 0, 0, 1)) 

High-level variant of draw_list_begin(), with the parameters automatically being adjusted for drawing onto the window specified by the screen ID.

Note: Cannot be used with local RenderingDevices, as these don't have a screen. If called on a local RenderingDevice, draw_list_begin_for_screen() returns INVALID_ID.

---

PackedInt64Array draw_list_begin_split(framebuffer: RID, splits: int, initial_color_action: InitialAction, final_color_action: FinalAction, initial_depth_action: InitialAction, final_depth_action: FinalAction, clear_color_values: PackedColorArray = PackedColorArray(), clear_depth: float = 1.0, clear_stencil: int = 0, region: Rect2 = Rect2(0, 0, 0, 0), storage_textures: Array[RID] = []) 

Deprecated: Split draw lists are used automatically by RenderingDevice.

This method does nothing and always returns an empty PackedInt64Array.

---

void draw_list_bind_index_array(draw_list: int, index_array: RID) 

Binds index_array to the specified draw_list.

---

void draw_list_bind_render_pipeline(draw_list: int, render_pipeline: RID) 

Binds render_pipeline to the specified draw_list.

---

void draw_list_bind_uniform_set(draw_list: int, uniform_set: RID, set_index: int) 

Binds uniform_set to the specified draw_list. A set_index must also be specified, which is an identifier starting from 0 that must match the one expected by the draw list.

---

void draw_list_bind_vertex_array(draw_list: int, vertex_array: RID) 

Binds vertex_array to the specified draw_list.

---

void draw_list_bind_vertex_buffers_format(draw_list: int, vertex_format: int, vertex_count: int, vertex_buffers: Array[RID], offsets: PackedInt64Array = PackedInt64Array()) 

Binds a set of vertex_buffers directly to the specified draw_list using vertex_format without creating a vertex array RID. Provide the number of vertices in vertex_count; optional per-buffer byte offsets may also be supplied.

---

void draw_list_disable_scissor(draw_list: int) 

Removes and disables the scissor rectangle for the specified draw_list. See also draw_list_enable_scissor().

---

void draw_list_draw(draw_list: int, use_indices: bool, instances: int, procedural_vertex_count: int = 0) 

Submits draw_list for rendering on the GPU. This is the raster equivalent to compute_list_dispatch().

---

void draw_list_draw_indirect(draw_list: int, use_indices: bool, buffer: RID, offset: int = 0, draw_count: int = 1, stride: int = 0) 

Submits draw_list for rendering on the GPU with the given parameters stored in the buffer at offset. Parameters being integers: vertex count, instance count, first vertex, first instance. And when using indices: index count, instance count, first index, vertex offset, first instance. Buffer must have been created with STORAGE_BUFFER_USAGE_DISPATCH_INDIRECT flag.

---

void draw_list_enable_scissor(draw_list: int, rect: Rect2 = Rect2(0, 0, 0, 0)) 

Creates a scissor rectangle and enables it for the specified draw_list. Scissor rectangles are used for clipping by discarding fragments that fall outside a specified rectangular portion of the screen. See also draw_list_disable_scissor().

Note: The specified rect is automatically intersected with the screen's dimensions, which means it cannot exceed the screen's dimensions.

---

void draw_list_end() 

Finishes a list of raster drawing commands created with the draw_* methods.

---

void draw_list_set_blend_constants(draw_list: int, color: Color) 

Sets blend constants for the specified draw_list to color. Blend constants are used only if the graphics pipeline is created with DYNAMIC_STATE_BLEND_CONSTANTS flag set.

---

void draw_list_set_push_constant(draw_list: int, buffer: PackedByteArray, size_bytes: int) 

Sets the push constant data to buffer for the specified draw_list. The shader determines how this binary data is used. The buffer's size in bytes must also be specified in size_bytes (this can be obtained by calling the PackedByteArray.size() method on the passed buffer).

---

int draw_list_switch_to_next_pass() 

Switches to the next draw pass.

---

PackedInt64Array draw_list_switch_to_next_pass_split(splits: int) 

Deprecated: Split draw lists are used automatically by RenderingDevice.

This method does nothing and always returns an empty PackedInt64Array.

---

RID framebuffer_create(textures: Array[RID], validate_with_format: int = -1, view_count: int = 1) 

Creates a new framebuffer. It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingDevice's free_rid() method.

This will be freed automatically when any of the textures is freed.

---

RID framebuffer_create_empty(size: Vector2i, samples: TextureSamples = 0, validate_with_format: int = -1) 

Creates a new empty framebuffer. It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingDevice's free_rid() method.

---

RID framebuffer_create_multipass(textures: Array[RID], passes: Array[RDFramebufferPass], validate_with_format: int = -1, view_count: int = 1) 

Creates a new multipass framebuffer. It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingDevice's free_rid() method.

This will be freed automatically when any of the textures is freed.

---

int framebuffer_format_create(attachments: Array[RDAttachmentFormat], view_count: int = 1) 

Creates a new framebuffer format with the specified attachments and view_count. Returns the new framebuffer's unique framebuffer format ID.

If view_count is greater than or equal to 2, enables multiview which is used for VR rendering. This requires support for the Vulkan multiview extension.

---

int framebuffer_format_create_empty(samples: TextureSamples = 0) 

Creates a new empty framebuffer format with the specified number of samples and returns its ID.

---

int framebuffer_format_create_multipass(attachments: Array[RDAttachmentFormat], passes: Array[RDFramebufferPass], view_count: int = 1) 

Creates a multipass framebuffer format with the specified attachments, passes and view_count and returns its ID. If view_count is greater than or equal to 2, enables multiview which is used for VR rendering. This requires support for the Vulkan multiview extension.

---

TextureSamples framebuffer_format_get_texture_samples(format: int, render_pass: int = 0) 

Returns the number of texture samples used for the given framebuffer format ID (returned by framebuffer_get_format()).

---

int framebuffer_get_format(framebuffer: RID) 

Returns the format ID of the framebuffer specified by the framebuffer RID. This ID is guaranteed to be unique for the same formats and does not need to be freed.

---

bool framebuffer_is_valid(framebuffer: RID) const 

Returns true if the framebuffer specified by the framebuffer RID is valid, false otherwise.

---

void free_rid(rid: RID) 

Tries to free an object in the RenderingDevice. To avoid memory leaks, this should be called after using an object as memory management does not occur automatically when using RenderingDevice directly.

---

void full_barrier() 

Deprecated: Barriers are automatically inserted by RenderingDevice.

This method does nothing.

---

int get_captured_timestamp_cpu_time(index: int) const 

Returns the timestamp in CPU time for the rendering step specified by index (in microseconds since the engine started). See also get_captured_timestamp_gpu_time() and capture_timestamp().

---

int get_captured_timestamp_gpu_time(index: int) const 

Returns the timestamp in GPU time for the rendering step specified by index (in microseconds since the engine started). See also get_captured_timestamp_cpu_time() and capture_timestamp().

---

String get_captured_timestamp_name(index: int) const 

Returns the timestamp's name for the rendering step specified by index. See also capture_timestamp().

---

int get_captured_timestamps_count() const 

Returns the total number of timestamps (rendering steps) available for profiling.

---

int get_captured_timestamps_frame() const 

Returns the index of the last frame rendered that has rendering timestamps available for querying.

---

int get_device_allocation_count() const 

Returns how many allocations the GPU has performed for internal driver structures.

This is only used by Vulkan in debug builds and can return 0 when this information is not tracked or unknown.

---

int get_device_allocs_by_object_type(type: int) const 

Same as get_device_allocation_count() but filtered for a given object type.

The type argument must be in range [0; get_tracked_object_type_count - 1]. If get_tracked_object_type_count() is 0, then type argument is ignored and always returns 0.

This is only used by Vulkan in debug builds and can return 0 when this information is not tracked or unknown.

---

int get_device_memory_by_object_type(type: int) const 

Same as get_device_total_memory() but filtered for a given object type.

The type argument must be in range [0; get_tracked_object_type_count - 1]. If get_tracked_object_type_count() is 0, then type argument is ignored and always returns 0.

This is only used by Vulkan in debug builds and can return 0 when this information is not tracked or unknown.

---

String get_device_name() const 

Returns the name of the video adapter (e.g. "GeForce GTX 1080/PCIe/SSE2"). Equivalent to RenderingServer.get_video_adapter_name(). See also get_device_vendor_name().

---

String get_device_pipeline_cache_uuid() const 

Returns the universally unique identifier for the pipeline cache. This is used to cache shader files on disk, which avoids shader recompilations on subsequent engine runs. This UUID varies depending on the graphics card model, but also the driver version. Therefore, updating graphics drivers will invalidate the shader cache.

---

int get_device_total_memory() const 

Returns how much bytes the GPU is using.

This is only used by Vulkan in debug builds and can return 0 when this information is not tracked or unknown.

---

String get_device_vendor_name() const 

Returns the vendor of the video adapter (e.g. "NVIDIA Corporation"). Equivalent to RenderingServer.get_video_adapter_vendor(). See also get_device_name().

---

int get_driver_allocation_count() const 

Returns how many allocations the GPU driver has performed for internal driver structures.

This is only used by Vulkan in debug builds and can return 0 when this information is not tracked or unknown.

---

int get_driver_allocs_by_object_type(type: int) const 

Same as get_driver_allocation_count() but filtered for a given object type.

The type argument must be in range [0; get_tracked_object_type_count - 1]. If get_tracked_object_type_count() is 0, then type argument is ignored and always returns 0.

This is only used by Vulkan in debug builds and can return 0 when this information is not tracked or unknown.

---

String get_driver_and_device_memory_report() const 

Returns string report in CSV format using the following methods:

- get_tracked_object_name()
- get_tracked_object_type_count()
- get_driver_total_memory()
- get_driver_allocation_count()
- get_driver_memory_by_object_type()
- get_driver_allocs_by_object_type()
- get_device_total_memory()
- get_device_allocation_count()
- get_device_memory_by_object_type()
- get_device_allocs_by_object_type()

This is only used by Vulkan in debug builds. Godot must also be started with the --extra-gpu-memory-tracking command line argument.

---

int get_driver_memory_by_object_type(type: int) const 

Same as get_driver_total_memory() but filtered for a given object type.

The type argument must be in range [0; get_tracked_object_type_count - 1]. If get_tracked_object_type_count() is 0, then type argument is ignored and always returns 0.

This is only used by Vulkan in debug builds and can return 0 when this information is not tracked or unknown.

---

int get_driver_resource(resource: DriverResource, rid: RID, index: int) 

Returns the unique identifier of the driver resource for the specified rid. Some driver resource types ignore the specified rid. index is always ignored but must be specified anyway.

---

int get_driver_total_memory() const 

Returns how much bytes the GPU driver is using for internal driver structures.

This is only used by Vulkan in debug builds and can return 0 when this information is not tracked or unknown.

---

int get_frame_delay() const 

Returns the frame count kept by the graphics API. Higher values result in higher input lag, but with more consistent throughput. For the main RenderingDevice, frames are cycled (usually 3 with triple-buffered V-Sync enabled). However, local RenderingDevices only have 1 frame.

---

int get_memory_usage(type: MemoryType) const 

Returns the memory usage in bytes corresponding to the given type. When using Vulkan, these statistics are calculated by Vulkan Memory Allocator [https://github.com/GPUOpen-LibrariesAndSDKs/VulkanMemoryAllocator].

---

String get_perf_report() const 

Returns a string with a performance report from the past frame. Updates every frame.

---

String get_tracked_object_name(type_index: int) const 

Returns the name of the type of object for the given type_index. This value must be in range [0; get_tracked_object_type_count - 1]. If get_tracked_object_type_count() is 0, then type argument is ignored and always returns the same string.

The return value is important because it gives meaning to the types passed to get_driver_memory_by_object_type(), get_driver_allocs_by_object_type(), get_device_memory_by_object_type(), and get_device_allocs_by_object_type(). Examples of strings it can return (not exhaustive):

- DEVICE_MEMORY
- PIPELINE_CACHE
- SWAPCHAIN_KHR
- COMMAND_POOL

Thus if e.g. get_tracked_object_name(5) returns "COMMAND_POOL", then get_device_memory_by_object_type(5) returns the bytes used by the GPU for command pools.

This is only used by Vulkan in debug builds. Godot must also be started with the --extra-gpu-memory-tracking command line argument.

---

int get_tracked_object_type_count() const 

Returns how many types of trackable objects there are.

This is only used by Vulkan in debug builds. Godot must also be started with the --extra-gpu-memory-tracking command line argument.

---

bool has_feature(feature: Features) const 

Returns true if the feature is supported by the GPU.

---

RID hit_sbt_create(raytracing_pipeline: RID, initial_hit_group_capacity: int) 

Experimental: This method may be changed or removed in future versions.

Creates a new hit shader binding table (SBT). It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingDevice's free_rid() method.

This will be freed automatically when the raytracing_pipeline is freed.

The hit SBT resizes itself as needed. initial_hit_group_capacity is used to allocate the initial backing memory.

---

int hit_sbt_range_alloc(hit_sbt: RID, hit_group_count: int) 

Experimental: This method may be changed or removed in future versions.

Allocates a contiguous range of SBT entries from hit_sbt.

The returned value should be assigned to RDAccelerationStructureInstance.hit_sbt_range.

During ray traversal, hit group index is computed as:

(geometry index in RDAccelerationStructureInstance.blas)

× (SBT stride used in traceRayEXT)

- (SBT offset used in traceRayEXT)
- (range offset)

hit_group_count must be large enough to cover all SBT entries that may be indexed by this equation. This typically corresponds to:

(geometry count in RDAccelerationStructureInstance.blas)

× (SBT stride used in traceRayEXT)

The allocated range is uninitialized and must be filled using hit_sbt_range_update().

---

Error hit_sbt_range_free(hit_sbt: RID, range: int) 

Experimental: This method may be changed or removed in future versions.

Frees a hit SBT range previously allocated with hit_sbt_range_alloc().

The range must not be in use by any acceleration structure after being freed.

---

Error hit_sbt_range_update(hit_sbt: RID, range: int, offset: int, hit_group_indices: PackedInt32Array) 

Experimental: This method may be changed or removed in future versions.

Updates the contents of a hit SBT range.

hit_group_indices specifies indices into the hit group array provided in raytracing_pipeline_create().

The offset parameter specifies where within the allocated range the writing begins. This allows partial updates of a range. However, the complete range must be fully initialized before it is used in a raytracing dispatch.

---

Error hit_sbt_set_pipeline(hit_sbt: RID, raytracing_pipeline: RID) 

Experimental: This method may be changed or removed in future versions.

Sets a new raytracing_pipeline for hit_sbt.

The new pipeline must be a superset of the previous one. Existing hit groups must keep the same order and new hit groups should be appended to the end. This preserves existing SBT entries.

The previous pipeline must remain valid during the call.

---

RID index_array_create(index_buffer: RID, index_offset: int, index_count: int) 

Creates a new index array. It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingDevice's free_rid() method.

This will be freed automatically when the index_buffer is freed.

---

RID index_buffer_create(size_indices: int, format: IndexBufferFormat, data: PackedByteArray = PackedByteArray(), use_restart_indices: bool = false, creation_bits: BitField[BufferCreationBits] = 0) 

Creates a new index buffer. It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingDevice's free_rid() method.

---

int limit_get(limit: Limit) const 

Returns the value of the specified limit. This limit varies depending on the current graphics hardware (and sometimes the driver version). If the given limit is exceeded, rendering errors will occur.

Limits for various graphics hardware can be found in the Vulkan Hardware Database [https://vulkan.gpuinfo.org/].

---

int raytracing_list_begin() 

Experimental: This method may be changed or removed in future versions.

Starts a list of raytracing commands. The returned value should be passed to other raytracing_list_* functions.

Multiple raytracing lists cannot be created at the same time; you must finish the previous raytracing list first using raytracing_list_end().

A simple raytracing operation might look like this (code is not a complete example):

```
var rd = RenderingDevice.new()
assert(rd.has_feature(RenderingDevice.SUPPORTS_RAYTRACING_PIPELINE))
# Create a BLAS for a mesh.
var geometry = RDAccelerationStructureGeometry.new()
geometry.flags = RenderingDevice.ACCELERATION_STRUCTURE_GEOMETRY_OPAQUE_BIT
geometry.vertex_buffer = vertex_buffer
geometry.vertex_stride = 12
geometry.vertex_format = RenderingDevice.DATA_FORMAT_R32G32B32_SFLOAT
geometry.vertex_count = 3
geometry.index_buffer = index_buffer
geometry.index_count = 3
geometries.push_back(geometry)
blas = rd.blas_create([geometry], 0)
# Create TLAS.
tlas = rd.tlas_create(1, 0)
# Build acceleration structures.
rd.blas_build(blas)
var instance = RDAccelerationStructureInstance.new()
instance.blas = blas
instance.hit_sbt_range = rd.hit_sbt_range_alloc(hit_sbt, 1)
rd.hit_sbt_range_update(hit_sbt, instance.hit_sbt_range, 0, [0])
rd.tlas_build(tlas, [instance])
var raylist = rd.raytracing_list_begin()
# Bind pipeline and uniforms.
rd.raytracing_list_bind_raytracing_pipeline(raylist, raytracing_pipeline)
rd.raytracing_list_bind_uniform_set(raylist, uniform_set, 0)
# Trace rays.
var width = get_viewport().size.x
var height = get_viewport().size.y
rd.raytracing_list_trace_rays(raylist, 0, hit_sbt, width, height, 1)
rd.raytracing_list_end()
```

---

void raytracing_list_bind_raytracing_pipeline(raytracing_list: int, raytracing_pipeline: RID) 

Experimental: This method may be changed or removed in future versions.

Binds raytracing_pipeline to the specified raytracing_list.

---

void raytracing_list_bind_uniform_set(raytracing_list: int, uniform_set: RID, set_index: int) 

Experimental: This method may be changed or removed in future versions.

Binds the uniform_set to this raytracing_list.

---

void raytracing_list_end() 

Experimental: This method may be changed or removed in future versions.

Finishes a list of raytracing commands created with the raytracing_* methods.

---

void raytracing_list_set_push_constant(raytracing_list: int, buffer: PackedByteArray, size_bytes: int) 

Experimental: This method may be changed or removed in future versions.

Sets the push constant data to buffer for the specified raytracing_list. The shader determines how this binary data is used. The buffer's size in bytes must also be specified in size_bytes (this can be obtained by calling the PackedByteArray.size() method on the passed buffer).

---

void raytracing_list_trace_rays(raytracing_list: int, raygen_shader_index: int, hit_sbt: RID, width: int, height: int, depth: int) 

Experimental: This method may be changed or removed in future versions.

Initializes a raytracing dispatch for raytracing_list, launching width × height × depth rays.

raygen_shader_index selects the ray generation shader from the pipeline bound with raytracing_list_bind_raytracing_pipeline().

hit_sbt must use the same pipeline bound to raytracing_list.

---

RID raytracing_pipeline_create(raygen_shaders: Array[RDPipelineShader], miss_shaders: Array[RDPipelineShader], hit_groups: Array[RDHitGroup], max_trace_recursion_depth: int) 

Experimental: This method may be changed or removed in future versions.

Creates a new raytracing pipeline. It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingDevice's free_rid() method.

Each shader must provide the required stage. All stages must use compatible pipeline layouts. The pipeline selects the required stage from each shader.

Input order defines stable indices used by the API:

- raygen_shaders is indexed in raytracing_list_trace_rays().
- miss_shaders is indexed in traceRayEXT.
- hit_groups is indexed in hit_sbt_range_update().

---

bool raytracing_pipeline_is_valid(raytracing_pipeline: RID) 

Experimental: This method may be changed or removed in future versions.

Returns true if the raytracing pipeline specified by the raytracing_pipeline RID is valid, false otherwise.

---

RID render_pipeline_create(shader: RID, framebuffer_format: int, vertex_format: int, primitive: RenderPrimitive, rasterization_state: RDPipelineRasterizationState, multisample_state: RDPipelineMultisampleState, stencil_state: RDPipelineDepthStencilState, color_blend_state: RDPipelineColorBlendState, dynamic_state_flags: BitField[PipelineDynamicStateFlags] = 0, for_render_pass: int = 0, specialization_constants: Array[RDPipelineSpecializationConstant] = []) 

Creates a new render pipeline. It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingDevice's free_rid() method.

This will be freed automatically when the shader is freed.

---

bool render_pipeline_is_valid(render_pipeline: RID) 

Returns true if the render pipeline specified by the render_pipeline RID is valid, false otherwise.

---

RID sampler_create(state: RDSamplerState) 

Creates a new sampler. It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingDevice's free_rid() method.

---

bool sampler_is_format_supported_for_filter(format: DataFormat, sampler_filter: SamplerFilter) const 

Returns true if implementation supports using a texture of format with the given sampler_filter.

---

int screen_get_framebuffer_format(screen: int = 0) const 

Returns the framebuffer format of the given screen.

Note: Only the main RenderingDevice returned by RenderingServer.get_rendering_device() has a format. If called on a local RenderingDevice, this method prints an error and returns INVALID_ID.

---

int screen_get_height(screen: int = 0) const 

Returns the window height matching the graphics API context for the given window ID (in pixels). Despite the parameter being named screen, this returns the window size. See also screen_get_width().

Note: Only the main RenderingDevice returned by RenderingServer.get_rendering_device() has a height. If called on a local RenderingDevice, this method prints an error and returns INVALID_ID.

---

int screen_get_width(screen: int = 0) const 

Returns the window width matching the graphics API context for the given window ID (in pixels). Despite the parameter being named screen, this returns the window size. See also screen_get_height().

Note: Only the main RenderingDevice returned by RenderingServer.get_rendering_device() has a width. If called on a local RenderingDevice, this method prints an error and returns INVALID_ID.

---

void set_resource_name(id: RID, name: String) 

Sets the resource name for id to name. This is used for debugging with third-party tools such as RenderDoc [https://renderdoc.org/].

The following types of resources can be named: texture, sampler, vertex buffer, index buffer, uniform buffer, texture buffer, storage buffer, uniform set buffer, shader, render pipeline and compute pipeline. Framebuffers cannot be named. Attempting to name an incompatible resource type will print an error.

Note: Resource names are only set when the engine runs in verbose mode (OS.is_stdout_verbose() = true), or when using an engine build compiled with the dev_mode=yes SCons option. The graphics driver must also support the VK_EXT_DEBUG_UTILS_EXTENSION_NAME Vulkan extension for named resources to work.

---

PackedByteArray shader_compile_binary_from_spirv(spirv_data: RDShaderSPIRV, name: String = "") 

Compiles a binary shader from spirv_data and returns the compiled binary data as a PackedByteArray. This compiled shader is specific to the GPU model and driver version used; it will not work on different GPU models or even different driver versions. See also shader_compile_spirv_from_source().

name is an optional human-readable name that can be given to the compiled shader for organizational purposes.

---

RDShaderSPIRV shader_compile_spirv_from_source(shader_source: RDShaderSource, allow_cache: bool = true) 

Compiles a SPIR-V from the shader source code in shader_source and returns the SPIR-V as an RDShaderSPIRV. This intermediate language shader is portable across different GPU models and driver versions, but cannot be run directly by GPUs until compiled into a binary shader using shader_compile_binary_from_spirv().

If allow_cache is true, make use of the shader cache generated by Godot. This avoids a potentially lengthy shader compilation step if the shader is already in cache. If allow_cache is false, Godot's shader cache is ignored and the shader will always be recompiled.

---

RID shader_create_from_bytecode(binary_data: PackedByteArray, placeholder_rid: RID = RID()) 

Creates a new shader instance from a binary compiled shader. It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingDevice's free_rid() method. See also shader_compile_binary_from_spirv() and shader_create_from_spirv().

---

RID shader_create_from_spirv(spirv_data: RDShaderSPIRV, name: String = "") 

Creates a new shader instance from SPIR-V intermediate code. It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingDevice's free_rid() method. See also shader_compile_spirv_from_source() and shader_create_from_bytecode().

---

RID shader_create_placeholder() 

Create a placeholder RID by allocating an RID without initializing it for use in shader_create_from_bytecode(). This allows you to create an RID for a shader and pass it around, but defer compiling the shader to a later time.

---

int shader_get_vertex_input_attribute_mask(shader: RID) 

Returns the internal vertex input mask. Internally, the vertex input mask is an unsigned integer consisting of the locations (specified in GLSL via. layout(location = ...)) of the input variables (specified in GLSL by the in keyword).

---

RID storage_buffer_create(size_bytes: int, data: PackedByteArray = PackedByteArray(), usage: BitField[StorageBufferUsage] = 0, creation_bits: BitField[BufferCreationBits] = 0) 

Creates a storage buffer [https://vkguide.dev/docs/chapter-4/storage_buffers/] with the specified data and usage. It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingDevice's free_rid() method.

---

void submit() 

Pushes the frame setup and draw command buffers then marks the local device as currently processing (which allows calling sync()).

Note: Only available in local RenderingDevices.

---

void sync() 

Forces a synchronization between the CPU and GPU, which may be required in certain cases. Only call this when needed, as CPU-GPU synchronization has a performance cost.

Note: Only available in local RenderingDevices.

Note: sync() can only be called after a submit().

---

RID texture_buffer_create(size_bytes: int, format: DataFormat, data: PackedByteArray = PackedByteArray()) 

Creates a new texture buffer. It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingDevice's free_rid() method.

---

Error texture_clear(texture: RID, color: Color, base_mipmap: int, mipmap_count: int, base_layer: int, layer_count: int) 

Clears the specified texture by replacing all of its pixels with the specified color. base_mipmap and mipmap_count determine which mipmaps of the texture are affected by this clear operation, while base_layer and layer_count determine which layers of a 3D texture (or texture array) are affected by this clear operation. For 2D textures (which only have one layer by design), base_layer must be 0 and layer_count must be 1.

Note: texture can't be cleared while a draw list that uses it as part of a framebuffer is being created. Ensure the draw list is finalized (and that the color/depth texture using it is not set to FINAL_ACTION_CONTINUE) to clear this texture.

---

Error texture_copy(from_texture: RID, to_texture: RID, from_pos: Vector3, to_pos: Vector3, size: Vector3, src_mipmap: int, dst_mipmap: int, src_layer: int, dst_layer: int) 

Copies the from_texture to to_texture with the specified from_pos, to_pos and size coordinates. For 2-dimensional textures, from_pos and to_pos must have a Z axis of 0, and size must have a Z axis of 1. Source and destination mipmaps/layers must also be specified, with these parameters being 0 for textures without mipmaps or single-layer textures. Returns @GlobalScope.OK if the texture copy was successful or @GlobalScope.ERR_INVALID_PARAMETER otherwise.

Note: from_texture texture can't be copied while a draw list that uses it as part of a framebuffer is being created. Ensure the draw list is finalized (and that the color/depth texture using it is not set to FINAL_ACTION_CONTINUE) to copy this texture.

Note: from_texture texture requires the TEXTURE_USAGE_CAN_COPY_FROM_BIT to be retrieved.

Note: to_texture can't be copied while a draw list that uses it as part of a framebuffer is being created. Ensure the draw list is finalized (and that the color/depth texture using it is not set to FINAL_ACTION_CONTINUE) to copy this texture.

Note: to_texture requires the TEXTURE_USAGE_CAN_COPY_TO_BIT to be retrieved.

Note: from_texture and to_texture must be of the same type (color or depth).

---

RID texture_create(format: RDTextureFormat, view: RDTextureView, data: Array[PackedByteArray] = []) 

Creates a new texture. It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingDevice's free_rid() method.

Note: data takes an Array of PackedByteArrays. For TEXTURE_TYPE_1D, TEXTURE_TYPE_2D, and TEXTURE_TYPE_3D types, this array should only have one element, a PackedByteArray containing all the data for the texture. For _ARRAY and _CUBE types, the length should be the same as the number of RDTextureFormat.array_layers in format.

Note: Not to be confused with RenderingServer.texture_2d_create(), which creates the Godot-specific Texture2D resource as opposed to the graphics API's own texture type.

---

RID texture_create_from_extension(type: TextureType, format: DataFormat, samples: TextureSamples, usage_flags: BitField[TextureUsageBits], image: int, width: int, height: int, depth: int, layers: int, mipmaps: int = 1) 

Returns an RID for an existing image (VkImage) with the given type, format, samples, usage_flags, width, height, depth, layers, and mipmaps. This can be used to allow Godot to render onto foreign images.

---

RID texture_create_shared(view: RDTextureView, with_texture: RID) 

Creates a shared texture using the specified view and the texture information from with_texture.

This will be freed automatically when the with_texture is freed.

---

RID texture_create_shared_from_slice(view: RDTextureView, with_texture: RID, layer: int, mipmap: int, mipmaps: int = 1, slice_type: TextureSliceType = 0) 

Creates a shared texture using the specified view and the texture information from with_texture's layer and mipmap. The number of included mipmaps from the original texture can be controlled using the mipmaps parameter. Only relevant for textures with multiple layers, such as 3D textures, texture arrays and cubemaps. For single-layer textures, use texture_create_shared().

For 2D textures (which only have one layer), layer must be 0.

Note: Layer slicing is only supported for 2D texture arrays, not 3D textures or cubemaps.

This will be freed automatically when the with_texture is freed.

---

PackedByteArray texture_get_data(texture: RID, layer: int) 

Returns the texture data for the specified layer as raw binary data. For 2D textures (which only have one layer), layer must be 0.

Note: texture can't be retrieved while a draw list that uses it as part of a framebuffer is being created. Ensure the draw list is finalized (and that the color/depth texture using it is not set to FINAL_ACTION_CONTINUE) to retrieve this texture. Otherwise, an error is printed and an empty PackedByteArray is returned.

Note: texture requires the TEXTURE_USAGE_CAN_COPY_FROM_BIT to be retrieved. Otherwise, an error is printed and an empty PackedByteArray is returned.

Note: This method will block the GPU from working until the data is retrieved. Refer to texture_get_data_async() for an alternative that returns the data in more performant way.

---

Error texture_get_data_async(texture: RID, layer: int, callback: Callable) 

Asynchronous version of texture_get_data(). RenderingDevice will call callback in a certain amount of frames with the data the texture had at the time of the request.

Note: At the moment, the delay corresponds to the amount of frames specified by ProjectSettings.rendering/rendering_device/vsync/frame_queue_size.

Note: Downloading large textures can have a prohibitive cost for real-time even when using the asynchronous method due to hardware bandwidth limitations. When dealing with large resources, you can adjust settings such as ProjectSettings.rendering/rendering_device/staging_buffer/texture_download_region_size_px and ProjectSettings.rendering/rendering_device/staging_buffer/block_size_kb to improve the transfer speed at the cost of extra memory.

```gdscript
func _texture_get_data_callback(array):
    value = array.decode_u32(0)
...
rd.texture_get_data_async(texture, 0, _texture_get_data_callback)
```

---

RDTextureFormat texture_get_format(texture: RID) 

Returns the data format used to create this texture.

---

int texture_get_native_handle(texture: RID) 

Deprecated: Use get_driver_resource() with DRIVER_RESOURCE_TEXTURE instead.

Returns the internal graphics handle for this texture object. For use when communicating with third-party APIs mostly with GDExtension.

Note: This function returns a uint64_t which internally maps to a GLuint (OpenGL) or VkImage (Vulkan).

---

bool texture_is_discardable(texture: RID) 

Returns true if the texture is discardable, false otherwise. See RDTextureFormat or texture_set_discardable().

---

bool texture_is_format_supported_for_usage(format: DataFormat, usage_flags: BitField[TextureUsageBits]) const 

Returns true if the specified format is supported for the given usage_flags, false otherwise.

---

bool texture_is_shared(texture: RID) 

Returns true if the texture is shared, false otherwise. See RDTextureView.

---

bool texture_is_valid(texture: RID) 

Returns true if the texture is valid, false otherwise.

---

Error texture_resolve_multisample(from_texture: RID, to_texture: RID) 

Resolves the from_texture texture onto to_texture with multisample antialiasing enabled. This must be used when rendering a framebuffer for MSAA to work. Returns @GlobalScope.OK if successful, @GlobalScope.ERR_INVALID_PARAMETER otherwise.

Note: from_texture and to_texture textures must have the same dimension, format and type (color or depth).

Note: from_texture can't be copied while a draw list that uses it as part of a framebuffer is being created. Ensure the draw list is finalized (and that the color/depth texture using it is not set to FINAL_ACTION_CONTINUE) to resolve this texture.

Note: from_texture requires the TEXTURE_USAGE_CAN_COPY_FROM_BIT to be retrieved.

Note: from_texture must be multisampled and must also be 2D (or a slice of a 3D/cubemap texture).

Note: to_texture can't be copied while a draw list that uses it as part of a framebuffer is being created. Ensure the draw list is finalized (and that the color/depth texture using it is not set to FINAL_ACTION_CONTINUE) to resolve this texture.

Note: to_texture texture requires the TEXTURE_USAGE_CAN_COPY_TO_BIT to be retrieved.

Note: to_texture texture must not be multisampled and must also be 2D (or a slice of a 3D/cubemap texture).

---

void texture_set_discardable(texture: RID, discardable: bool) 

Updates the discardable property of texture.

If a texture is discardable, its contents do not need to be preserved between frames. This flag is only relevant when the texture is used as target in a draw list.

This information is used by RenderingDevice to figure out if a texture's contents can be discarded, eliminating unnecessary writes to memory and boosting performance.

---

Error texture_update(texture: RID, layer: int, data: PackedByteArray) 

Updates texture data with new data, replacing the previous data in place. The updated texture data must have the same dimensions and format. For 2D textures (which only have one layer), layer must be 0. Returns @GlobalScope.OK if the update was successful, @GlobalScope.ERR_INVALID_PARAMETER otherwise.

Note: Updating textures is forbidden during creation of a draw or compute list.

Note: The existing texture can't be updated while a draw list that uses it as part of a framebuffer is being created. Ensure the draw list is finalized (and that the color/depth texture using it is not set to FINAL_ACTION_CONTINUE) to update this texture.

Note: The existing texture requires the TEXTURE_USAGE_CAN_UPDATE_BIT to be updatable.

---

Error tlas_build(tlas: RID, instances: Array[RDAccelerationStructureInstance]) 

Experimental: This method may be changed or removed in future versions.

Builds the tlas. The contents of previous builds are discarded.

Any BLAS provided through the RDAccelerationStructureInstance.blas member must already have been built using the blas_build() method.

The number of instances can be equal to or smaller than the maximum instance count provided in the tlas_create() method.

Note: Freeing or rebuilding any of the provided BLASes after this method invalidates the TLAS and requires it to be rebuilt.

---

RID tlas_create(max_instance_count: int, flags: BitField[AccelerationStructureFlagBits]) 

Experimental: This method may be changed or removed in future versions.

Creates a new Top-Level Acceleration Structure (TLAS). It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingDevice's free_rid() method.

---

RID uniform_buffer_create(size_bytes: int, data: PackedByteArray = PackedByteArray(), creation_bits: BitField[BufferCreationBits] = 0) 

Creates a new uniform buffer. It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingDevice's free_rid() method.

---

RID uniform_set_create(uniforms: Array[RDUniform], shader: RID, shader_set: int) 

Creates a new uniform set. It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingDevice's free_rid() method.

This will be freed automatically when the shader or any of the RIDs in the uniforms is freed.

---

bool uniform_set_is_valid(uniform_set: RID) 

Checks if the uniform_set is valid, i.e. is owned.

---

RID vertex_array_create(vertex_count: int, vertex_format: int, src_buffers: Array[RID], offsets: PackedInt64Array = PackedInt64Array()) 

Creates a vertex array based on the specified buffers. Optionally, offsets (in bytes) may be defined for each buffer.

Once finished with your RID, you will want to free the RID using the RenderingDevice's free_rid() method.

This will be freed automatically when any of the src_buffers is freed.

---

RID vertex_buffer_create(size_bytes: int, data: PackedByteArray = PackedByteArray(), creation_bits: BitField[BufferCreationBits] = 0) 

Creates a new vertex buffer. It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingDevice's free_rid() method.

---

int vertex_format_create(vertex_descriptions: Array[RDVertexAttribute]) 

Creates a new vertex format with the specified vertex_descriptions. Returns a unique vertex format ID corresponding to the newly created vertex format.
# RenderingServer

Inherits: Object

Server for anything visible.

## Description

The rendering server is the API backend for everything visible. The whole scene system mounts on it to display. The rendering server is completely opaque: the internals are entirely implementation-specific and cannot be accessed.

The rendering server can be used to bypass the scene/Node system entirely. This can improve performance in cases where the scene system is the bottleneck, but won't improve performance otherwise (for instance, if the GPU is already fully utilized).

Resources are created using the *_create functions. These functions return RIDs which are not references to the objects themselves, but opaque pointers towards these objects.

All objects are drawn to a viewport. You can use the Viewport attached to the SceneTree or you can create one yourself with viewport_create(). When using a custom scenario or canvas, the scenario or canvas needs to be attached to the viewport using viewport_set_scenario() or viewport_attach_canvas().

Scenarios: In 3D, all visual objects must be associated with a scenario. The scenario is a visual representation of the world. If accessing the rendering server from a running game, the scenario can be accessed from the scene tree from any Node3D node with Node3D.get_world_3d(). Otherwise, a scenario can be created with scenario_create().

Similarly, in 2D, a canvas is needed to draw all canvas items.

3D: In 3D, all visible objects are comprised of a resource and an instance. A resource can be a mesh, a particle system, a light, or any other 3D object. In order to be visible resources must be attached to an instance using instance_set_base(). The instance must also be attached to the scenario using instance_set_scenario() in order to be visible. RenderingServer methods that don't have a prefix are usually 3D-specific (but not always).

2D: In 2D, all visible objects are some form of canvas item. In order to be visible, a canvas item needs to be the child of a canvas attached to a viewport, or it needs to be the child of another canvas item that is eventually attached to the canvas. 2D-specific RenderingServer methods generally start with canvas_*.

Headless mode: Starting the engine with the --headless command line argument disables all rendering and window management functions. Most functions from RenderingServer will return dummy values in this case.

## Tutorials

- Optimization using Servers

## Properties

bool | render_loop_enabled

## Methods

RID | area_light_create()
Array[Image] | bake_render_uv2(base: RID, material_overrides: Array[RID], image_size: Vector2i)
void | call_on_render_thread(callable: Callable)
RID | camera_attributes_create()
void | camera_attributes_set_auto_exposure(camera_attributes: RID, enable: bool, min_sensitivity: float, max_sensitivity: float, speed: float, scale: float)
void | camera_attributes_set_dof_blur(camera_attributes: RID, far_enable: bool, far_distance: float, far_transition: float, near_enable: bool, near_distance: float, near_transition: float, amount: float)
void | camera_attributes_set_dof_blur_bokeh_shape(shape: DOFBokehShape)
void | camera_attributes_set_dof_blur_quality(quality: DOFBlurQuality, use_jitter: bool)
void | camera_attributes_set_exposure(camera_attributes: RID, multiplier: float, normalization: float)
RID | camera_create()
void | camera_set_camera_attributes(camera: RID, effects: RID)
void | camera_set_compositor(camera: RID, compositor: RID)
void | camera_set_cull_mask(camera: RID, layers: int)
void | camera_set_environment(camera: RID, env: RID)
void | camera_set_frustum(camera: RID, size: float, offset: Vector2, z_near: float, z_far: float)
void | camera_set_orthogonal(camera: RID, size: float, z_near: float, z_far: float)
void | camera_set_perspective(camera: RID, fovy_degrees: float, z_near: float, z_far: float)
void | camera_set_transform(camera: RID, transform: Transform3D)
void | camera_set_use_vertical_aspect(camera: RID, enable: bool)
RID | canvas_create()
void | canvas_item_add_animation_slice(item: RID, animation_length: float, slice_begin: float, slice_end: float, offset: float = 0.0)
void | canvas_item_add_circle(item: RID, pos: Vector2, radius: float, color: Color, antialiased: bool = false)
void | canvas_item_add_clip_ignore(item: RID, ignore: bool)
void | canvas_item_add_ellipse(item: RID, pos: Vector2, major: float, minor: float, color: Color, antialiased: bool = false)
void | canvas_item_add_lcd_texture_rect_region(item: RID, rect: Rect2, texture: RID, src_rect: Rect2, modulate: Color)
void | canvas_item_add_line(item: RID, from: Vector2, to: Vector2, color: Color, width: float = -1.0, antialiased: bool = false)
void | canvas_item_add_mesh(item: RID, mesh: RID, transform: Transform2D = Transform2D(1, 0, 0, 1, 0, 0), modulate: Color = Color(1, 1, 1, 1), texture: RID = RID())
void | canvas_item_add_msdf_texture_rect_region(item: RID, rect: Rect2, texture: RID, src_rect: Rect2, modulate: Color = Color(1, 1, 1, 1), outline_size: int = 0, px_range: float = 1.0, scale: float = 1.0)
void | canvas_item_add_multiline(item: RID, points: PackedVector2Array, colors: PackedColorArray, width: float = -1.0, antialiased: bool = false)
void | canvas_item_add_multimesh(item: RID, mesh: RID, texture: RID = RID())
void | canvas_item_add_nine_patch(item: RID, rect: Rect2, source: Rect2, texture: RID, topleft: Vector2, bottomright: Vector2, x_axis_mode: NinePatchAxisMode = 0, y_axis_mode: NinePatchAxisMode = 0, draw_center: bool = true, modulate: Color = Color(1, 1, 1, 1))
void | canvas_item_add_particles(item: RID, particles: RID, texture: RID)
void | canvas_item_add_polygon(item: RID, points: PackedVector2Array, colors: PackedColorArray, uvs: PackedVector2Array = PackedVector2Array(), texture: RID = RID())
void | canvas_item_add_polyline(item: RID, points: PackedVector2Array, colors: PackedColorArray, width: float = -1.0, antialiased: bool = false)
void | canvas_item_add_primitive(item: RID, points: PackedVector2Array, colors: PackedColorArray, uvs: PackedVector2Array, texture: RID)
void | canvas_item_add_rect(item: RID, rect: Rect2, color: Color, antialiased: bool = false)
void | canvas_item_add_set_transform(item: RID, transform: Transform2D)
void | canvas_item_add_texture_rect(item: RID, rect: Rect2, texture: RID, tile: bool = false, modulate: Color = Color(1, 1, 1, 1), transpose: bool = false)
void | canvas_item_add_texture_rect_region(item: RID, rect: Rect2, texture: RID, src_rect: Rect2, modulate: Color = Color(1, 1, 1, 1), transpose: bool = false, clip_uv: bool = true)
void | canvas_item_add_triangle_array(item: RID, indices: PackedInt32Array, points: PackedVector2Array, colors: PackedColorArray, uvs: PackedVector2Array = PackedVector2Array(), bones: PackedInt32Array = PackedInt32Array(), weights: PackedFloat32Array = PackedFloat32Array(), texture: RID = RID(), count: int = -1)
void | canvas_item_attach_skeleton(item: RID, skeleton: RID)
void | canvas_item_clear(item: RID)
RID | canvas_item_create()
Variant | canvas_item_get_instance_shader_parameter(instance: RID, parameter: StringName) const
Variant | canvas_item_get_instance_shader_parameter_default_value(instance: RID, parameter: StringName) const
Array[Dictionary] | canvas_item_get_instance_shader_parameter_list(instance: RID) const
void | canvas_item_reset_physics_interpolation(item: RID)
void | canvas_item_set_canvas_group_mode(item: RID, mode: CanvasGroupMode, clear_margin: float = 5.0, fit_empty: bool = false, fit_margin: float = 0.0, blur_mipmaps: bool = false)
void | canvas_item_set_clip(item: RID, clip: bool)
void | canvas_item_set_copy_to_backbuffer(item: RID, enabled: bool, rect: Rect2)
void | canvas_item_set_custom_rect(item: RID, use_custom_rect: bool, rect: Rect2 = Rect2(0, 0, 0, 0))
void | canvas_item_set_default_texture_filter(item: RID, filter: CanvasItemTextureFilter)
void | canvas_item_set_default_texture_repeat(item: RID, repeat: CanvasItemTextureRepeat)
void | canvas_item_set_distance_field_mode(item: RID, enabled: bool)
void | canvas_item_set_draw_behind_parent(item: RID, enabled: bool)
void | canvas_item_set_draw_index(item: RID, index: int)
void | canvas_item_set_instance_shader_parameter(instance: RID, parameter: StringName, value: Variant)
void | canvas_item_set_interpolated(item: RID, interpolated: bool)
void | canvas_item_set_light_mask(item: RID, mask: int)
void | canvas_item_set_material(item: RID, material: RID)
void | canvas_item_set_modulate(item: RID, color: Color)
void | canvas_item_set_parent(item: RID, parent: RID)
void | canvas_item_set_self_modulate(item: RID, color: Color)
void | canvas_item_set_sort_children_by_y(item: RID, enabled: bool)
void | canvas_item_set_transform(item: RID, transform: Transform2D)
void | canvas_item_set_use_parent_material(item: RID, enabled: bool)
void | canvas_item_set_visibility_layer(item: RID, visibility_layer: int)
void | canvas_item_set_visibility_notifier(item: RID, enable: bool, area: Rect2, enter_callable: Callable, exit_callable: Callable)
void | canvas_item_set_visible(item: RID, visible: bool)
void | canvas_item_set_z_as_relative_to_parent(item: RID, enabled: bool)
void | canvas_item_set_z_index(item: RID, z_index: int)
void | canvas_item_transform_physics_interpolation(item: RID, transform: Transform2D)
void | canvas_light_attach_to_canvas(light: RID, canvas: RID)
RID | canvas_light_create()
void | canvas_light_occluder_attach_to_canvas(occluder: RID, canvas: RID)
RID | canvas_light_occluder_create()
void | canvas_light_occluder_reset_physics_interpolation(occluder: RID)
void | canvas_light_occluder_set_as_sdf_collision(occluder: RID, enable: bool)
void | canvas_light_occluder_set_enabled(occluder: RID, enabled: bool)
void | canvas_light_occluder_set_interpolated(occluder: RID, interpolated: bool)
void | canvas_light_occluder_set_light_mask(occluder: RID, mask: int)
void | canvas_light_occluder_set_polygon(occluder: RID, polygon: RID)
void | canvas_light_occluder_set_transform(occluder: RID, transform: Transform2D)
void | canvas_light_occluder_transform_physics_interpolation(occluder: RID, transform: Transform2D)
void | canvas_light_reset_physics_interpolation(light: RID)
void | canvas_light_set_blend_mode(light: RID, mode: CanvasLightBlendMode)
void | canvas_light_set_color(light: RID, color: Color)
void | canvas_light_set_enabled(light: RID, enabled: bool)
void | canvas_light_set_energy(light: RID, energy: float)
void | canvas_light_set_height(light: RID, height: float)
void | canvas_light_set_interpolated(light: RID, interpolated: bool)
void | canvas_light_set_item_cull_mask(light: RID, mask: int)
void | canvas_light_set_item_shadow_cull_mask(light: RID, mask: int)
void | canvas_light_set_layer_range(light: RID, min_layer: int, max_layer: int)
void | canvas_light_set_mode(light: RID, mode: CanvasLightMode)
void | canvas_light_set_shadow_color(light: RID, color: Color)
void | canvas_light_set_shadow_enabled(light: RID, enabled: bool)
void | canvas_light_set_shadow_filter(light: RID, filter: CanvasLightShadowFilter)
void | canvas_light_set_shadow_smooth(light: RID, smooth: float)
void | canvas_light_set_texture(light: RID, texture: RID)
void | canvas_light_set_texture_offset(light: RID, offset: Vector2)
void | canvas_light_set_texture_scale(light: RID, scale: float)
void | canvas_light_set_transform(light: RID, transform: Transform2D)
void | canvas_light_set_z_range(light: RID, min_z: int, max_z: int)
void | canvas_light_transform_physics_interpolation(light: RID, transform: Transform2D)
RID | canvas_occluder_polygon_create()
void | canvas_occluder_polygon_set_cull_mode(occluder_polygon: RID, mode: CanvasOccluderPolygonCullMode)
void | canvas_occluder_polygon_set_shape(occluder_polygon: RID, shape: PackedVector2Array, closed: bool)
void | canvas_set_disable_scale(disable: bool)
void | canvas_set_item_mirroring(canvas: RID, item: RID, mirroring: Vector2)
void | canvas_set_item_repeat(item: RID, repeat_size: Vector2, repeat_times: int)
void | canvas_set_modulate(canvas: RID, color: Color)
void | canvas_set_shadow_texture_size(size: int)
RID | canvas_texture_create()
void | canvas_texture_set_channel(canvas_texture: RID, channel: CanvasTextureChannel, texture: RID)
void | canvas_texture_set_shading_parameters(canvas_texture: RID, base_color: Color, shininess: float)
void | canvas_texture_set_texture_filter(canvas_texture: RID, filter: CanvasItemTextureFilter)
void | canvas_texture_set_texture_repeat(canvas_texture: RID, repeat: CanvasItemTextureRepeat)
RID | compositor_create()
RID | compositor_effect_create()
void | compositor_effect_set_callback(effect: RID, callback_type: CompositorEffectCallbackType, callback: Callable)
void | compositor_effect_set_enabled(effect: RID, enabled: bool)
void | compositor_effect_set_flag(effect: RID, flag: CompositorEffectFlags, set: bool)
void | compositor_set_compositor_effects(compositor: RID, effects: Array[RID])
RenderingDevice | create_local_rendering_device() const
Rect2 | debug_canvas_item_get_rect(item: RID)
RID | decal_create()
void | decal_set_albedo_mix(decal: RID, albedo_mix: float)
void | decal_set_cull_mask(decal: RID, mask: int)
void | decal_set_distance_fade(decal: RID, enabled: bool, begin: float, length: float)
void | decal_set_emission_energy(decal: RID, energy: float)
void | decal_set_fade(decal: RID, above: float, below: float)
void | decal_set_modulate(decal: RID, color: Color)
void | decal_set_normal_fade(decal: RID, fade: float)
void | decal_set_size(decal: RID, size: Vector3)
void | decal_set_texture(decal: RID, type: DecalTexture, texture: RID)
void | decals_set_filter(filter: DecalFilter)
RID | directional_light_create()
void | directional_shadow_atlas_set_size(size: int, is_16bits: bool)
void | directional_soft_shadow_filter_set_quality(quality: ShadowQuality)
Image | environment_bake_panorama(environment: RID, bake_irradiance: bool, size: Vector2i)
RID | environment_create()
void | environment_glow_set_use_bicubic_upscale(enable: bool)
void | environment_set_adjustment(env: RID, enable: bool, brightness: float, contrast: float, saturation: float, use_1d_color_correction: bool, color_correction: RID)
void | environment_set_ambient_light(env: RID, color: Color, ambient: EnvironmentAmbientSource = 0, energy: float = 1.0, sky_contribution: float = 0.0, reflection_source: EnvironmentReflectionSource = 0)
void | environment_set_background(env: RID, bg: EnvironmentBG)
void | environment_set_bg_color(env: RID, color: Color)
void | environment_set_bg_energy(env: RID, multiplier: float, exposure_value: float)
void | environment_set_camera_id(env: RID, id: int)
void | environment_set_canvas_max_layer(env: RID, max_layer: int)
void | environment_set_fog(env: RID, enable: bool, light_color: Color, light_energy: float, sun_scatter: float, density: float, height: float, height_density: float, aerial_perspective: float, sky_affect: float, fog_mode: EnvironmentFogMode = 0)
void | environment_set_fog_depth(env: RID, curve: float, begin: float, end: float)
void | environment_set_glow(env: RID, enable: bool, levels: PackedFloat32Array, intensity: float, strength: float, mix: float, bloom_threshold: float, blend_mode: EnvironmentGlowBlendMode, hdr_bleed_threshold: float, hdr_bleed_scale: float, hdr_luminance_cap: float, glow_map_strength: float, glow_map: RID)
void | environment_set_sdfgi(env: RID, enable: bool, cascades: int, min_cell_size: float, y_scale: EnvironmentSDFGIYScale, use_occlusion: bool, bounce_feedback: float, read_sky: bool, energy: float, normal_bias: float, probe_bias: float)
void | environment_set_sdfgi_frames_to_converge(frames: EnvironmentSDFGIFramesToConverge)
void | environment_set_sdfgi_frames_to_update_light(frames: EnvironmentSDFGIFramesToUpdateLight)
void | environment_set_sdfgi_ray_count(ray_count: EnvironmentSDFGIRayCount)
void | environment_set_sky(env: RID, sky: RID)
void | environment_set_sky_custom_fov(env: RID, scale: float)
void | environment_set_sky_orientation(env: RID, orientation: Basis)
void | environment_set_ssao(env: RID, enable: bool, radius: float, intensity: float, power: float, detail: float, horizon: float, sharpness: float, light_affect: float, ao_channel_affect: float)
void | environment_set_ssao_quality(quality: EnvironmentSSAOQuality, half_size: bool, adaptive_target: float, blur_passes: int, fadeout_from: float, fadeout_to: float)
void | environment_set_ssil_quality(quality: EnvironmentSSILQuality, half_size: bool, adaptive_target: float, blur_passes: int, fadeout_from: float, fadeout_to: float)
void | environment_set_ssr(env: RID, enable: bool, max_steps: int, fade_in: float, fade_out: float, depth_tolerance: float)
void | environment_set_ssr_half_size(half_size: bool)
void | environment_set_ssr_roughness_quality(quality: EnvironmentSSRRoughnessQuality)
void | environment_set_tonemap(env: RID, tone_mapper: EnvironmentToneMapper, exposure: float, white: float)
void | environment_set_tonemap_agx_contrast(env: RID, agx_contrast: float)
void | environment_set_volumetric_fog(env: RID, enable: bool, density: float, albedo: Color, emission: Color, emission_energy: float, anisotropy: float, length: float, detail_spread: float, gi_inject: float, temporal_reprojection: bool, temporal_reprojection_amount: float, ambient_inject: float, sky_affect: float)
void | environment_set_volumetric_fog_filter_active(active: bool)
void | environment_set_volumetric_fog_volume_size(size: int, depth: int)
RID | fog_volume_create()
void | fog_volume_set_material(fog_volume: RID, material: RID)
void | fog_volume_set_shape(fog_volume: RID, shape: FogVolumeShape)
void | fog_volume_set_size(fog_volume: RID, size: Vector3)
void | force_draw(swap_buffers: bool = true, frame_step: float = 0.0)
void | force_sync()
void | free_rid(rid: RID)
String | get_current_rendering_driver_name() const
String | get_current_rendering_method() const
Color | get_default_clear_color()
float | get_frame_setup_time_cpu() const
RenderingDevice | get_rendering_device() const
int | get_rendering_info(info: RenderingInfo)
Array[Dictionary] | get_shader_parameter_list(shader: RID) const
RID | get_test_cube()
RID | get_test_texture()
String | get_video_adapter_api_version() const
String | get_video_adapter_name() const
DeviceType | get_video_adapter_type() const
String | get_video_adapter_vendor() const
RID | get_white_texture()
void | gi_set_use_half_resolution(half_resolution: bool)
void | global_shader_parameter_add(name: StringName, type: GlobalShaderParameterType, default_value: Variant)
Variant | global_shader_parameter_get(name: StringName) const
Array[StringName] | global_shader_parameter_get_list() const
GlobalShaderParameterType | global_shader_parameter_get_type(name: StringName) const
void | global_shader_parameter_remove(name: StringName)
void | global_shader_parameter_set(name: StringName, value: Variant)
void | global_shader_parameter_set_override(name: StringName, value: Variant)
bool | has_changed() const
bool | has_feature(feature: Features) const
bool | has_os_feature(feature: String) const
void | instance_attach_object_instance_id(instance: RID, id: int)
void | instance_attach_skeleton(instance: RID, skeleton: RID)
RID | instance_create()
RID | instance_create2(base: RID, scenario: RID)
Variant | instance_geometry_get_shader_parameter(instance: RID, parameter: StringName) const
Variant | instance_geometry_get_shader_parameter_default_value(instance: RID, parameter: StringName) const
Array[Dictionary] | instance_geometry_get_shader_parameter_list(instance: RID) const
void | instance_geometry_set_cast_shadows_setting(instance: RID, shadow_casting_setting: ShadowCastingSetting)
void | instance_geometry_set_flag(instance: RID, flag: InstanceFlags, enabled: bool)
void | instance_geometry_set_lightmap(instance: RID, lightmap: RID, lightmap_uv_scale: Rect2, lightmap_slice: int)
void | instance_geometry_set_lod_bias(instance: RID, lod_bias: float)
void | instance_geometry_set_material_overlay(instance: RID, material: RID)
void | instance_geometry_set_material_override(instance: RID, material: RID)
void | instance_geometry_set_shader_parameter(instance: RID, parameter: StringName, value: Variant)
void | instance_geometry_set_transparency(instance: RID, transparency: float)
void | instance_geometry_set_visibility_range(instance: RID, min: float, max: float, min_margin: float, max_margin: float, fade_mode: VisibilityRangeFadeMode)
void | instance_set_base(instance: RID, base: RID)
void | instance_set_blend_shape_weight(instance: RID, shape: int, weight: float)
void | instance_set_custom_aabb(instance: RID, aabb: AABB)
void | instance_set_extra_visibility_margin(instance: RID, margin: float)
void | instance_set_ignore_culling(instance: RID, enabled: bool)
void | instance_set_layer_mask(instance: RID, mask: int)
void | instance_set_pivot_data(instance: RID, sorting_offset: float, use_aabb_center: bool)
void | instance_set_scenario(instance: RID, scenario: RID)
void | instance_set_surface_override_material(instance: RID, surface: int, material: RID)
void | instance_set_transform(instance: RID, transform: Transform3D)
void | instance_set_visibility_parent(instance: RID, parent: RID)
void | instance_set_visible(instance: RID, visible: bool)
void | instance_teleport(instance: RID)
PackedInt64Array | instances_cull_aabb(aabb: AABB, scenario: RID = RID()) const
PackedInt64Array | instances_cull_convex(convex: Array[Plane], scenario: RID = RID()) const
PackedInt64Array | instances_cull_ray(from: Vector3, to: Vector3, scenario: RID = RID()) const
bool | is_on_render_thread()
void | light_area_set_normalize_energy(light: RID, enable: bool)
void | light_area_set_size(light: RID, size: Vector2)
void | light_directional_set_blend_splits(light: RID, enable: bool)
void | light_directional_set_shadow_mode(light: RID, mode: LightDirectionalShadowMode)
void | light_directional_set_sky_mode(light: RID, mode: LightDirectionalSkyMode)
void | light_omni_set_shadow_mode(light: RID, mode: LightOmniShadowMode)
void | light_projectors_set_filter(filter: LightProjectorFilter)
void | light_set_bake_mode(light: RID, bake_mode: LightBakeMode)
void | light_set_color(light: RID, color: Color)
void | light_set_cull_mask(light: RID, mask: int)
void | light_set_distance_fade(decal: RID, enabled: bool, begin: float, shadow: float, length: float)
void | light_set_max_sdfgi_cascade(light: RID, cascade: int)
void | light_set_negative(light: RID, enable: bool)
void | light_set_param(light: RID, param: LightParam, value: float)
void | light_set_projector(light: RID, texture: RID)
void | light_set_reverse_cull_face_mode(light: RID, enabled: bool)
void | light_set_shadow(light: RID, enabled: bool)
void | light_set_shadow_caster_mask(light: RID, mask: int)
RID | lightmap_create()
PackedInt32Array | lightmap_get_probe_capture_bsp_tree(lightmap: RID) const
PackedVector3Array | lightmap_get_probe_capture_points(lightmap: RID) const
PackedColorArray | lightmap_get_probe_capture_sh(lightmap: RID) const
PackedInt32Array | lightmap_get_probe_capture_tetrahedra(lightmap: RID) const
void | lightmap_set_baked_exposure_normalization(lightmap: RID, baked_exposure: float)
void | lightmap_set_probe_bounds(lightmap: RID, bounds: AABB)
void | lightmap_set_probe_capture_data(lightmap: RID, points: PackedVector3Array, point_sh: PackedColorArray, tetrahedra: PackedInt32Array, bsp_tree: PackedInt32Array)
void | lightmap_set_probe_capture_update_speed(speed: float)
void | lightmap_set_probe_interior(lightmap: RID, interior: bool)
void | lightmap_set_textures(lightmap: RID, light: RID, uses_sh: bool)
void | lightmaps_set_bicubic_filter(enable: bool)
RID | make_sphere_mesh(latitudes: int, longitudes: int, radius: float)
RID | material_create()
Variant | material_get_param(material: RID, parameter: StringName) const
void | material_set_next_pass(material: RID, next_material: RID)
void | material_set_param(material: RID, parameter: StringName, value: Variant)
void | material_set_render_priority(material: RID, priority: int)
void | material_set_shader(shader_material: RID, shader: RID)
void | material_set_use_debanding(enable: bool)
void | mesh_add_surface(mesh: RID, surface: Dictionary)
void | mesh_add_surface_from_arrays(mesh: RID, primitive: PrimitiveType, arrays: Array, blend_shapes: Array = [], lods: Dictionary = {}, compress_format: BitField[ArrayFormat] = 0)
void | mesh_clear(mesh: RID)
RID | mesh_create()
RID | mesh_create_from_surfaces(surfaces: Array[Dictionary], blend_shape_count: int = 0)
int | mesh_get_blend_shape_count(mesh: RID) const
BlendShapeMode | mesh_get_blend_shape_mode(mesh: RID) const
AABB | mesh_get_custom_aabb(mesh: RID) const
Dictionary | mesh_get_surface(mesh: RID, surface: int)
int | mesh_get_surface_count(mesh: RID) const
void | mesh_set_blend_shape_mode(mesh: RID, mode: BlendShapeMode)
void | mesh_set_custom_aabb(mesh: RID, aabb: AABB)
void | mesh_set_shadow_mesh(mesh: RID, shadow_mesh: RID)
Array | mesh_surface_get_arrays(mesh: RID, surface: int) const
Array[Array] | mesh_surface_get_blend_shape_arrays(mesh: RID, surface: int) const
int | mesh_surface_get_format_attribute_stride(format: BitField[ArrayFormat], vertex_count: int) const
int | mesh_surface_get_format_index_stride(format: BitField[ArrayFormat], vertex_count: int) const
int | mesh_surface_get_format_normal_tangent_stride(format: BitField[ArrayFormat], vertex_count: int) const
int | mesh_surface_get_format_offset(format: BitField[ArrayFormat], vertex_count: int, array_index: int) const
int | mesh_surface_get_format_skin_stride(format: BitField[ArrayFormat], vertex_count: int) const
int | mesh_surface_get_format_vertex_stride(format: BitField[ArrayFormat], vertex_count: int) const
RID | mesh_surface_get_material(mesh: RID, surface: int) const
void | mesh_surface_remove(mesh: RID, surface: int)
void | mesh_surface_set_material(mesh: RID, surface: int, material: RID)
void | mesh_surface_update_attribute_region(mesh: RID, surface: int, offset: int, data: PackedByteArray)
void | mesh_surface_update_index_region(mesh: RID, surface: int, offset: int, data: PackedByteArray)
void | mesh_surface_update_skin_region(mesh: RID, surface: int, offset: int, data: PackedByteArray)
void | mesh_surface_update_vertex_region(mesh: RID, surface: int, offset: int, data: PackedByteArray)
void | multimesh_allocate_data(multimesh: RID, instances: int, transform_format: MultimeshTransformFormat, color_format: bool = false, custom_data_format: bool = false, use_indirect: bool = false)
RID | multimesh_create()
AABB | multimesh_get_aabb(multimesh: RID) const
PackedFloat32Array | multimesh_get_buffer(multimesh: RID) const
RID | multimesh_get_buffer_rd_rid(multimesh: RID) const
RID | multimesh_get_command_buffer_rd_rid(multimesh: RID) const
AABB | multimesh_get_custom_aabb(multimesh: RID) const
int | multimesh_get_instance_count(multimesh: RID) const
RID | multimesh_get_mesh(multimesh: RID) const
int | multimesh_get_visible_instances(multimesh: RID) const
Color | multimesh_instance_get_color(multimesh: RID, index: int) const
Color | multimesh_instance_get_custom_data(multimesh: RID, index: int) const
Transform3D | multimesh_instance_get_transform(multimesh: RID, index: int) const
Transform2D | multimesh_instance_get_transform_2d(multimesh: RID, index: int) const
void | multimesh_instance_reset_physics_interpolation(multimesh: RID, index: int)
void | multimesh_instance_set_color(multimesh: RID, index: int, color: Color)
void | multimesh_instance_set_custom_data(multimesh: RID, index: int, custom_data: Color)
void | multimesh_instance_set_transform(multimesh: RID, index: int, transform: Transform3D)
void | multimesh_instance_set_transform_2d(multimesh: RID, index: int, transform: Transform2D)
void | multimesh_instances_reset_physics_interpolation(multimesh: RID)
void | multimesh_set_buffer(multimesh: RID, buffer: PackedFloat32Array)
void | multimesh_set_buffer_interpolated(multimesh: RID, buffer: PackedFloat32Array, buffer_previous: PackedFloat32Array)
void | multimesh_set_custom_aabb(multimesh: RID, aabb: AABB)
void | multimesh_set_mesh(multimesh: RID, mesh: RID)
void | multimesh_set_physics_interpolated(multimesh: RID, interpolated: bool)
void | multimesh_set_physics_interpolation_quality(multimesh: RID, quality: MultimeshPhysicsInterpolationQuality)
void | multimesh_set_visible_instances(multimesh: RID, visible: int)
RID | occluder_create()
void | occluder_set_mesh(occluder: RID, vertices: PackedVector3Array, indices: PackedInt32Array)
RID | omni_light_create()
RID | particles_collision_create()
void | particles_collision_height_field_update(particles_collision: RID)
void | particles_collision_set_attractor_attenuation(particles_collision: RID, curve: float)
void | particles_collision_set_attractor_directionality(particles_collision: RID, amount: float)
void | particles_collision_set_attractor_strength(particles_collision: RID, strength: float)
void | particles_collision_set_box_extents(particles_collision: RID, extents: Vector3)
void | particles_collision_set_collision_type(particles_collision: RID, type: ParticlesCollisionType)
void | particles_collision_set_cull_mask(particles_collision: RID, mask: int)
void | particles_collision_set_field_texture(particles_collision: RID, texture: RID)
void | particles_collision_set_height_field_mask(particles_collision: RID, mask: int)
void | particles_collision_set_height_field_resolution(particles_collision: RID, resolution: ParticlesCollisionHeightfieldResolution)
void | particles_collision_set_sphere_radius(particles_collision: RID, radius: float)
RID | particles_create()
void | particles_emit(particles: RID, transform: Transform3D, velocity: Vector3, color: Color, custom: Color, emit_flags: int)
AABB | particles_get_current_aabb(particles: RID)
bool | particles_get_emitting(particles: RID)
bool | particles_is_inactive(particles: RID)
void | particles_request_process(particles: RID)
void | particles_request_process_time(particles: RID, process_time: float, process_time_residual: float = 0.0)
void | particles_restart(particles: RID)
void | particles_set_amount(particles: RID, amount: int)
void | particles_set_amount_ratio(particles: RID, ratio: float)
void | particles_set_collision_base_size(particles: RID, size: float)
void | particles_set_custom_aabb(particles: RID, aabb: AABB)
void | particles_set_draw_order(particles: RID, order: ParticlesDrawOrder)
void | particles_set_draw_pass_mesh(particles: RID, pass: int, mesh: RID)
void | particles_set_draw_passes(particles: RID, count: int)
void | particles_set_emission_transform(particles: RID, transform: Transform3D)
void | particles_set_emitter_velocity(particles: RID, velocity: Vector3)
void | particles_set_emitting(particles: RID, emitting: bool)
void | particles_set_explosiveness_ratio(particles: RID, ratio: float)
void | particles_set_fixed_fps(particles: RID, fps: int)
void | particles_set_fractional_delta(particles: RID, enable: bool)
void | particles_set_interp_to_end(particles: RID, factor: float)
void | particles_set_interpolate(particles: RID, enable: bool)
void | particles_set_lifetime(particles: RID, lifetime: float)
void | particles_set_mode(particles: RID, mode: ParticlesMode)
void | particles_set_one_shot(particles: RID, one_shot: bool)
void | particles_set_pre_process_time(particles: RID, time: float)
void | particles_set_process_material(particles: RID, material: RID)
void | particles_set_randomness_ratio(particles: RID, ratio: float)
void | particles_set_speed_scale(particles: RID, scale: float)
void | particles_set_subemitter(particles: RID, subemitter_particles: RID)
void | particles_set_trail_bind_poses(particles: RID, bind_poses: Array[Transform3D])
void | particles_set_trails(particles: RID, enable: bool, length_sec: float)
void | particles_set_transform_align(particles: RID, align: ParticlesTransformAlign)
void | particles_set_transform_align_axis(particles: RID, rotation_axis: ParticlesTransformAlignAxis)
void | particles_set_transform_align_channel_filter(particles: RID, channel_filter: ParticlesTransformAlignCustomSrc)
void | particles_set_use_local_coordinates(particles: RID, enable: bool)
void | positional_soft_shadow_filter_set_quality(quality: ShadowQuality)
RID | reflection_probe_create()
void | reflection_probe_set_ambient_color(probe: RID, color: Color)
void | reflection_probe_set_ambient_energy(probe: RID, energy: float)
void | reflection_probe_set_ambient_mode(probe: RID, mode: ReflectionProbeAmbientMode)
void | reflection_probe_set_as_interior(probe: RID, enable: bool)
void | reflection_probe_set_blend_distance(probe: RID, blend_distance: float)
void | reflection_probe_set_cull_mask(probe: RID, layers: int)
void | reflection_probe_set_enable_box_projection(probe: RID, enable: bool)
void | reflection_probe_set_enable_shadows(probe: RID, enable: bool)
void | reflection_probe_set_intensity(probe: RID, intensity: float)
void | reflection_probe_set_max_distance(probe: RID, distance: float)
void | reflection_probe_set_mesh_lod_threshold(probe: RID, pixels: float)
void | reflection_probe_set_origin_offset(probe: RID, offset: Vector3)
void | reflection_probe_set_reflection_mask(probe: RID, layers: int)
void | reflection_probe_set_resolution(probe: RID, resolution: int)
void | reflection_probe_set_size(probe: RID, size: Vector3)
void | reflection_probe_set_update_mode(probe: RID, mode: ReflectionProbeUpdateMode)
void | request_frame_drawn_callback(callable: Callable)
RID | scenario_create()
void | scenario_set_camera_attributes(scenario: RID, effects: RID)
void | scenario_set_compositor(scenario: RID, compositor: RID)
void | scenario_set_environment(scenario: RID, environment: RID)
void | scenario_set_fallback_environment(scenario: RID, environment: RID)
void | screen_space_roughness_limiter_set_active(enable: bool, amount: float, limit: float)
void | set_boot_image(image: Image, color: Color, scale: bool, use_filter: bool = true)
void | set_boot_image_with_stretch(image: Image, color: Color, stretch_mode: SplashStretchMode, use_filter: bool = true)
void | set_debug_generate_wireframes(generate: bool)
void | set_default_clear_color(color: Color)
RID | shader_create()
String | shader_get_code(shader: RID) const
RID | shader_get_default_texture_parameter(shader: RID, name: StringName, index: int = 0) const
Variant | shader_get_parameter_default(shader: RID, name: StringName) const
void | shader_set_code(shader: RID, code: String)
void | shader_set_default_texture_parameter(shader: RID, name: StringName, texture: RID, index: int = 0)
void | shader_set_path_hint(shader: RID, path: String)
void | skeleton_allocate_data(skeleton: RID, bones: int, is_2d_skeleton: bool = false)
Transform3D | skeleton_bone_get_transform(skeleton: RID, bone: int) const
Transform2D | skeleton_bone_get_transform_2d(skeleton: RID, bone: int) const
void | skeleton_bone_set_transform(skeleton: RID, bone: int, transform: Transform3D)
void | skeleton_bone_set_transform_2d(skeleton: RID, bone: int, transform: Transform2D)
RID | skeleton_create()
int | skeleton_get_bone_count(skeleton: RID) const
void | skeleton_set_base_transform_2d(skeleton: RID, base_transform: Transform2D)
Image | sky_bake_panorama(sky: RID, energy: float, bake_irradiance: bool, size: Vector2i)
RID | sky_create()
void | sky_set_material(sky: RID, material: RID)
void | sky_set_mode(sky: RID, mode: SkyMode)
void | sky_set_radiance_size(sky: RID, radiance_size: int)
RID | spot_light_create()
void | sub_surface_scattering_set_quality(quality: SubSurfaceScatteringQuality)
void | sub_surface_scattering_set_scale(scale: float, depth_scale: float)
RID | texture_2d_create(image: Image)
Image | texture_2d_get(texture: RID) const
Image | texture_2d_layer_get(texture: RID, layer: int) const
RID | texture_2d_layered_create(layers: Array[Image], layered_type: TextureLayeredType)
RID | texture_2d_layered_placeholder_create(layered_type: TextureLayeredType)
RID | texture_2d_placeholder_create()
void | texture_2d_update(texture: RID, image: Image, layer: int)
RID | texture_3d_create(format: Format, width: int, height: int, depth: int, mipmaps: bool, data: Array[Image])
Array[Image] | texture_3d_get(texture: RID) const
RID | texture_3d_placeholder_create()
void | texture_3d_update(texture: RID, data: Array[Image])
RID | texture_create_from_native_handle(type: TextureType, format: Format, native_handle: int, width: int, height: int, depth: int, layers: int = 1, layered_type: TextureLayeredType = 0)
void | texture_drawable_blit_rect(textures: Array[RID], rect: Rect2i, material: RID, modulate: Color, source_textures: Array[RID], to_mipmap: int = 0)
RID | texture_drawable_create(width: int, height: int, format: TextureDrawableFormat, color: Color = Color(1, 1, 1, 1), with_mipmaps: bool = false)
void | texture_drawable_generate_mipmaps(texture: RID)
RID | texture_drawable_get_default_material() const
Format | texture_get_format(texture: RID) const
int | texture_get_native_handle(texture: RID, srgb: bool = false) const
String | texture_get_path(texture: RID) const
RID | texture_get_rd_texture(texture: RID, srgb: bool = false) const
RID | texture_proxy_create(base: RID)
void | texture_proxy_update(texture: RID, proxy_to: RID)
RID | texture_rd_create(rd_texture: RID, layer_type: TextureLayeredType = 0)
void | texture_replace(texture: RID, by_texture: RID)
void | texture_set_force_redraw_if_visible(texture: RID, enable: bool)
void | texture_set_path(texture: RID, path: String)
void | texture_set_size_override(texture: RID, width: int, height: int)
void | viewport_attach_camera(viewport: RID, camera: RID)
void | viewport_attach_canvas(viewport: RID, canvas: RID)
void | viewport_attach_to_screen(viewport: RID, rect: Rect2 = Rect2(0, 0, 0, 0), screen: int = 0)
RID | viewport_create()
float | viewport_get_measured_render_time_cpu(viewport: RID) const
float | viewport_get_measured_render_time_gpu(viewport: RID) const
int | viewport_get_render_info(viewport: RID, type: ViewportRenderInfoType, info: ViewportRenderInfo)
RID | viewport_get_render_target(viewport: RID) const
RID | viewport_get_texture(viewport: RID) const
ViewportUpdateMode | viewport_get_update_mode(viewport: RID) const
void | viewport_remove_canvas(viewport: RID, canvas: RID)
void | viewport_set_active(viewport: RID, active: bool)
void | viewport_set_anisotropic_filtering_level(viewport: RID, anisotropic_filtering_level: ViewportAnisotropicFiltering)
void | viewport_set_canvas_cull_mask(viewport: RID, canvas_cull_mask: int)
void | viewport_set_canvas_stacking(viewport: RID, canvas: RID, layer: int, sublayer: int)
void | viewport_set_canvas_transform(viewport: RID, canvas: RID, offset: Transform2D)
void | viewport_set_clear_mode(viewport: RID, clear_mode: ViewportClearMode)
void | viewport_set_debug_draw(viewport: RID, draw: ViewportDebugDraw)
void | viewport_set_default_canvas_item_texture_filter(viewport: RID, filter: CanvasItemTextureFilter)
void | viewport_set_default_canvas_item_texture_repeat(viewport: RID, repeat: CanvasItemTextureRepeat)
void | viewport_set_disable_2d(viewport: RID, disable: bool)
void | viewport_set_disable_3d(viewport: RID, disable: bool)
void | viewport_set_environment_mode(viewport: RID, mode: ViewportEnvironmentMode)
void | viewport_set_fsr_sharpness(viewport: RID, sharpness: float)
void | viewport_set_global_canvas_transform(viewport: RID, transform: Transform2D)
void | viewport_set_measure_render_time(viewport: RID, enable: bool)
void | viewport_set_msaa_2d(viewport: RID, msaa: ViewportMSAA)
void | viewport_set_msaa_3d(viewport: RID, msaa: ViewportMSAA)
void | viewport_set_occlusion_culling_build_quality(quality: ViewportOcclusionCullingBuildQuality)
void | viewport_set_occlusion_rays_per_thread(rays_per_thread: int)
void | viewport_set_parent_viewport(viewport: RID, parent_viewport: RID)
void | viewport_set_positional_shadow_atlas_quadrant_subdivision(viewport: RID, quadrant: int, subdivision: int)
void | viewport_set_positional_shadow_atlas_size(viewport: RID, size: int, use_16_bits: bool = false)
void | viewport_set_render_direct_to_screen(viewport: RID, enabled: bool)
void | viewport_set_scaling_3d_mode(viewport: RID, scaling_3d_mode: ViewportScaling3DMode)
void | viewport_set_scaling_3d_scale(viewport: RID, scale: float)
void | viewport_set_scenario(viewport: RID, scenario: RID)
void | viewport_set_screen_space_aa(viewport: RID, mode: ViewportScreenSpaceAA)
void | viewport_set_sdf_oversize_and_scale(viewport: RID, oversize: ViewportSDFOversize, scale: ViewportSDFScale)
void | viewport_set_size(viewport: RID, width: int, height: int, view_count: int = 1)
void | viewport_set_snap_2d_transforms_to_pixel(viewport: RID, enabled: bool)
void | viewport_set_snap_2d_vertices_to_pixel(viewport: RID, enabled: bool)
void | viewport_set_texture_mipmap_bias(viewport: RID, mipmap_bias: float)
void | viewport_set_transparent_background(viewport: RID, enabled: bool)
void | viewport_set_update_mode(viewport: RID, update_mode: ViewportUpdateMode)
void | viewport_set_use_debanding(viewport: RID, enable: bool)
void | viewport_set_use_hdr_2d(viewport: RID, enabled: bool)
void | viewport_set_use_occlusion_culling(viewport: RID, enable: bool)
void | viewport_set_use_taa(viewport: RID, enable: bool)
void | viewport_set_use_xr(viewport: RID, use_xr: bool)
void | viewport_set_vrs_mode(viewport: RID, mode: ViewportVRSMode)
void | viewport_set_vrs_texture(viewport: RID, texture: RID)
void | viewport_set_vrs_update_mode(viewport: RID, mode: ViewportVRSUpdateMode)
RID | visibility_notifier_create()
void | visibility_notifier_set_aabb(notifier: RID, aabb: AABB)
void | visibility_notifier_set_callbacks(notifier: RID, enter_callable: Callable, exit_callable: Callable)
void | voxel_gi_allocate_data(voxel_gi: RID, to_cell_xform: Transform3D, aabb: AABB, octree_size: Vector3i, octree_cells: PackedByteArray, data_cells: PackedByteArray, distance_field: PackedByteArray, level_counts: PackedInt32Array)
RID | voxel_gi_create()
PackedByteArray | voxel_gi_get_data_cells(voxel_gi: RID) const
PackedByteArray | voxel_gi_get_distance_field(voxel_gi: RID) const
PackedInt32Array | voxel_gi_get_level_counts(voxel_gi: RID) const
PackedByteArray | voxel_gi_get_octree_cells(voxel_gi: RID) const
Vector3i | voxel_gi_get_octree_size(voxel_gi: RID) const
Transform3D | voxel_gi_get_to_cell_xform(voxel_gi: RID) const
void | voxel_gi_set_baked_exposure_normalization(voxel_gi: RID, baked_exposure: float)
void | voxel_gi_set_bias(voxel_gi: RID, bias: float)
void | voxel_gi_set_dynamic_range(voxel_gi: RID, range: float)
void | voxel_gi_set_energy(voxel_gi: RID, energy: float)
void | voxel_gi_set_interior(voxel_gi: RID, enable: bool)
void | voxel_gi_set_normal_bias(voxel_gi: RID, bias: float)
void | voxel_gi_set_propagation(voxel_gi: RID, amount: float)
void | voxel_gi_set_quality(quality: VoxelGIQuality)
void | voxel_gi_set_use_two_bounces(voxel_gi: RID, enable: bool)

---

## Signals

frame_post_draw() 

Emitted at the end of the frame, after the RenderingServer has finished updating all the Viewports.

---

frame_pre_draw() 

Emitted at the beginning of the frame, before the RenderingServer updates all the Viewports.

---

## Enumerations

enum TextureType
TextureType TEXTURE_TYPE_2D = 0

2D texture.

TextureType TEXTURE_TYPE_LAYERED = 1

Layered texture.

TextureType TEXTURE_TYPE_3D = 2

3D texture.

---

enum TextureLayeredType
TextureLayeredType TEXTURE_LAYERED_2D_ARRAY = 0

Array of 2-dimensional textures (see Texture2DArray).

TextureLayeredType TEXTURE_LAYERED_CUBEMAP = 1

Cubemap texture (see Cubemap).

TextureLayeredType TEXTURE_LAYERED_CUBEMAP_ARRAY = 2

Array of cubemap textures (see CubemapArray).

---

enum CubeMapLayer
CubeMapLayer CUBEMAP_LAYER_LEFT = 0

Left face of a Cubemap.

CubeMapLayer CUBEMAP_LAYER_RIGHT = 1

Right face of a Cubemap.

CubeMapLayer CUBEMAP_LAYER_BOTTOM = 2

Bottom face of a Cubemap.

CubeMapLayer CUBEMAP_LAYER_TOP = 3

Top face of a Cubemap.

CubeMapLayer CUBEMAP_LAYER_FRONT = 4

Front face of a Cubemap.

CubeMapLayer CUBEMAP_LAYER_BACK = 5

Back face of a Cubemap.

---

enum TextureDrawableFormat
TextureDrawableFormat TEXTURE_DRAWABLE_FORMAT_RGBA8 = 0

OpenGL texture format RGBA with four components, each with a bitdepth of 8.

TextureDrawableFormat TEXTURE_DRAWABLE_FORMAT_RGBA8_SRGB = 1

OpenGL texture format RGBA with four components, each with a bitdepth of 8.

When drawn to, an sRGB to linear color space conversion is performed.

TextureDrawableFormat TEXTURE_DRAWABLE_FORMAT_RGBAH = 2

OpenGL texture format GL_RGBA16F where there are four components, each a 16-bit "half-precision" floating-point value.

TextureDrawableFormat TEXTURE_DRAWABLE_FORMAT_RGBAF = 3

OpenGL texture format GL_RGBA32F where there are four components, each a 32-bit floating-point value.

---

enum ShaderMode
ShaderMode SHADER_SPATIAL = 0

Shader is a 3D shader.

ShaderMode SHADER_CANVAS_ITEM = 1

Shader is a 2D shader.

ShaderMode SHADER_PARTICLES = 2

Shader is a particle shader (can be used in both 2D and 3D).

ShaderMode SHADER_SKY = 3

Shader is a 3D sky shader.

ShaderMode SHADER_FOG = 4

Shader is a 3D fog shader.

ShaderMode SHADER_TEXTURE_BLIT = 5

Shader is a texture_blit shader.

ShaderMode SHADER_MAX = 6

Represents the size of the ShaderMode enum.

---

enum ArrayType
ArrayType ARRAY_VERTEX = 0

Array is a vertex position array.

ArrayType ARRAY_NORMAL = 1

Array is a normal array.

ArrayType ARRAY_TANGENT = 2

Array is a tangent array.

ArrayType ARRAY_COLOR = 3

Array is a vertex color array.

ArrayType ARRAY_TEX_UV = 4

Array is a UV coordinates array.

ArrayType ARRAY_TEX_UV2 = 5

Array is a UV coordinates array for the second set of UV coordinates.

ArrayType ARRAY_CUSTOM0 = 6

Array is a custom data array for the first set of custom data.

ArrayType ARRAY_CUSTOM1 = 7

Array is a custom data array for the second set of custom data.

ArrayType ARRAY_CUSTOM2 = 8

Array is a custom data array for the third set of custom data.

ArrayType ARRAY_CUSTOM3 = 9

Array is a custom data array for the fourth set of custom data.

ArrayType ARRAY_BONES = 10

Array contains bone information.

ArrayType ARRAY_WEIGHTS = 11

Array is weight information.

ArrayType ARRAY_INDEX = 12

Array is an index array.

ArrayType ARRAY_MAX = 13

Represents the size of the ArrayType enum.

---

enum ArrayCustomFormat
ArrayCustomFormat ARRAY_CUSTOM_RGBA8_UNORM = 0

Custom data array contains 8-bit-per-channel red/green/blue/alpha color data. Values are normalized, unsigned floating-point in the [0.0, 1.0] range.

ArrayCustomFormat ARRAY_CUSTOM_RGBA8_SNORM = 1

Custom data array contains 8-bit-per-channel red/green/blue/alpha color data. Values are normalized, signed floating-point in the [-1.0, 1.0] range.

ArrayCustomFormat ARRAY_CUSTOM_RG_HALF = 2

Custom data array contains 16-bit-per-channel red/green color data. Values are floating-point in half precision.

ArrayCustomFormat ARRAY_CUSTOM_RGBA_HALF = 3

Custom data array contains 16-bit-per-channel red/green/blue/alpha color data. Values are floating-point in half precision.

ArrayCustomFormat ARRAY_CUSTOM_R_FLOAT = 4

Custom data array contains 32-bit-per-channel red color data. Values are floating-point in single precision.

ArrayCustomFormat ARRAY_CUSTOM_RG_FLOAT = 5

Custom data array contains 32-bit-per-channel red/green color data. Values are floating-point in single precision.

ArrayCustomFormat ARRAY_CUSTOM_RGB_FLOAT = 6

Custom data array contains 32-bit-per-channel red/green/blue color data. Values are floating-point in single precision.

ArrayCustomFormat ARRAY_CUSTOM_RGBA_FLOAT = 7

Custom data array contains 32-bit-per-channel red/green/blue/alpha color data. Values are floating-point in single precision.

ArrayCustomFormat ARRAY_CUSTOM_MAX = 8

Represents the size of the ArrayCustomFormat enum.

---

flags ArrayFormat: 

ArrayFormat ARRAY_FORMAT_VERTEX = 1

Flag used to mark a vertex position array.

ArrayFormat ARRAY_FORMAT_NORMAL = 2

Flag used to mark a normal array.

ArrayFormat ARRAY_FORMAT_TANGENT = 4

Flag used to mark a tangent array.

ArrayFormat ARRAY_FORMAT_COLOR = 8

Flag used to mark a vertex color array.

ArrayFormat ARRAY_FORMAT_TEX_UV = 16

Flag used to mark a UV coordinates array.

ArrayFormat ARRAY_FORMAT_TEX_UV2 = 32

Flag used to mark a UV coordinates array for the second UV coordinates.

ArrayFormat ARRAY_FORMAT_CUSTOM0 = 64

Flag used to mark an array of custom per-vertex data for the first set of custom data.

ArrayFormat ARRAY_FORMAT_CUSTOM1 = 128

Flag used to mark an array of custom per-vertex data for the second set of custom data.

ArrayFormat ARRAY_FORMAT_CUSTOM2 = 256

Flag used to mark an array of custom per-vertex data for the third set of custom data.

ArrayFormat ARRAY_FORMAT_CUSTOM3 = 512

Flag used to mark an array of custom per-vertex data for the fourth set of custom data.

ArrayFormat ARRAY_FORMAT_BONES = 1024

Flag used to mark a bone information array.

ArrayFormat ARRAY_FORMAT_WEIGHTS = 2048

Flag used to mark a weights array.

ArrayFormat ARRAY_FORMAT_INDEX = 4096

Flag used to mark an index array.

ArrayFormat ARRAY_FORMAT_BLEND_SHAPE_MASK = 7

Mask of mesh channels permitted in blend shapes.

ArrayFormat ARRAY_FORMAT_CUSTOM_BASE = 13

Shift of first custom channel.

ArrayFormat ARRAY_FORMAT_CUSTOM_BITS = 3

Number of format bits per custom channel. See ArrayCustomFormat.

ArrayFormat ARRAY_FORMAT_CUSTOM0_SHIFT = 13

Amount to shift ArrayCustomFormat for custom channel index 0.

ArrayFormat ARRAY_FORMAT_CUSTOM1_SHIFT = 16

Amount to shift ArrayCustomFormat for custom channel index 1.

ArrayFormat ARRAY_FORMAT_CUSTOM2_SHIFT = 19

Amount to shift ArrayCustomFormat for custom channel index 2.

ArrayFormat ARRAY_FORMAT_CUSTOM3_SHIFT = 22

Amount to shift ArrayCustomFormat for custom channel index 3.

ArrayFormat ARRAY_FORMAT_CUSTOM_MASK = 7

Mask of custom format bits per custom channel. Must be shifted by one of the SHIFT constants. See ArrayCustomFormat.

ArrayFormat ARRAY_COMPRESS_FLAGS_BASE = 25

Shift of first compress flag. Compress flags should be passed to ArrayMesh.add_surface_from_arrays() and SurfaceTool.commit().

ArrayFormat ARRAY_FLAG_USE_2D_VERTICES = 33554432

Flag used to mark that the array contains 2D vertices.

ArrayFormat ARRAY_FLAG_USE_DYNAMIC_UPDATE = 67108864

Flag used to mark that the mesh data will use GL_DYNAMIC_DRAW on GLES. Unused on Vulkan.

ArrayFormat ARRAY_FLAG_USE_8_BONE_WEIGHTS = 134217728

Flag used to mark that the array uses 8 bone weights instead of 4.

ArrayFormat ARRAY_FLAG_USES_EMPTY_VERTEX_ARRAY = 268435456

Flag used to mark that the mesh does not have a vertex array and instead will infer vertex positions in the shader using indices and other information.

ArrayFormat ARRAY_FLAG_COMPRESS_ATTRIBUTES = 536870912

Flag used to mark that a mesh is using compressed attributes (vertices, normals, tangents, UVs). When this form of compression is enabled, vertex positions will be packed into an RGBA16UNORM attribute and scaled in the vertex shader. The normal and tangent will be packed into an RG16UNORM representing an axis, and a 16-bit float stored in the A-channel of the vertex. UVs will use 16-bit normalized floats instead of full 32-bit signed floats. When using this compression mode you must use either vertices, normals, and tangents or only vertices. You cannot use normals without tangents. Importers will automatically enable this compression if they can.

ArrayFormat ARRAY_FLAG_FORMAT_VERSION_BASE = 35

Flag used to mark the start of the bits used to store the mesh version.

ArrayFormat ARRAY_FLAG_FORMAT_VERSION_SHIFT = 35

Flag used to shift a mesh format int to bring the version into the lowest digits.

ArrayFormat ARRAY_FLAG_FORMAT_VERSION_1 = 0

Flag used to record the format used by prior mesh versions before the introduction of a version.

ArrayFormat ARRAY_FLAG_FORMAT_VERSION_2 = 34359738368

Flag used to record the second iteration of the mesh version flag. The primary difference between this and ARRAY_FLAG_FORMAT_VERSION_1 is that this version supports ARRAY_FLAG_COMPRESS_ATTRIBUTES and in this version vertex positions are de-interleaved from normals and tangents.

ArrayFormat ARRAY_FLAG_FORMAT_CURRENT_VERSION = 34359738368

Flag used to record the current version that the engine expects. Currently this is the same as ARRAY_FLAG_FORMAT_VERSION_2.

ArrayFormat ARRAY_FLAG_FORMAT_VERSION_MASK = 255

Flag used to isolate the bits used for mesh version after using ARRAY_FLAG_FORMAT_VERSION_SHIFT to shift them into place.

---

enum PrimitiveType
PrimitiveType PRIMITIVE_POINTS = 0

Primitive to draw consists of points.

PrimitiveType PRIMITIVE_LINES = 1

Primitive to draw consists of lines.

PrimitiveType PRIMITIVE_LINE_STRIP = 2

Primitive to draw consists of a line strip from start to end.

PrimitiveType PRIMITIVE_TRIANGLES = 3

Primitive to draw consists of triangles.

PrimitiveType PRIMITIVE_TRIANGLE_STRIP = 4

Primitive to draw consists of a triangle strip (the last 3 vertices are always combined to make a triangle).

PrimitiveType PRIMITIVE_MAX = 5

Represents the size of the PrimitiveType enum.

---

enum BlendShapeMode
BlendShapeMode BLEND_SHAPE_MODE_NORMALIZED = 0

Blend shapes are normalized.

BlendShapeMode BLEND_SHAPE_MODE_RELATIVE = 1

Blend shapes are relative to base weight.

---

enum MultimeshTransformFormat
MultimeshTransformFormat MULTIMESH_TRANSFORM_2D = 0

Use Transform2D to store MultiMesh transform.

MultimeshTransformFormat MULTIMESH_TRANSFORM_3D = 1

Use Transform3D to store MultiMesh transform.

---

enum MultimeshPhysicsInterpolationQuality
MultimeshPhysicsInterpolationQuality MULTIMESH_INTERP_QUALITY_FAST = 0

MultiMesh physics interpolation favors speed over quality.

MultimeshPhysicsInterpolationQuality MULTIMESH_INTERP_QUALITY_HIGH = 1

MultiMesh physics interpolation favors quality over speed.

---

enum LightProjectorFilter
LightProjectorFilter LIGHT_PROJECTOR_FILTER_NEAREST = 0

Nearest-neighbor filter for light projectors (use for pixel art light projectors). No mipmaps are used for rendering, which means light projectors at a distance will look sharp but grainy. This has roughly the same performance cost as using mipmaps.

LightProjectorFilter LIGHT_PROJECTOR_FILTER_LINEAR = 1

Linear filter for light projectors (use for non-pixel art light projectors). No mipmaps are used for rendering, which means light projectors at a distance will look smooth but blurry. This has roughly the same performance cost as using mipmaps.

LightProjectorFilter LIGHT_PROJECTOR_FILTER_NEAREST_MIPMAPS = 2

Nearest-neighbor filter for light projectors (use for pixel art light projectors). Isotropic mipmaps are used for rendering, which means light projectors at a distance will look smooth but blurry. This has roughly the same performance cost as not using mipmaps.

LightProjectorFilter LIGHT_PROJECTOR_FILTER_LINEAR_MIPMAPS = 3

Linear filter for light projectors (use for non-pixel art light projectors). Isotropic mipmaps are used for rendering, which means light projectors at a distance will look smooth but blurry. This has roughly the same performance cost as not using mipmaps.

LightProjectorFilter LIGHT_PROJECTOR_FILTER_NEAREST_MIPMAPS_ANISOTROPIC = 4

Nearest-neighbor filter for light projectors (use for pixel art light projectors). Anisotropic mipmaps are used for rendering, which means light projectors at a distance will look smooth and sharp when viewed from oblique angles. This looks better compared to isotropic mipmaps, but is slower. The level of anisotropic filtering is defined by ProjectSettings.rendering/textures/default_filters/anisotropic_filtering_level.

LightProjectorFilter LIGHT_PROJECTOR_FILTER_LINEAR_MIPMAPS_ANISOTROPIC = 5

Linear filter for light projectors (use for non-pixel art light projectors). Anisotropic mipmaps are used for rendering, which means light projectors at a distance will look smooth and sharp when viewed from oblique angles. This looks better compared to isotropic mipmaps, but is slower. The level of anisotropic filtering is defined by ProjectSettings.rendering/textures/default_filters/anisotropic_filtering_level.

---

enum LightType
LightType LIGHT_DIRECTIONAL = 0

Directional (sun/moon) light (see DirectionalLight3D).

LightType LIGHT_OMNI = 1

Omni light (see OmniLight3D).

LightType LIGHT_SPOT = 2

Spot light (see SpotLight3D).

LightType LIGHT_AREA = 3

Area light (see AreaLight3D).

---

enum LightParam
LightParam LIGHT_PARAM_ENERGY = 0

The light's energy multiplier.

LightParam LIGHT_PARAM_INDIRECT_ENERGY = 1

The light's indirect energy multiplier (final indirect energy is LIGHT_PARAM_ENERGY * LIGHT_PARAM_INDIRECT_ENERGY).

LightParam LIGHT_PARAM_VOLUMETRIC_FOG_ENERGY = 2

The light's volumetric fog energy multiplier (final volumetric fog energy is LIGHT_PARAM_ENERGY * LIGHT_PARAM_VOLUMETRIC_FOG_ENERGY).

LightParam LIGHT_PARAM_SPECULAR = 3

The light's influence on specularity.

LightParam LIGHT_PARAM_RANGE = 4

The light's range.

LightParam LIGHT_PARAM_SIZE = 5

The size of the light when using spot light or omni light. The angular size of the light when using directional light.

LightParam LIGHT_PARAM_ATTENUATION = 6

The light's attenuation.

LightParam LIGHT_PARAM_SPOT_ANGLE = 7

The spotlight's angle.

LightParam LIGHT_PARAM_SPOT_ATTENUATION = 8

The spotlight's attenuation.

LightParam LIGHT_PARAM_SHADOW_MAX_DISTANCE = 9

The maximum distance for shadow splits. Increasing this value will make directional shadows visible from further away, at the cost of lower overall shadow detail and performance (since more objects need to be included in the directional shadow rendering).

LightParam LIGHT_PARAM_SHADOW_SPLIT_1_OFFSET = 10

Proportion of shadow atlas occupied by the first split.

LightParam LIGHT_PARAM_SHADOW_SPLIT_2_OFFSET = 11

Proportion of shadow atlas occupied by the second split.

LightParam LIGHT_PARAM_SHADOW_SPLIT_3_OFFSET = 12

Proportion of shadow atlas occupied by the third split. The fourth split occupies the rest.

LightParam LIGHT_PARAM_SHADOW_FADE_START = 13

Proportion of shadow max distance where the shadow will start to fade out.

LightParam LIGHT_PARAM_SHADOW_NORMAL_BIAS = 14

Normal bias used to offset shadow lookup by object normal. Can be used to fix self-shadowing artifacts.

LightParam LIGHT_PARAM_SHADOW_BIAS = 15

Bias for the shadow lookup to fix self-shadowing artifacts.

LightParam LIGHT_PARAM_SHADOW_PANCAKE_SIZE = 16

Sets the size of the directional shadow pancake. The pancake offsets the start of the shadow's camera frustum to provide a higher effective depth resolution for the shadow. However, a high pancake size can cause artifacts in the shadows of large objects that are close to the edge of the frustum. Reducing the pancake size can help. Setting the size to 0 turns off the pancaking effect.

LightParam LIGHT_PARAM_SHADOW_OPACITY = 17

The light's shadow opacity. Values lower than 1.0 make the light appear through shadows. This can be used to fake global illumination at a low performance cost.

LightParam LIGHT_PARAM_SHADOW_BLUR = 18

Blurs the edges of the shadow. Can be used to hide pixel artifacts in low resolution shadow maps. A high value can make shadows appear grainy and can cause other unwanted artifacts. Try to keep as near default as possible.

LightParam LIGHT_PARAM_TRANSMITTANCE_BIAS = 19

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

LightParam LIGHT_PARAM_INTENSITY = 20

Constant representing the intensity of the light, measured in Lumens when dealing with a SpotLight3D or OmniLight3D, or measured in Lux with a DirectionalLight3D. Only used when ProjectSettings.rendering/lights_and_shadows/use_physical_light_units is true.

LightParam LIGHT_PARAM_MAX = 21

Represents the size of the LightParam enum.

---

enum LightBakeMode
LightBakeMode LIGHT_BAKE_DISABLED = 0

Light is ignored when baking. This is the fastest mode, but the light will be taken into account when baking global illumination. This mode should generally be used for dynamic lights that change quickly, as the effect of global illumination is less noticeable on those lights.

LightBakeMode LIGHT_BAKE_STATIC = 1

Light is taken into account in static baking (VoxelGI, LightmapGI, SDFGI (Environment.sdfgi_enabled)). The light can be moved around or modified, but its global illumination will not update in real-time. This is suitable for subtle changes (such as flickering torches), but generally not large changes such as toggling a light on and off.

LightBakeMode LIGHT_BAKE_DYNAMIC = 2

Light is taken into account in dynamic baking (VoxelGI and SDFGI (Environment.sdfgi_enabled) only). The light can be moved around or modified with global illumination updating in real-time. The light's global illumination appearance will be slightly different compared to LIGHT_BAKE_STATIC. This has a greater performance cost compared to LIGHT_BAKE_STATIC. When using SDFGI, the update speed of dynamic lights is affected by ProjectSettings.rendering/global_illumination/sdfgi/frames_to_update_lights.

---

enum LightOmniShadowMode
LightOmniShadowMode LIGHT_OMNI_SHADOW_DUAL_PARABOLOID = 0

Use a dual paraboloid shadow map for omni lights.

LightOmniShadowMode LIGHT_OMNI_SHADOW_CUBE = 1

Use a cubemap shadow map for omni lights. Slower but better quality than dual paraboloid.

---

enum LightDirectionalShadowMode
LightDirectionalShadowMode LIGHT_DIRECTIONAL_SHADOW_ORTHOGONAL = 0

Use orthogonal shadow projection for directional light.

LightDirectionalShadowMode LIGHT_DIRECTIONAL_SHADOW_PARALLEL_2_SPLITS = 1

Use 2 splits for shadow projection when using directional light.

LightDirectionalShadowMode LIGHT_DIRECTIONAL_SHADOW_PARALLEL_4_SPLITS = 2

Use 4 splits for shadow projection when using directional light.

---

enum LightDirectionalSkyMode
LightDirectionalSkyMode LIGHT_DIRECTIONAL_SKY_MODE_LIGHT_AND_SKY = 0

Use DirectionalLight3D in both sky rendering and scene lighting.

LightDirectionalSkyMode LIGHT_DIRECTIONAL_SKY_MODE_LIGHT_ONLY = 1

Only use DirectionalLight3D in scene lighting.

LightDirectionalSkyMode LIGHT_DIRECTIONAL_SKY_MODE_SKY_ONLY = 2

Only use DirectionalLight3D in sky rendering.

---

enum ShadowQuality
ShadowQuality SHADOW_QUALITY_HARD = 0

Lowest shadow filtering quality (fastest). Soft shadows are not available with this quality setting, which means the Light3D.shadow_blur property is ignored if Light3D.light_size and Light3D.light_angular_distance is 0.0.

Note: The variable shadow blur performed by Light3D.light_size and Light3D.light_angular_distance is still effective when using hard shadow filtering. In this case, Light3D.shadow_blur is taken into account. However, the results will not be blurred, instead the blur amount is treated as a maximum radius for the penumbra.

ShadowQuality SHADOW_QUALITY_SOFT_VERY_LOW = 1

Very low shadow filtering quality (faster). When using this quality setting, Light3D.shadow_blur is automatically multiplied by 0.75× to avoid introducing too much noise. This division only applies to lights whose Light3D.light_size or Light3D.light_angular_distance is 0.0).

ShadowQuality SHADOW_QUALITY_SOFT_LOW = 2

Low shadow filtering quality (fast).

ShadowQuality SHADOW_QUALITY_SOFT_MEDIUM = 3

Medium low shadow filtering quality (average).

ShadowQuality SHADOW_QUALITY_SOFT_HIGH = 4

High low shadow filtering quality (slow). When using this quality setting, Light3D.shadow_blur is automatically multiplied by 1.5× to better make use of the high sample count. This increased blur also improves the stability of dynamic object shadows. This multiplier only applies to lights whose Light3D.light_size or Light3D.light_angular_distance is 0.0).

ShadowQuality SHADOW_QUALITY_SOFT_ULTRA = 5

Highest low shadow filtering quality (slowest). When using this quality setting, Light3D.shadow_blur is automatically multiplied by 2× to better make use of the high sample count. This increased blur also improves the stability of dynamic object shadows. This multiplier only applies to lights whose Light3D.light_size or Light3D.light_angular_distance is 0.0).

ShadowQuality SHADOW_QUALITY_MAX = 6

Represents the size of the ShadowQuality enum.

---

enum ReflectionProbeUpdateMode
ReflectionProbeUpdateMode REFLECTION_PROBE_UPDATE_ONCE = 0

Reflection probe will update reflections once and then stop.

ReflectionProbeUpdateMode REFLECTION_PROBE_UPDATE_ALWAYS = 1

Reflection probe will update each frame. This mode is necessary to capture moving objects.

---

enum ReflectionProbeAmbientMode
ReflectionProbeAmbientMode REFLECTION_PROBE_AMBIENT_DISABLED = 0

Do not apply any ambient lighting inside the reflection probe's box defined by its size.

ReflectionProbeAmbientMode REFLECTION_PROBE_AMBIENT_ENVIRONMENT = 1

Apply automatically-sourced environment lighting inside the reflection probe's box defined by its size.

ReflectionProbeAmbientMode REFLECTION_PROBE_AMBIENT_COLOR = 2

Apply custom ambient lighting inside the reflection probe's box defined by its size. See reflection_probe_set_ambient_color() and reflection_probe_set_ambient_energy().

---

enum DecalTexture
DecalTexture DECAL_TEXTURE_ALBEDO = 0

Albedo texture slot in a decal (Decal.texture_albedo).

DecalTexture DECAL_TEXTURE_NORMAL = 1

Normal map texture slot in a decal (Decal.texture_normal).

DecalTexture DECAL_TEXTURE_ORM = 2

Occlusion/Roughness/Metallic texture slot in a decal (Decal.texture_orm).

DecalTexture DECAL_TEXTURE_EMISSION = 3

Emission texture slot in a decal (Decal.texture_emission).

DecalTexture DECAL_TEXTURE_MAX = 4

Represents the size of the DecalTexture enum.

---

enum DecalFilter
DecalFilter DECAL_FILTER_NEAREST = 0

Nearest-neighbor filter for decals (use for pixel art decals). No mipmaps are used for rendering, which means decals at a distance will look sharp but grainy. This has roughly the same performance cost as using mipmaps.

DecalFilter DECAL_FILTER_LINEAR = 1

Linear filter for decals (use for non-pixel art decals). No mipmaps are used for rendering, which means decals at a distance will look smooth but blurry. This has roughly the same performance cost as using mipmaps.

DecalFilter DECAL_FILTER_NEAREST_MIPMAPS = 2

Nearest-neighbor filter for decals (use for pixel art decals). Isotropic mipmaps are used for rendering, which means decals at a distance will look smooth but blurry. This has roughly the same performance cost as not using mipmaps.

DecalFilter DECAL_FILTER_LINEAR_MIPMAPS = 3

Linear filter for decals (use for non-pixel art decals). Isotropic mipmaps are used for rendering, which means decals at a distance will look smooth but blurry. This has roughly the same performance cost as not using mipmaps.

DecalFilter DECAL_FILTER_NEAREST_MIPMAPS_ANISOTROPIC = 4

Nearest-neighbor filter for decals (use for pixel art decals). Anisotropic mipmaps are used for rendering, which means decals at a distance will look smooth and sharp when viewed from oblique angles. This looks better compared to isotropic mipmaps, but is slower. The level of anisotropic filtering is defined by ProjectSettings.rendering/textures/default_filters/anisotropic_filtering_level.

DecalFilter DECAL_FILTER_LINEAR_MIPMAPS_ANISOTROPIC = 5

Linear filter for decals (use for non-pixel art decals). Anisotropic mipmaps are used for rendering, which means decals at a distance will look smooth and sharp when viewed from oblique angles. This looks better compared to isotropic mipmaps, but is slower. The level of anisotropic filtering is defined by ProjectSettings.rendering/textures/default_filters/anisotropic_filtering_level.

---

enum VoxelGIQuality
VoxelGIQuality VOXEL_GI_QUALITY_LOW = 0

Low VoxelGI rendering quality using 4 cones.

VoxelGIQuality VOXEL_GI_QUALITY_HIGH = 1

High VoxelGI rendering quality using 6 cones.

---

enum ParticlesMode
ParticlesMode PARTICLES_MODE_2D = 0

2D particles.

ParticlesMode PARTICLES_MODE_3D = 1

3D particles.

---

enum ParticlesTransformAlign
ParticlesTransformAlign PARTICLES_TRANSFORM_ALIGN_DISABLED = 0

Do not align particle transforms relative to the camera or velocity.

ParticlesTransformAlign PARTICLES_TRANSFORM_ALIGN_Z_BILLBOARD = 1

Align each particle's Z axis to face the camera.

ParticlesTransformAlign PARTICLES_TRANSFORM_ALIGN_Y_TO_VELOCITY = 2

Align each particle's Y axis to the velocity vector.

ParticlesTransformAlign PARTICLES_TRANSFORM_ALIGN_Z_BILLBOARD_Y_TO_VELOCITY = 3

Align each particle's Z axis to face the camera and Y axis to the velocity vector.

ParticlesTransformAlign PARTICLES_TRANSFORM_ALIGN_LOCAL_BILLBOARD = 4

Billboard each particles around a local axis.

---

enum ParticlesTransformAlignCustomSrc
ParticlesTransformAlignCustomSrc PARTICLES_ALIGN_CHANNEL_FILTER_DISABLED = 0

Do not read from CUSTOM when performing billboarding.

ParticlesTransformAlignCustomSrc PARTICLES_ALIGN_CHANNEL_FILTER_X = 1

Read from CUSTOM.x when performing billboarding and use it as an angle, in radians.

ParticlesTransformAlignCustomSrc PARTICLES_ALIGN_CHANNEL_FILTER_Y = 2

Read from CUSTOM.y when performing billboarding and use it as an angle, in radians.

ParticlesTransformAlignCustomSrc PARTICLES_ALIGN_CHANNEL_FILTER_Z = 3

Read from CUSTOM.z when performing billboarding and use it as an angle, in radians.

ParticlesTransformAlignCustomSrc PARTICLES_ALIGN_CHANNEL_FILTER_W = 4

Read from CUSTOM.w when performing billboarding and use it as an angle, in radians.

---

enum ParticlesTransformAlignAxis
ParticlesTransformAlignAxis PARTICLES_ALIGN_AXIS_X = 0

Use the X axis for local billboarding.

ParticlesTransformAlignAxis PARTICLES_ALIGN_AXIS_Y = 1

Use the Y axis for local billboarding.

---

enum ParticlesDrawOrder
ParticlesDrawOrder PARTICLES_DRAW_ORDER_INDEX = 0

Draw particles in the order that they appear in the particles array.

ParticlesDrawOrder PARTICLES_DRAW_ORDER_LIFETIME = 1

Sort particles based on their lifetime. In other words, the particle with the highest lifetime is drawn at the front.

ParticlesDrawOrder PARTICLES_DRAW_ORDER_REVERSE_LIFETIME = 2

Sort particles based on the inverse of their lifetime. In other words, the particle with the lowest lifetime is drawn at the front.

ParticlesDrawOrder PARTICLES_DRAW_ORDER_VIEW_DEPTH = 3

Sort particles based on their distance to the camera.

---

enum ParticlesCollisionType
ParticlesCollisionType PARTICLES_COLLISION_TYPE_SPHERE_ATTRACT = 0

Sphere attractor type for GPUParticles3D (see GPUParticlesAttractorSphere3D).

ParticlesCollisionType PARTICLES_COLLISION_TYPE_BOX_ATTRACT = 1

Box attractor type for GPUParticles3D (see GPUParticlesAttractorBox3D).

ParticlesCollisionType PARTICLES_COLLISION_TYPE_VECTOR_FIELD_ATTRACT = 2

Vector field attractor type for GPUParticles3D (see GPUParticlesAttractorVectorField3D).

ParticlesCollisionType PARTICLES_COLLISION_TYPE_SPHERE_COLLIDE = 3

Sphere collision type for GPUParticles3D (see GPUParticlesCollisionSphere3D).

ParticlesCollisionType PARTICLES_COLLISION_TYPE_BOX_COLLIDE = 4

Box collision type for GPUParticles3D (see GPUParticlesCollisionBox3D).

ParticlesCollisionType PARTICLES_COLLISION_TYPE_SDF_COLLIDE = 5

Signed distance field collision type for GPUParticles3D (see GPUParticlesCollisionSDF3D).

ParticlesCollisionType PARTICLES_COLLISION_TYPE_HEIGHTFIELD_COLLIDE = 6

Heightfield collision type for GPUParticles3D (see GPUParticlesCollisionHeightField3D).

---

enum ParticlesCollisionHeightfieldResolution
ParticlesCollisionHeightfieldResolution PARTICLES_COLLISION_HEIGHTFIELD_RESOLUTION_256 = 0

256×256 heightfield resolution for GPUParticlesCollisionHeightField3D.

ParticlesCollisionHeightfieldResolution PARTICLES_COLLISION_HEIGHTFIELD_RESOLUTION_512 = 1

512×512 heightfield resolution for GPUParticlesCollisionHeightField3D.

ParticlesCollisionHeightfieldResolution PARTICLES_COLLISION_HEIGHTFIELD_RESOLUTION_1024 = 2

1024×1024 heightfield resolution for GPUParticlesCollisionHeightField3D.

ParticlesCollisionHeightfieldResolution PARTICLES_COLLISION_HEIGHTFIELD_RESOLUTION_2048 = 3

2048×2048 heightfield resolution for GPUParticlesCollisionHeightField3D.

ParticlesCollisionHeightfieldResolution PARTICLES_COLLISION_HEIGHTFIELD_RESOLUTION_4096 = 4

4096×4096 heightfield resolution for GPUParticlesCollisionHeightField3D.

ParticlesCollisionHeightfieldResolution PARTICLES_COLLISION_HEIGHTFIELD_RESOLUTION_8192 = 5

8192×8192 heightfield resolution for GPUParticlesCollisionHeightField3D.

ParticlesCollisionHeightfieldResolution PARTICLES_COLLISION_HEIGHTFIELD_RESOLUTION_MAX = 6

Represents the size of the ParticlesCollisionHeightfieldResolution enum.

---

enum FogVolumeShape
FogVolumeShape FOG_VOLUME_SHAPE_ELLIPSOID = 0

FogVolume will be shaped like an ellipsoid (stretched sphere).

FogVolumeShape FOG_VOLUME_SHAPE_CONE = 1

FogVolume will be shaped like a cone pointing upwards (in local coordinates). The cone's angle is set automatically to fill the size. The cone will be adjusted to fit within the size. Rotate the FogVolume node to reorient the cone. Non-uniform scaling via size is not supported (scale the FogVolume node instead).

FogVolumeShape FOG_VOLUME_SHAPE_CYLINDER = 2

FogVolume will be shaped like an upright cylinder (in local coordinates). Rotate the FogVolume node to reorient the cylinder. The cylinder will be adjusted to fit within the size. Non-uniform scaling via size is not supported (scale the FogVolume node instead).

FogVolumeShape FOG_VOLUME_SHAPE_BOX = 3

FogVolume will be shaped like a box.

FogVolumeShape FOG_VOLUME_SHAPE_WORLD = 4

FogVolume will have no shape, will cover the whole world and will not be culled.

FogVolumeShape FOG_VOLUME_SHAPE_MAX = 5

Represents the size of the FogVolumeShape enum.

---

enum ViewportScaling3DMode
ViewportScaling3DMode VIEWPORT_SCALING_3D_MODE_BILINEAR = 0

Use bilinear scaling for the viewport's 3D buffer. The amount of scaling can be set using Viewport.scaling_3d_scale. Values less than 1.0 will result in undersampling while values greater than 1.0 will result in supersampling. A value of 1.0 disables scaling.

ViewportScaling3DMode VIEWPORT_SCALING_3D_MODE_FSR = 1

Use AMD FidelityFX Super Resolution 1.0 upscaling for the viewport's 3D buffer. The amount of scaling can be set using Viewport.scaling_3d_scale. Values less than 1.0 will result in the viewport being upscaled using FSR. Values greater than 1.0 are not supported and bilinear downsampling will be used instead. A value of 1.0 disables scaling.

ViewportScaling3DMode VIEWPORT_SCALING_3D_MODE_FSR2 = 2

Use AMD FidelityFX Super Resolution 2.2 upscaling for the viewport's 3D buffer. The amount of scaling can be set using Viewport.scaling_3d_scale. Values less than 1.0 will result in the viewport being upscaled using FSR2. Values greater than 1.0 are not supported and bilinear downsampling will be used instead. A value of 1.0 will use FSR2 at native resolution as a TAA solution.

ViewportScaling3DMode VIEWPORT_SCALING_3D_MODE_METALFX_SPATIAL = 3

Use MetalFX spatial upscaling for the viewport's 3D buffer. The amount of scaling can be set using Viewport.scaling_3d_scale. Values less than 1.0 will result in the viewport being upscaled using MetalFX. Values greater than 1.0 are not supported and bilinear downsampling will be used instead. A value of 1.0 disables scaling.

Note: Only supported when the Metal rendering driver is in use, which limits this scaling mode to macOS and iOS.

ViewportScaling3DMode VIEWPORT_SCALING_3D_MODE_METALFX_TEMPORAL = 4

Use MetalFX temporal upscaling for the viewport's 3D buffer. The amount of scaling can be set using Viewport.scaling_3d_scale. Values less than 1.0 will result in the viewport being upscaled using MetalFX. Values greater than 1.0 are not supported and bilinear downsampling will be used instead. A value of 1.0 will use MetalFX at native resolution as a TAA solution.

Note: Only supported when the Metal rendering driver is in use, which limits this scaling mode to macOS and iOS.

ViewportScaling3DMode VIEWPORT_SCALING_3D_MODE_NEAREST = 5

Use nearest-neighbor filtering for the viewport's 3D buffer. This looks crisper than VIEWPORT_SCALING_3D_MODE_BILINEAR and has no additional rendering cost. The amount of scaling can be set using Viewport.scaling_3d_scale. Values greater than 1.0 are not supported and bilinear downsampling will be used instead. A value of 1.0 disables scaling.

Note: When using the Nearest scaling mode, to avoid uneven pixel scaling, it's highly recommended to use a value equal to an integer divisor with a dividend of 1. For example, it's best to use a scale of 0.5 (1/2), 0.3333 (1/3), 0.25 (1/4), 0.2 (1/5), and so on.

ViewportScaling3DMode VIEWPORT_SCALING_3D_MODE_MAX = 6

Represents the size of the ViewportScaling3DMode enum.

---

enum ViewportUpdateMode
ViewportUpdateMode VIEWPORT_UPDATE_DISABLED = 0

Do not update the viewport's render target.

ViewportUpdateMode VIEWPORT_UPDATE_ONCE = 1

Update the viewport's render target once, then switch to VIEWPORT_UPDATE_DISABLED.

ViewportUpdateMode VIEWPORT_UPDATE_WHEN_VISIBLE = 2

Update the viewport's render target only when it is visible. This is the default value.

ViewportUpdateMode VIEWPORT_UPDATE_WHEN_PARENT_VISIBLE = 3

Update the viewport's render target only when its parent is visible.

ViewportUpdateMode VIEWPORT_UPDATE_ALWAYS = 4

Always update the viewport's render target.

---

enum ViewportClearMode
ViewportClearMode VIEWPORT_CLEAR_ALWAYS = 0

Always clear the viewport's render target before drawing.

ViewportClearMode VIEWPORT_CLEAR_NEVER = 1

Never clear the viewport's render target.

ViewportClearMode VIEWPORT_CLEAR_ONLY_NEXT_FRAME = 2

Clear the viewport's render target on the next frame, then switch to VIEWPORT_CLEAR_NEVER.

---

enum ViewportEnvironmentMode
ViewportEnvironmentMode VIEWPORT_ENVIRONMENT_DISABLED = 0

Disable rendering of 3D environment over 2D canvas.

ViewportEnvironmentMode VIEWPORT_ENVIRONMENT_ENABLED = 1

Enable rendering of 3D environment over 2D canvas.

ViewportEnvironmentMode VIEWPORT_ENVIRONMENT_INHERIT = 2

Inherit enable/disable value from parent. If the topmost parent is also set to VIEWPORT_ENVIRONMENT_INHERIT, then this has the same behavior as VIEWPORT_ENVIRONMENT_ENABLED.

ViewportEnvironmentMode VIEWPORT_ENVIRONMENT_MAX = 3

Represents the size of the ViewportEnvironmentMode enum.

---

enum ViewportSDFOversize
ViewportSDFOversize VIEWPORT_SDF_OVERSIZE_100_PERCENT = 0

Do not oversize the 2D signed distance field. Occluders may disappear when touching the viewport's edges, and GPUParticles3D collision may stop working earlier than intended. This has the lowest GPU requirements.

ViewportSDFOversize VIEWPORT_SDF_OVERSIZE_120_PERCENT = 1

2D signed distance field covers 20% of the viewport's size outside the viewport on each side (top, right, bottom, left).

ViewportSDFOversize VIEWPORT_SDF_OVERSIZE_150_PERCENT = 2

2D signed distance field covers 50% of the viewport's size outside the viewport on each side (top, right, bottom, left).

ViewportSDFOversize VIEWPORT_SDF_OVERSIZE_200_PERCENT = 3

2D signed distance field covers 100% of the viewport's size outside the viewport on each side (top, right, bottom, left). This has the highest GPU requirements.

ViewportSDFOversize VIEWPORT_SDF_OVERSIZE_MAX = 4

Represents the size of the ViewportSDFOversize enum.

---

enum ViewportSDFScale
ViewportSDFScale VIEWPORT_SDF_SCALE_100_PERCENT = 0

Full resolution 2D signed distance field scale. This has the highest GPU requirements.

ViewportSDFScale VIEWPORT_SDF_SCALE_50_PERCENT = 1

Half resolution 2D signed distance field scale on each axis (25% of the viewport pixel count).

ViewportSDFScale VIEWPORT_SDF_SCALE_25_PERCENT = 2

Quarter resolution 2D signed distance field scale on each axis (6.25% of the viewport pixel count). This has the lowest GPU requirements.

ViewportSDFScale VIEWPORT_SDF_SCALE_MAX = 3

Represents the size of the ViewportSDFScale enum.

---

enum ViewportMSAA
ViewportMSAA VIEWPORT_MSAA_DISABLED = 0

Multisample antialiasing for 3D is disabled. This is the default value, and also the fastest setting.

ViewportMSAA VIEWPORT_MSAA_2X = 1

Multisample antialiasing uses 2 samples per pixel for 3D. This has a moderate impact on performance.

ViewportMSAA VIEWPORT_MSAA_4X = 2

Multisample antialiasing uses 4 samples per pixel for 3D. This has a high impact on performance.

ViewportMSAA VIEWPORT_MSAA_8X = 3

Multisample antialiasing uses 8 samples per pixel for 3D. This has a very high impact on performance. Likely unsupported on low-end and older hardware.

ViewportMSAA VIEWPORT_MSAA_MAX = 4

Represents the size of the ViewportMSAA enum.

---

enum ViewportAnisotropicFiltering
ViewportAnisotropicFiltering VIEWPORT_ANISOTROPY_DISABLED = 0

Anisotropic filtering is disabled.

ViewportAnisotropicFiltering VIEWPORT_ANISOTROPY_2X = 1

Use 2× anisotropic filtering.

ViewportAnisotropicFiltering VIEWPORT_ANISOTROPY_4X = 2

Use 4× anisotropic filtering. This is the default value.

ViewportAnisotropicFiltering VIEWPORT_ANISOTROPY_8X = 3

Use 8× anisotropic filtering.

ViewportAnisotropicFiltering VIEWPORT_ANISOTROPY_16X = 4

Use 16× anisotropic filtering.

ViewportAnisotropicFiltering VIEWPORT_ANISOTROPY_MAX = 5

Represents the size of the ViewportAnisotropicFiltering enum.

---

enum ViewportScreenSpaceAA
ViewportScreenSpaceAA VIEWPORT_SCREEN_SPACE_AA_DISABLED = 0

Do not perform any antialiasing in the full screen post-process.

ViewportScreenSpaceAA VIEWPORT_SCREEN_SPACE_AA_FXAA = 1

Use fast approximate antialiasing. FXAA is a popular screen-space antialiasing method, which is fast but will make the image look blurry, especially at lower resolutions. It can still work relatively well at large resolutions such as 1440p and 4K.

ViewportScreenSpaceAA VIEWPORT_SCREEN_SPACE_AA_SMAA = 2

Use subpixel morphological antialiasing. SMAA may produce clearer results than FXAA, but at a slightly higher performance cost.

ViewportScreenSpaceAA VIEWPORT_SCREEN_SPACE_AA_MAX = 3

Represents the size of the ViewportScreenSpaceAA enum.

---

enum ViewportOcclusionCullingBuildQuality
ViewportOcclusionCullingBuildQuality VIEWPORT_OCCLUSION_BUILD_QUALITY_LOW = 0

Low occlusion culling BVH build quality (as defined by Embree). Results in the lowest CPU usage, but least effective culling.

ViewportOcclusionCullingBuildQuality VIEWPORT_OCCLUSION_BUILD_QUALITY_MEDIUM = 1

Medium occlusion culling BVH build quality (as defined by Embree).

ViewportOcclusionCullingBuildQuality VIEWPORT_OCCLUSION_BUILD_QUALITY_HIGH = 2

High occlusion culling BVH build quality (as defined by Embree). Results in the highest CPU usage, but most effective culling.

---

enum ViewportRenderInfo
ViewportRenderInfo VIEWPORT_RENDER_INFO_OBJECTS_IN_FRAME = 0

Number of objects drawn in a single frame.

ViewportRenderInfo VIEWPORT_RENDER_INFO_PRIMITIVES_IN_FRAME = 1

Number of points, lines, or triangles drawn in a single frame.

ViewportRenderInfo VIEWPORT_RENDER_INFO_DRAW_CALLS_IN_FRAME = 2

Number of draw calls during this frame.

ViewportRenderInfo VIEWPORT_RENDER_INFO_MAX = 3

Represents the size of the ViewportRenderInfo enum.

---

enum ViewportRenderInfoType
ViewportRenderInfoType VIEWPORT_RENDER_INFO_TYPE_VISIBLE = 0

Visible render pass (excluding shadows).

ViewportRenderInfoType VIEWPORT_RENDER_INFO_TYPE_SHADOW = 1

Shadow render pass. Objects will be rendered several times depending on the number of amounts of lights with shadows and the number of directional shadow splits.

ViewportRenderInfoType VIEWPORT_RENDER_INFO_TYPE_CANVAS = 2

Canvas item rendering. This includes all 2D rendering.

ViewportRenderInfoType VIEWPORT_RENDER_INFO_TYPE_MAX = 3

Represents the size of the ViewportRenderInfoType enum.

---

enum ViewportDebugDraw
ViewportDebugDraw VIEWPORT_DEBUG_DRAW_DISABLED = 0

Debug draw is disabled. Default setting.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_UNSHADED = 1

Objects are displayed without light information.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_LIGHTING = 2

Objects are displayed with only light information.

Note: When using this debug draw mode, custom shaders are ignored since all materials in the scene temporarily use a debug material. This means the result from custom shader functions (such as vertex displacement) won't be visible anymore when using this debug draw mode.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_OVERDRAW = 3

Objects are displayed semi-transparent with additive blending so you can see where they are drawing over top of one another. A higher overdraw (represented by brighter colors) means you are wasting performance on drawing pixels that are being hidden behind others.

Note: When using this debug draw mode, custom shaders are ignored since all materials in the scene temporarily use a debug material. This means the result from custom shader functions (such as vertex displacement) won't be visible anymore when using this debug draw mode.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_WIREFRAME = 4

Debug draw draws objects in wireframe.

Note: set_debug_generate_wireframes() must be called before loading any meshes for wireframes to be visible when using the Compatibility renderer.

Note: In the Compatibility renderer, backfaces are always visible when using wireframe rendering. In the Forward+ and Mobile renderers, wireframes follow the material's backface culling properties instead.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_NORMAL_BUFFER = 5

Normal buffer is drawn instead of regular scene so you can see the per-pixel normals that will be used by post-processing effects.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_VOXEL_GI_ALBEDO = 6

Objects are displayed with only the albedo value from VoxelGIs. Requires at least one visible VoxelGI node that has been baked to have a visible effect.

Note: Only supported when using the Forward+ rendering method.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_VOXEL_GI_LIGHTING = 7

Objects are displayed with only the lighting value from VoxelGIs. Requires at least one visible VoxelGI node that has been baked to have a visible effect.

Note: Only supported when using the Forward+ rendering method.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_VOXEL_GI_EMISSION = 8

Objects are displayed with only the emission color from VoxelGIs. Requires at least one visible VoxelGI node that has been baked to have a visible effect.

Note: Only supported when using the Forward+ rendering method.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_SHADOW_ATLAS = 9

Draws the shadow atlas that stores shadows from OmniLight3Ds and SpotLight3Ds in the upper left quadrant of the Viewport.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_DIRECTIONAL_SHADOW_ATLAS = 10

Draws the shadow atlas that stores shadows from DirectionalLight3Ds in the upper left quadrant of the Viewport.

The slice of the camera frustum related to the shadow map cascade is superimposed to visualize coverage. The color of each slice matches the colors used for VIEWPORT_DEBUG_DRAW_PSSM_SPLITS. When shadow cascades are blended the overlap is taken into account when drawing the frustum slices.

The last cascade shows all frustum slices to illustrate the coverage of all slices.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_SCENE_LUMINANCE = 11

Draws the estimated scene luminance. This is a 1×1 texture that is generated when autoexposure is enabled to control the scene's exposure.

Note: Only supported when using the Forward+ or Mobile rendering methods.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_SSAO = 12

Draws the screen space ambient occlusion texture instead of the scene so that you can clearly see how it is affecting objects. In order for this display mode to work, you must have Environment.ssao_enabled set in your WorldEnvironment.

Note: Only supported when using the Forward+ rendering method.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_SSIL = 13

Draws the screen space indirect lighting texture instead of the scene so that you can clearly see how it is affecting objects. In order for this display mode to work, you must have Environment.ssil_enabled set in your WorldEnvironment.

Note: Only supported when using the Forward+ rendering method.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_PSSM_SPLITS = 14

Colors each PSSM split for the DirectionalLight3Ds in the scene a different color so you can see where the splits are. In order (from closest to furthest from the camera), they are colored red, green, blue, and yellow.

Note: When using this debug draw mode, custom shaders are ignored since all materials in the scene temporarily use a debug material. This means the result from custom shader functions (such as vertex displacement) won't be visible anymore when using this debug draw mode.

Note: Only supported when using the Forward+ or Mobile rendering methods.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_DECAL_ATLAS = 15

Draws the decal atlas that stores decal textures from Decals.

Note: Only supported when using the Forward+ or Mobile rendering methods.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_SDFGI = 16

Draws SDFGI cascade data. This is the data structure that is used to bounce lighting against and create reflections.

Note: Only supported when using the Forward+ rendering method.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_SDFGI_PROBES = 17

Draws SDFGI probe data. This is the data structure that is used to give indirect lighting dynamic objects moving within the scene.

When in the editor, left-clicking a probe will display additional bright dots that show its occlusion information. A white dot means the light is not occluded at all at the dot's position, while a red dot means the light is fully occluded. Intermediate values are possible.

Note: Only supported when using the Forward+ rendering method.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_GI_BUFFER = 18

Draws the global illumination buffer from VoxelGI or SDFGI. Requires VoxelGI (at least one visible baked VoxelGI node) or SDFGI (Environment.sdfgi_enabled) to be enabled to have a visible effect.

Note: Only supported when using the Forward+ rendering method.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_DISABLE_LOD = 19

Disable mesh LOD. All meshes are drawn with full detail, which can be used to compare performance.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_CLUSTER_OMNI_LIGHTS = 20

Draws the OmniLight3D cluster. Clustering determines where lights are positioned in screen-space, which allows the engine to only process these portions of the screen for lighting.

Note: Only supported when using the Forward+ rendering method.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_CLUSTER_SPOT_LIGHTS = 21

Draws the SpotLight3D cluster. Clustering determines where lights are positioned in screen-space, which allows the engine to only process these portions of the screen for lighting.

Note: Only supported when using the Forward+ rendering method.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_CLUSTER_DECALS = 22

Draws the Decal cluster. Clustering determines where decals are positioned in screen-space, which allows the engine to only process these portions of the screen for decals.

Note: Only supported when using the Forward+ rendering method.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_CLUSTER_REFLECTION_PROBES = 23

Draws the ReflectionProbe cluster. Clustering determines where reflection probes are positioned in screen-space, which allows the engine to only process these portions of the screen for reflection probes.

Note: Only supported when using the Forward+ rendering method.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_OCCLUDERS = 24

Draws the occlusion culling buffer. This low-resolution occlusion culling buffer is rasterized on the CPU and is used to check whether instances are occluded by other objects.

Note: Only supported when using the Forward+ or Mobile rendering methods.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_MOTION_VECTORS = 25

Draws the motion vectors buffer. This is used by temporal antialiasing to correct for motion that occurs during gameplay.

Note: Only supported when using the Forward+ rendering method.

ViewportDebugDraw VIEWPORT_DEBUG_DRAW_INTERNAL_BUFFER = 26

Internal buffer is drawn instead of regular scene so you can see the per-pixel output that will be used by post-processing effects.

Note: Only supported when using the Forward+ or Mobile rendering methods.

---

enum ViewportVRSMode
ViewportVRSMode VIEWPORT_VRS_DISABLED = 0

Variable rate shading is disabled.

ViewportVRSMode VIEWPORT_VRS_TEXTURE = 1

Variable rate shading uses a texture. Note, for stereoscopic use a texture atlas with a texture for each view.

ViewportVRSMode VIEWPORT_VRS_XR = 2

Variable rate shading texture is supplied by the primary XRInterface. Note that this may override the update mode.

ViewportVRSMode VIEWPORT_VRS_MAX = 3

Represents the size of the ViewportVRSMode enum.

---

enum ViewportVRSUpdateMode
ViewportVRSUpdateMode VIEWPORT_VRS_UPDATE_DISABLED = 0

The input texture for variable rate shading will not be processed.

ViewportVRSUpdateMode VIEWPORT_VRS_UPDATE_ONCE = 1

The input texture for variable rate shading will be processed once.

ViewportVRSUpdateMode VIEWPORT_VRS_UPDATE_ALWAYS = 2

The input texture for variable rate shading will be processed each frame.

ViewportVRSUpdateMode VIEWPORT_VRS_UPDATE_MAX = 3

Represents the size of the ViewportVRSUpdateMode enum.

---

enum SkyMode
SkyMode SKY_MODE_AUTOMATIC = 0

Automatically selects the appropriate process mode based on your sky shader. If your shader uses TIME or POSITION, this will use SKY_MODE_REALTIME. If your shader uses any of the LIGHT_* variables or any custom uniforms, this uses SKY_MODE_INCREMENTAL. Otherwise, this defaults to SKY_MODE_QUALITY.

SkyMode SKY_MODE_QUALITY = 1

Uses high quality importance sampling to process the radiance map. In general, this results in much higher quality than SKY_MODE_REALTIME but takes much longer to generate. This should not be used if you plan on changing the sky at runtime. If you are finding that the reflection is not blurry enough and is showing sparkles or fireflies, try increasing ProjectSettings.rendering/reflections/sky_reflections/ggx_samples.

SkyMode SKY_MODE_INCREMENTAL = 2

Uses the same high quality importance sampling to process the radiance map as SKY_MODE_QUALITY, but updates over several frames. The number of frames is determined by ProjectSettings.rendering/reflections/sky_reflections/roughness_layers. Use this when you need highest quality radiance maps, but have a sky that updates slowly.

SkyMode SKY_MODE_REALTIME = 3

Uses the fast filtering algorithm to process the radiance map. In general this results in lower quality, but substantially faster run times. If you need better quality, but still need to update the sky every frame, consider turning on ProjectSettings.rendering/reflections/sky_reflections/fast_filter_high_quality.

Note: The fast filtering algorithm is limited to 256×256 cubemaps, so sky_set_radiance_size() must be set to 256. Otherwise, a warning is printed and the overridden radiance size is ignored.

---

enum CompositorEffectFlags
CompositorEffectFlags COMPOSITOR_EFFECT_FLAG_ACCESS_RESOLVED_COLOR = 1

The rendering effect requires the color buffer to be resolved if MSAA is enabled.

CompositorEffectFlags COMPOSITOR_EFFECT_FLAG_ACCESS_RESOLVED_DEPTH = 2

The rendering effect requires the depth buffer to be resolved if MSAA is enabled.

CompositorEffectFlags COMPOSITOR_EFFECT_FLAG_NEEDS_MOTION_VECTORS = 4

The rendering effect requires motion vectors to be produced.

CompositorEffectFlags COMPOSITOR_EFFECT_FLAG_NEEDS_ROUGHNESS = 8

The rendering effect requires normals and roughness g-buffer to be produced (Forward+ only).

CompositorEffectFlags COMPOSITOR_EFFECT_FLAG_NEEDS_SEPARATE_SPECULAR = 16

The rendering effect requires specular data to be separated out (Forward+ only).

---

enum CompositorEffectCallbackType
CompositorEffectCallbackType COMPOSITOR_EFFECT_CALLBACK_TYPE_PRE_OPAQUE = 0

The callback is called before our opaque rendering pass, but after depth prepass (if applicable).

CompositorEffectCallbackType COMPOSITOR_EFFECT_CALLBACK_TYPE_POST_OPAQUE = 1

The callback is called after our opaque rendering pass, but before our sky is rendered.

CompositorEffectCallbackType COMPOSITOR_EFFECT_CALLBACK_TYPE_POST_SKY = 2

The callback is called after our sky is rendered, but before our back buffers are created (and if enabled, before subsurface scattering and/or screen space reflections).

CompositorEffectCallbackType COMPOSITOR_EFFECT_CALLBACK_TYPE_PRE_TRANSPARENT = 3

The callback is called before our transparent rendering pass, but after our sky is rendered and we've created our back buffers.

CompositorEffectCallbackType COMPOSITOR_EFFECT_CALLBACK_TYPE_POST_TRANSPARENT = 4

The callback is called after our transparent rendering pass, but before any built-in post-processing effects and output to our render target.

CompositorEffectCallbackType COMPOSITOR_EFFECT_CALLBACK_TYPE_ANY = -1

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

enum EnvironmentBG
EnvironmentBG ENV_BG_CLEAR_COLOR = 0

Use the clear color as background.

EnvironmentBG ENV_BG_COLOR = 1

Use a specified color as the background.

EnvironmentBG ENV_BG_SKY = 2

Use a sky resource for the background.

EnvironmentBG ENV_BG_CANVAS = 3

Use a specified canvas layer as the background. This can be useful for instantiating a 2D scene in a 3D world.

EnvironmentBG ENV_BG_KEEP = 4

Do not clear the background, use whatever was rendered last frame as the background.

EnvironmentBG ENV_BG_CAMERA_FEED = 5

Displays a camera feed in the background.

EnvironmentBG ENV_BG_MAX = 6

Represents the size of the EnvironmentBG enum.

---

enum EnvironmentAmbientSource
EnvironmentAmbientSource ENV_AMBIENT_SOURCE_BG = 0

Gather ambient light from whichever source is specified as the background.

EnvironmentAmbientSource ENV_AMBIENT_SOURCE_DISABLED = 1

Disable ambient light.

EnvironmentAmbientSource ENV_AMBIENT_SOURCE_COLOR = 2

Specify a specific Color for ambient light.

EnvironmentAmbientSource ENV_AMBIENT_SOURCE_SKY = 3

Gather ambient light from the Sky regardless of what the background is.

---

enum EnvironmentReflectionSource
EnvironmentReflectionSource ENV_REFLECTION_SOURCE_BG = 0

Use the background for reflections.

EnvironmentReflectionSource ENV_REFLECTION_SOURCE_DISABLED = 1

Disable reflections.

EnvironmentReflectionSource ENV_REFLECTION_SOURCE_SKY = 2

Use the Sky for reflections regardless of what the background is.

---

enum EnvironmentGlowBlendMode
EnvironmentGlowBlendMode ENV_GLOW_BLEND_MODE_ADDITIVE = 0

Adds the glow effect to the scene.

EnvironmentGlowBlendMode ENV_GLOW_BLEND_MODE_SCREEN = 1

Adds the glow effect to the scene after modifying the glow influence based on the scene value; dark values will be highly influenced by glow and bright values will not be influenced by glow. This approach avoids bright values becoming overly bright from the glow effect. Environment.tonemap_white is used to determine the maximum scene value where the glow should have no influence. When Environment.tonemap_mode is set to Environment.TONE_MAPPER_LINEAR and Viewport.use_hdr_2d is true, the parent window's Window.get_output_max_linear_value() will be used as the maximum scene value.

EnvironmentGlowBlendMode ENV_GLOW_BLEND_MODE_SOFTLIGHT = 2

Adds the glow effect to the tonemapped image after modifying the glow influence based on the image value; dark values and bright values will not be influenced by glow and mid-range values will be highly influenced by glow. This approach avoids bright values becoming overly bright from the glow effect. The glow will have the largest influence on image values of 0.25 and will have no influence when applied to image values greater than 1.0.

Note: This blend mode does not support HDR output because expects a maximum output value of 1.0. It is recommended to use a different blend mode when rendering to an HDR screen.

EnvironmentGlowBlendMode ENV_GLOW_BLEND_MODE_REPLACE = 3

Replaces all pixels' color by the glow effect. This can be used to simulate a full-screen blur effect by tweaking the glow parameters to match the original image's brightness or to preview glow configuration in the editor.

EnvironmentGlowBlendMode ENV_GLOW_BLEND_MODE_MIX = 4

Mixes the glow image with the scene image. Best used with Environment.glow_bloom to avoid darkening the scene.

---

enum EnvironmentFogMode
EnvironmentFogMode ENV_FOG_MODE_EXPONENTIAL = 0

Use a physically-based fog model defined primarily by fog density.

EnvironmentFogMode ENV_FOG_MODE_DEPTH = 1

Use a simple fog model defined by start and end positions and a custom curve. While not physically accurate, this model can be useful when you need more artistic control.

---

enum EnvironmentToneMapper
EnvironmentToneMapper ENV_TONE_MAPPER_LINEAR = 0

Does not modify color data, resulting in a linear tonemapping curve which unnaturally clips bright values, causing bright lighting to look blown out. The simplest and fastest tonemapper.

EnvironmentToneMapper ENV_TONE_MAPPER_REINHARD = 1

A simple tonemapping curve that rolls off bright values to prevent clipping. This results in an image that can appear dull and low contrast. Slower than ENV_TONE_MAPPER_LINEAR.

Note: When Environment.tonemap_white is left at the default value of 1.0, ENV_TONE_MAPPER_REINHARD produces an identical image to ENV_TONE_MAPPER_LINEAR.

EnvironmentToneMapper ENV_TONE_MAPPER_FILMIC = 2

Uses a film-like tonemapping curve to prevent clipping of bright values and provide better contrast than ENV_TONE_MAPPER_REINHARD. Slightly slower than ENV_TONE_MAPPER_REINHARD.

Note: This tonemapper does not support HDR output because it produces output in the SDR range. It is recommended to use a different tonemapper when rendering to an HDR screen.

EnvironmentToneMapper ENV_TONE_MAPPER_ACES = 3

Uses a high-contrast film-like tonemapping curve and desaturates bright values for a more realistic appearance. Slightly slower than ENV_TONE_MAPPER_FILMIC.

Note: This tonemapping operator is called "ACES Fitted" in Godot 3.x.

Note: This tonemapper does not support HDR output because it produces output in the SDR range. It is recommended to use a different tonemapper when rendering to an HDR screen.

EnvironmentToneMapper ENV_TONE_MAPPER_AGX = 4

Uses an adjustable film-like tonemapping curve and desaturates bright values for a more realistic appearance. Better than other tonemappers at maintaining the hue of colors as they become brighter. The slowest tonemapping option.

---

enum EnvironmentSSRRoughnessQuality
EnvironmentSSRRoughnessQuality ENV_SSR_ROUGHNESS_QUALITY_DISABLED = 0

Lowest quality of roughness filter for screen-space reflections. Rough materials will not have blurrier screen-space reflections compared to smooth (non-rough) materials. This is the fastest option.

EnvironmentSSRRoughnessQuality ENV_SSR_ROUGHNESS_QUALITY_LOW = 1

Low quality of roughness filter for screen-space reflections.

EnvironmentSSRRoughnessQuality ENV_SSR_ROUGHNESS_QUALITY_MEDIUM = 2

Medium quality of roughness filter for screen-space reflections.

EnvironmentSSRRoughnessQuality ENV_SSR_ROUGHNESS_QUALITY_HIGH = 3

High quality of roughness filter for screen-space reflections. This is the slowest option.

---

enum EnvironmentSSAOQuality
EnvironmentSSAOQuality ENV_SSAO_QUALITY_VERY_LOW = 0

Lowest quality of screen-space ambient occlusion.

EnvironmentSSAOQuality ENV_SSAO_QUALITY_LOW = 1

Low quality screen-space ambient occlusion.

EnvironmentSSAOQuality ENV_SSAO_QUALITY_MEDIUM = 2

Medium quality screen-space ambient occlusion.

EnvironmentSSAOQuality ENV_SSAO_QUALITY_HIGH = 3

High quality screen-space ambient occlusion.

EnvironmentSSAOQuality ENV_SSAO_QUALITY_ULTRA = 4

Highest quality screen-space ambient occlusion. Uses the adaptive target setting which can be dynamically adjusted to smoothly balance performance and visual quality.

---

enum EnvironmentSSILQuality
EnvironmentSSILQuality ENV_SSIL_QUALITY_VERY_LOW = 0

Lowest quality of screen-space indirect lighting.

EnvironmentSSILQuality ENV_SSIL_QUALITY_LOW = 1

Low quality screen-space indirect lighting.

EnvironmentSSILQuality ENV_SSIL_QUALITY_MEDIUM = 2

High quality screen-space indirect lighting.

EnvironmentSSILQuality ENV_SSIL_QUALITY_HIGH = 3

High quality screen-space indirect lighting.

EnvironmentSSILQuality ENV_SSIL_QUALITY_ULTRA = 4

Highest quality screen-space indirect lighting. Uses the adaptive target setting which can be dynamically adjusted to smoothly balance performance and visual quality.

---

enum EnvironmentSDFGIYScale
EnvironmentSDFGIYScale ENV_SDFGI_Y_SCALE_50_PERCENT = 0

Use 50% scale for SDFGI on the Y (vertical) axis. SDFGI cells will be twice as short as they are wide. This allows providing increased GI detail and reduced light leaking with thin floors and ceilings. This is usually the best choice for scenes that don't feature much verticality.

EnvironmentSDFGIYScale ENV_SDFGI_Y_SCALE_75_PERCENT = 1

Use 75% scale for SDFGI on the Y (vertical) axis. This is a balance between the 50% and 100% SDFGI Y scales.

EnvironmentSDFGIYScale ENV_SDFGI_Y_SCALE_100_PERCENT = 2

Use 100% scale for SDFGI on the Y (vertical) axis. SDFGI cells will be as tall as they are wide. This is usually the best choice for highly vertical scenes. The downside is that light leaking may become more noticeable with thin floors and ceilings.

---

enum EnvironmentSDFGIRayCount
EnvironmentSDFGIRayCount ENV_SDFGI_RAY_COUNT_4 = 0

Throw 4 rays per frame when converging SDFGI. This has the lowest GPU requirements, but creates the most noisy result.

EnvironmentSDFGIRayCount ENV_SDFGI_RAY_COUNT_8 = 1

Throw 8 rays per frame when converging SDFGI.

EnvironmentSDFGIRayCount ENV_SDFGI_RAY_COUNT_16 = 2

Throw 16 rays per frame when converging SDFGI.

EnvironmentSDFGIRayCount ENV_SDFGI_RAY_COUNT_32 = 3

Throw 32 rays per frame when converging SDFGI.

EnvironmentSDFGIRayCount ENV_SDFGI_RAY_COUNT_64 = 4

Throw 64 rays per frame when converging SDFGI.

EnvironmentSDFGIRayCount ENV_SDFGI_RAY_COUNT_96 = 5

Throw 96 rays per frame when converging SDFGI. This has high GPU requirements.

EnvironmentSDFGIRayCount ENV_SDFGI_RAY_COUNT_128 = 6

Throw 128 rays per frame when converging SDFGI. This has very high GPU requirements, but creates the least noisy result.

EnvironmentSDFGIRayCount ENV_SDFGI_RAY_COUNT_MAX = 7

Represents the size of the EnvironmentSDFGIRayCount enum.

---

enum EnvironmentSDFGIFramesToConverge
EnvironmentSDFGIFramesToConverge ENV_SDFGI_CONVERGE_IN_5_FRAMES = 0

Converge SDFGI over 5 frames. This is the most responsive, but creates the most noisy result with a given ray count.

EnvironmentSDFGIFramesToConverge ENV_SDFGI_CONVERGE_IN_10_FRAMES = 1

Configure SDFGI to fully converge over 10 frames.

EnvironmentSDFGIFramesToConverge ENV_SDFGI_CONVERGE_IN_15_FRAMES = 2

Configure SDFGI to fully converge over 15 frames.

EnvironmentSDFGIFramesToConverge ENV_SDFGI_CONVERGE_IN_20_FRAMES = 3

Configure SDFGI to fully converge over 20 frames.

EnvironmentSDFGIFramesToConverge ENV_SDFGI_CONVERGE_IN_25_FRAMES = 4

Configure SDFGI to fully converge over 25 frames.

EnvironmentSDFGIFramesToConverge ENV_SDFGI_CONVERGE_IN_30_FRAMES = 5

Configure SDFGI to fully converge over 30 frames. This is the least responsive, but creates the least noisy result with a given ray count.

EnvironmentSDFGIFramesToConverge ENV_SDFGI_CONVERGE_MAX = 6

Represents the size of the EnvironmentSDFGIFramesToConverge enum.

---

enum EnvironmentSDFGIFramesToUpdateLight
EnvironmentSDFGIFramesToUpdateLight ENV_SDFGI_UPDATE_LIGHT_IN_1_FRAME = 0

Update indirect light from dynamic lights in SDFGI over 1 frame. This is the most responsive, but has the highest GPU requirements.

EnvironmentSDFGIFramesToUpdateLight ENV_SDFGI_UPDATE_LIGHT_IN_2_FRAMES = 1

Update indirect light from dynamic lights in SDFGI over 2 frames.

EnvironmentSDFGIFramesToUpdateLight ENV_SDFGI_UPDATE_LIGHT_IN_4_FRAMES = 2

Update indirect light from dynamic lights in SDFGI over 4 frames.

EnvironmentSDFGIFramesToUpdateLight ENV_SDFGI_UPDATE_LIGHT_IN_8_FRAMES = 3

Update indirect light from dynamic lights in SDFGI over 8 frames.

EnvironmentSDFGIFramesToUpdateLight ENV_SDFGI_UPDATE_LIGHT_IN_16_FRAMES = 4

Update indirect light from dynamic lights in SDFGI over 16 frames. This is the least responsive, but has the lowest GPU requirements.

EnvironmentSDFGIFramesToUpdateLight ENV_SDFGI_UPDATE_LIGHT_MAX = 5

Represents the size of the EnvironmentSDFGIFramesToUpdateLight enum.

---

enum SubSurfaceScatteringQuality
SubSurfaceScatteringQuality SUB_SURFACE_SCATTERING_QUALITY_DISABLED = 0

Disables subsurface scattering entirely, even on materials that have BaseMaterial3D.subsurf_scatter_enabled set to true. This has the lowest GPU requirements.

SubSurfaceScatteringQuality SUB_SURFACE_SCATTERING_QUALITY_LOW = 1

Low subsurface scattering quality.

SubSurfaceScatteringQuality SUB_SURFACE_SCATTERING_QUALITY_MEDIUM = 2

Medium subsurface scattering quality.

SubSurfaceScatteringQuality SUB_SURFACE_SCATTERING_QUALITY_HIGH = 3

High subsurface scattering quality. This has the highest GPU requirements.

---

enum DOFBokehShape
DOFBokehShape DOF_BOKEH_BOX = 0

Calculate the DOF blur using a box filter. The fastest option, but results in obvious lines in blur pattern.

DOFBokehShape DOF_BOKEH_HEXAGON = 1

Calculates DOF blur using a hexagon shaped filter.

DOFBokehShape DOF_BOKEH_CIRCLE = 2

Calculates DOF blur using a circle shaped filter. Best quality and most realistic, but slowest. Use only for areas where a lot of performance can be dedicated to post-processing (e.g. cutscenes).

---

enum DOFBlurQuality
DOFBlurQuality DOF_BLUR_QUALITY_VERY_LOW = 0

Lowest quality DOF blur. This is the fastest setting, but you may be able to see filtering artifacts.

DOFBlurQuality DOF_BLUR_QUALITY_LOW = 1

Low quality DOF blur.

DOFBlurQuality DOF_BLUR_QUALITY_MEDIUM = 2

Medium quality DOF blur.

DOFBlurQuality DOF_BLUR_QUALITY_HIGH = 3

Highest quality DOF blur. Results in the smoothest looking blur by taking the most samples, but is also significantly slower.

---

enum InstanceType
InstanceType INSTANCE_NONE = 0

The instance does not have a type.

InstanceType INSTANCE_MESH = 1

The instance is a mesh.

InstanceType INSTANCE_MULTIMESH = 2

The instance is a multimesh.

InstanceType INSTANCE_PARTICLES = 3

The instance is a particle emitter.

InstanceType INSTANCE_PARTICLES_COLLISION = 4

The instance is a GPUParticles collision shape.

InstanceType INSTANCE_LIGHT = 5

The instance is a light.

InstanceType INSTANCE_REFLECTION_PROBE = 6

The instance is a reflection probe.

InstanceType INSTANCE_DECAL = 7

The instance is a decal.

InstanceType INSTANCE_VOXEL_GI = 8

The instance is a VoxelGI.

InstanceType INSTANCE_LIGHTMAP = 9

The instance is a lightmap.

InstanceType INSTANCE_OCCLUDER = 10

The instance is an occlusion culling occluder.

InstanceType INSTANCE_VISIBLITY_NOTIFIER = 11

The instance is a visible on-screen notifier.

InstanceType INSTANCE_FOG_VOLUME = 12

The instance is a fog volume.

InstanceType INSTANCE_MAX = 13

Represents the size of the InstanceType enum.

InstanceType INSTANCE_GEOMETRY_MASK = 14

A combination of the flags of geometry instances (mesh, multimesh, immediate and particles).

---

enum InstanceFlags
InstanceFlags INSTANCE_FLAG_USE_BAKED_LIGHT = 0

Allows the instance to be used in baked lighting.

InstanceFlags INSTANCE_FLAG_USE_DYNAMIC_GI = 1

Allows the instance to be used with dynamic global illumination.

InstanceFlags INSTANCE_FLAG_DRAW_NEXT_FRAME_IF_VISIBLE = 2

When set, manually requests to draw geometry on next frame.

InstanceFlags INSTANCE_FLAG_IGNORE_OCCLUSION_CULLING = 3

Always draw, even if the instance would be culled by occlusion culling. Does not affect view frustum culling.

InstanceFlags INSTANCE_FLAG_MAX = 4

Represents the size of the InstanceFlags enum.

---

enum ShadowCastingSetting
ShadowCastingSetting SHADOW_CASTING_SETTING_OFF = 0

Disable shadows from this instance.

ShadowCastingSetting SHADOW_CASTING_SETTING_ON = 1

Cast shadows from this instance.

ShadowCastingSetting SHADOW_CASTING_SETTING_DOUBLE_SIDED = 2

Disable backface culling when rendering the shadow of the object. This is slightly slower but may result in more correct shadows.

ShadowCastingSetting SHADOW_CASTING_SETTING_SHADOWS_ONLY = 3

Only render the shadows from the object. The object itself will not be drawn.

---

enum VisibilityRangeFadeMode
VisibilityRangeFadeMode VISIBILITY_RANGE_FADE_DISABLED = 0

Disable visibility range fading for the given instance.

VisibilityRangeFadeMode VISIBILITY_RANGE_FADE_SELF = 1

Fade-out the given instance when it approaches its visibility range limits.

VisibilityRangeFadeMode VISIBILITY_RANGE_FADE_DEPENDENCIES = 2

Fade-in the given instance's dependencies when reaching its visibility range limits.

---

enum BakeChannels
BakeChannels BAKE_CHANNEL_ALBEDO_ALPHA = 0

Index of Image in array of Images returned by bake_render_uv2(). Image uses Image.FORMAT_RGBA8 and contains albedo color in the .rgb channels and alpha in the .a channel.

BakeChannels BAKE_CHANNEL_NORMAL = 1

Index of Image in array of Images returned by bake_render_uv2(). Image uses Image.FORMAT_RGBA8 and contains the per-pixel normal of the object in the .rgb channels and nothing in the .a channel. The per-pixel normal is encoded as normal * 0.5 + 0.5.

BakeChannels BAKE_CHANNEL_ORM = 2

Index of Image in array of Images returned by bake_render_uv2(). Image uses Image.FORMAT_RGBA8 and contains ambient occlusion (from material and decals only) in the .r channel, roughness in the .g channel, metallic in the .b channel and sub surface scattering amount in the .a channel.

BakeChannels BAKE_CHANNEL_EMISSION = 3

Index of Image in array of Images returned by bake_render_uv2(). Image uses Image.FORMAT_RGBAH and contains emission color in the .rgb channels and nothing in the .a channel.

---

enum CanvasTextureChannel
CanvasTextureChannel CANVAS_TEXTURE_CHANNEL_DIFFUSE = 0

Diffuse canvas texture (CanvasTexture.diffuse_texture).

CanvasTextureChannel CANVAS_TEXTURE_CHANNEL_NORMAL = 1

Normal map canvas texture (CanvasTexture.normal_texture).

CanvasTextureChannel CANVAS_TEXTURE_CHANNEL_SPECULAR = 2

Specular map canvas texture (CanvasTexture.specular_texture).

---

enum NinePatchAxisMode
NinePatchAxisMode NINE_PATCH_STRETCH = 0

The nine patch gets stretched where needed.

NinePatchAxisMode NINE_PATCH_TILE = 1

The nine patch gets filled with tiles where needed.

NinePatchAxisMode NINE_PATCH_TILE_FIT = 2

The nine patch gets filled with tiles where needed and stretches them a bit if needed.

---

enum CanvasItemTextureFilter
CanvasItemTextureFilter CANVAS_ITEM_TEXTURE_FILTER_DEFAULT = 0

Uses the default filter mode for this Viewport.

CanvasItemTextureFilter CANVAS_ITEM_TEXTURE_FILTER_NEAREST = 1

The texture filter reads from the nearest pixel only. This makes the texture look pixelated from up close, and grainy from a distance (due to mipmaps not being sampled).

CanvasItemTextureFilter CANVAS_ITEM_TEXTURE_FILTER_LINEAR = 2

The texture filter blends between the nearest 4 pixels. This makes the texture look smooth from up close, and grainy from a distance (due to mipmaps not being sampled).

CanvasItemTextureFilter CANVAS_ITEM_TEXTURE_FILTER_NEAREST_WITH_MIPMAPS = 3

The texture filter reads from the nearest pixel and blends between the nearest 2 mipmaps (or uses the nearest mipmap if ProjectSettings.rendering/textures/default_filters/use_nearest_mipmap_filter is true). This makes the texture look pixelated from up close, and smooth from a distance.

Use this for non-pixel art textures that may be viewed at a low scale (e.g. due to Camera2D zoom or sprite scaling), as mipmaps are important to smooth out pixels that are smaller than on-screen pixels.

CanvasItemTextureFilter CANVAS_ITEM_TEXTURE_FILTER_LINEAR_WITH_MIPMAPS = 4

The texture filter blends between the nearest 4 pixels and between the nearest 2 mipmaps (or uses the nearest mipmap if ProjectSettings.rendering/textures/default_filters/use_nearest_mipmap_filter is true). This makes the texture look smooth from up close, and smooth from a distance.

Use this for non-pixel art textures that may be viewed at a low scale (e.g. due to Camera2D zoom or sprite scaling), as mipmaps are important to smooth out pixels that are smaller than on-screen pixels.

CanvasItemTextureFilter CANVAS_ITEM_TEXTURE_FILTER_NEAREST_WITH_MIPMAPS_ANISOTROPIC = 5

The texture filter reads from the nearest pixel and blends between 2 mipmaps (or uses the nearest mipmap if ProjectSettings.rendering/textures/default_filters/use_nearest_mipmap_filter is true) based on the angle between the surface and the camera view. This makes the texture look pixelated from up close, and smooth from a distance. Anisotropic filtering improves texture quality on surfaces that are almost in line with the camera, but is slightly slower. The anisotropic filtering level can be changed by adjusting ProjectSettings.rendering/textures/default_filters/anisotropic_filtering_level.

Note: This texture filter is rarely useful in 2D projects. CANVAS_ITEM_TEXTURE_FILTER_NEAREST_WITH_MIPMAPS is usually more appropriate in this case.

CanvasItemTextureFilter CANVAS_ITEM_TEXTURE_FILTER_LINEAR_WITH_MIPMAPS_ANISOTROPIC = 6

The texture filter blends between the nearest 4 pixels and blends between 2 mipmaps (or uses the nearest mipmap if ProjectSettings.rendering/textures/default_filters/use_nearest_mipmap_filter is true) based on the angle between the surface and the camera view. This makes the texture look smooth from up close, and smooth from a distance. Anisotropic filtering improves texture quality on surfaces that are almost in line with the camera, but is slightly slower. The anisotropic filtering level can be changed by adjusting ProjectSettings.rendering/textures/default_filters/anisotropic_filtering_level.

Note: This texture filter is rarely useful in 2D projects. CANVAS_ITEM_TEXTURE_FILTER_LINEAR_WITH_MIPMAPS is usually more appropriate in this case.

CanvasItemTextureFilter CANVAS_ITEM_TEXTURE_FILTER_MAX = 7

Max value for CanvasItemTextureFilter enum.

---

enum CanvasItemTextureRepeat
CanvasItemTextureRepeat CANVAS_ITEM_TEXTURE_REPEAT_DEFAULT = 0

Uses the default repeat mode for this Viewport.

CanvasItemTextureRepeat CANVAS_ITEM_TEXTURE_REPEAT_DISABLED = 1

Disables textures repeating. Instead, when reading UVs outside the 0-1 range, the value will be clamped to the edge of the texture, resulting in a stretched out look at the borders of the texture.

CanvasItemTextureRepeat CANVAS_ITEM_TEXTURE_REPEAT_ENABLED = 2

Enables the texture to repeat when UV coordinates are outside the 0-1 range. If using one of the linear filtering modes, this can result in artifacts at the edges of a texture when the sampler filters across the edges of the texture.

CanvasItemTextureRepeat CANVAS_ITEM_TEXTURE_REPEAT_MIRROR = 3

Flip the texture when repeating so that the edge lines up instead of abruptly changing.

CanvasItemTextureRepeat CANVAS_ITEM_TEXTURE_REPEAT_MAX = 4

Max value for CanvasItemTextureRepeat enum.

---

enum CanvasGroupMode
CanvasGroupMode CANVAS_GROUP_MODE_DISABLED = 0

Child draws over parent and is not clipped.

CanvasGroupMode CANVAS_GROUP_MODE_CLIP_ONLY = 1

Parent is used for the purposes of clipping only. Child is clipped to the parent's visible area, parent is not drawn.

CanvasGroupMode CANVAS_GROUP_MODE_CLIP_AND_DRAW = 2

Parent is used for clipping child, but parent is also drawn underneath child as normal before clipping child to its visible area.

CanvasGroupMode CANVAS_GROUP_MODE_TRANSPARENT = 3

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

enum CanvasLightMode
CanvasLightMode CANVAS_LIGHT_MODE_POINT = 0

2D point light (see PointLight2D).

CanvasLightMode CANVAS_LIGHT_MODE_DIRECTIONAL = 1

2D directional (sun/moon) light (see DirectionalLight2D).

---

enum CanvasLightBlendMode
CanvasLightBlendMode CANVAS_LIGHT_BLEND_MODE_ADD = 0

Adds light color additive to the canvas.

CanvasLightBlendMode CANVAS_LIGHT_BLEND_MODE_SUB = 1

Adds light color subtractive to the canvas.

CanvasLightBlendMode CANVAS_LIGHT_BLEND_MODE_MIX = 2

The light adds color depending on transparency.

---

enum CanvasLightShadowFilter
CanvasLightShadowFilter CANVAS_LIGHT_FILTER_NONE = 0

Do not apply a filter to canvas light shadows.

CanvasLightShadowFilter CANVAS_LIGHT_FILTER_PCF5 = 1

Use PCF5 filtering to filter canvas light shadows.

CanvasLightShadowFilter CANVAS_LIGHT_FILTER_PCF13 = 2

Use PCF13 filtering to filter canvas light shadows.

CanvasLightShadowFilter CANVAS_LIGHT_FILTER_MAX = 3

Max value of the CanvasLightShadowFilter enum.

---

enum CanvasOccluderPolygonCullMode
CanvasOccluderPolygonCullMode CANVAS_OCCLUDER_POLYGON_CULL_DISABLED = 0

Culling of the canvas occluder is disabled.

CanvasOccluderPolygonCullMode CANVAS_OCCLUDER_POLYGON_CULL_CLOCKWISE = 1

Culling of the canvas occluder is clockwise.

CanvasOccluderPolygonCullMode CANVAS_OCCLUDER_POLYGON_CULL_COUNTER_CLOCKWISE = 2

Culling of the canvas occluder is counterclockwise.

---

enum GlobalShaderParameterType
GlobalShaderParameterType GLOBAL_VAR_TYPE_BOOL = 0

Boolean global shader parameter (global uniform bool ...).

GlobalShaderParameterType GLOBAL_VAR_TYPE_BVEC2 = 1

2-dimensional boolean vector global shader parameter (global uniform bvec2 ...).

GlobalShaderParameterType GLOBAL_VAR_TYPE_BVEC3 = 2

3-dimensional boolean vector global shader parameter (global uniform bvec3 ...).

GlobalShaderParameterType GLOBAL_VAR_TYPE_BVEC4 = 3

4-dimensional boolean vector global shader parameter (global uniform bvec4 ...).

GlobalShaderParameterType GLOBAL_VAR_TYPE_INT = 4

Integer global shader parameter (global uniform int ...).

GlobalShaderParameterType GLOBAL_VAR_TYPE_IVEC2 = 5

2-dimensional integer vector global shader parameter (global uniform ivec2 ...).

GlobalShaderParameterType GLOBAL_VAR_TYPE_IVEC3 = 6

3-dimensional integer vector global shader parameter (global uniform ivec3 ...).

GlobalShaderParameterType GLOBAL_VAR_TYPE_IVEC4 = 7

4-dimensional integer vector global shader parameter (global uniform ivec4 ...).

GlobalShaderParameterType GLOBAL_VAR_TYPE_RECT2I = 8

2-dimensional integer rectangle global shader parameter (global uniform ivec4 ...). Equivalent to GLOBAL_VAR_TYPE_IVEC4 in shader code, but exposed as a Rect2i in the editor UI.

GlobalShaderParameterType GLOBAL_VAR_TYPE_UINT = 9

Unsigned integer global shader parameter (global uniform uint ...).

GlobalShaderParameterType GLOBAL_VAR_TYPE_UVEC2 = 10

2-dimensional unsigned integer vector global shader parameter (global uniform uvec2 ...).

GlobalShaderParameterType GLOBAL_VAR_TYPE_UVEC3 = 11

3-dimensional unsigned integer vector global shader parameter (global uniform uvec3 ...).

GlobalShaderParameterType GLOBAL_VAR_TYPE_UVEC4 = 12

4-dimensional unsigned integer vector global shader parameter (global uniform uvec4 ...).

GlobalShaderParameterType GLOBAL_VAR_TYPE_FLOAT = 13

Single-precision floating-point global shader parameter (global uniform float ...).

GlobalShaderParameterType GLOBAL_VAR_TYPE_VEC2 = 14

2-dimensional floating-point vector global shader parameter (global uniform vec2 ...).

GlobalShaderParameterType GLOBAL_VAR_TYPE_VEC3 = 15

3-dimensional floating-point vector global shader parameter (global uniform vec3 ...).

GlobalShaderParameterType GLOBAL_VAR_TYPE_VEC4 = 16

4-dimensional floating-point vector global shader parameter (global uniform vec4 ...).

GlobalShaderParameterType GLOBAL_VAR_TYPE_COLOR = 17

Color global shader parameter (global uniform vec4 ...). Equivalent to GLOBAL_VAR_TYPE_VEC4 in shader code, but exposed as a Color in the editor UI.

GlobalShaderParameterType GLOBAL_VAR_TYPE_RECT2 = 18

2-dimensional floating-point rectangle global shader parameter (global uniform vec4 ...). Equivalent to GLOBAL_VAR_TYPE_VEC4 in shader code, but exposed as a Rect2 in the editor UI.

GlobalShaderParameterType GLOBAL_VAR_TYPE_MAT2 = 19

2×2 matrix global shader parameter (global uniform mat2 ...). Exposed as a PackedInt32Array in the editor UI.

GlobalShaderParameterType GLOBAL_VAR_TYPE_MAT3 = 20

3×3 matrix global shader parameter (global uniform mat3 ...). Exposed as a Basis in the editor UI.

GlobalShaderParameterType GLOBAL_VAR_TYPE_MAT4 = 21

4×4 matrix global shader parameter (global uniform mat4 ...). Exposed as a Projection in the editor UI.

GlobalShaderParameterType GLOBAL_VAR_TYPE_TRANSFORM_2D = 22

2-dimensional transform global shader parameter (global uniform mat2x3 ...). Exposed as a Transform2D in the editor UI.

GlobalShaderParameterType GLOBAL_VAR_TYPE_TRANSFORM = 23

3-dimensional transform global shader parameter (global uniform mat3x4 ...). Exposed as a Transform3D in the editor UI.

GlobalShaderParameterType GLOBAL_VAR_TYPE_SAMPLER2D = 24

2D sampler global shader parameter (global uniform sampler2D ...). Exposed as a Texture2D in the editor UI.

GlobalShaderParameterType GLOBAL_VAR_TYPE_SAMPLER2DARRAY = 25

2D sampler array global shader parameter (global uniform sampler2DArray ...). Exposed as a Texture2DArray in the editor UI.

GlobalShaderParameterType GLOBAL_VAR_TYPE_SAMPLER3D = 26

3D sampler global shader parameter (global uniform sampler3D ...). Exposed as a Texture3D in the editor UI.

GlobalShaderParameterType GLOBAL_VAR_TYPE_SAMPLERCUBE = 27

Cubemap sampler global shader parameter (global uniform samplerCube ...). Exposed as a Cubemap in the editor UI.

GlobalShaderParameterType GLOBAL_VAR_TYPE_SAMPLEREXT = 28

External sampler global shader parameter (global uniform samplerExternalOES ...). Exposed as an ExternalTexture in the editor UI.

GlobalShaderParameterType GLOBAL_VAR_TYPE_MAX = 29

Represents the size of the GlobalShaderParameterType enum.

---

enum RenderingInfo
RenderingInfo RENDERING_INFO_TOTAL_OBJECTS_IN_FRAME = 0

Number of objects rendered in the current 3D scene. This varies depending on camera position and rotation.

RenderingInfo RENDERING_INFO_TOTAL_PRIMITIVES_IN_FRAME = 1

Number of points, lines, or triangles rendered in the current 3D scene. This varies depending on camera position and rotation.

RenderingInfo RENDERING_INFO_TOTAL_DRAW_CALLS_IN_FRAME = 2

Number of draw calls performed to render in the current 3D scene. This varies depending on camera position and rotation.

RenderingInfo RENDERING_INFO_TEXTURE_MEM_USED = 3

Texture memory used (in bytes).

RenderingInfo RENDERING_INFO_BUFFER_MEM_USED = 4

Buffer memory used (in bytes). This includes vertex data, uniform buffers, and many miscellaneous buffer types used internally.

RenderingInfo RENDERING_INFO_VIDEO_MEM_USED = 5

Video memory used (in bytes). When using the Forward+ or Mobile renderers, this is always greater than the sum of RENDERING_INFO_TEXTURE_MEM_USED and RENDERING_INFO_BUFFER_MEM_USED, since there is miscellaneous data not accounted for by those two metrics. When using the Compatibility renderer, this is equal to the sum of RENDERING_INFO_TEXTURE_MEM_USED and RENDERING_INFO_BUFFER_MEM_USED.

RenderingInfo RENDERING_INFO_PIPELINE_COMPILATIONS_CANVAS = 6

Number of pipeline compilations that were triggered by the 2D canvas renderer.

RenderingInfo RENDERING_INFO_PIPELINE_COMPILATIONS_MESH = 7

Number of pipeline compilations that were triggered by loading meshes. These compilations will show up as longer loading times the first time a user runs the game and the pipeline is required.

RenderingInfo RENDERING_INFO_PIPELINE_COMPILATIONS_SURFACE = 8

Number of pipeline compilations that were triggered by building the surface cache before rendering the scene. These compilations will show up as a stutter when loading a scene the first time a user runs the game and the pipeline is required.

RenderingInfo RENDERING_INFO_PIPELINE_COMPILATIONS_DRAW = 9

Number of pipeline compilations that were triggered while drawing the scene. These compilations will show up as stutters during gameplay the first time a user runs the game and the pipeline is required.

RenderingInfo RENDERING_INFO_PIPELINE_COMPILATIONS_SPECIALIZATION = 10

Number of pipeline compilations that were triggered to optimize the current scene. These compilations are done in the background and should not cause any stutters whatsoever.

---

enum PipelineSource
PipelineSource PIPELINE_SOURCE_CANVAS = 0

Pipeline compilation that was triggered by the 2D canvas renderer.

PipelineSource PIPELINE_SOURCE_MESH = 1

Pipeline compilation that was triggered by loading a mesh.

PipelineSource PIPELINE_SOURCE_SURFACE = 2

Pipeline compilation that was triggered by building the surface cache before rendering the scene.

PipelineSource PIPELINE_SOURCE_DRAW = 3

Pipeline compilation that was triggered while drawing the scene.

PipelineSource PIPELINE_SOURCE_SPECIALIZATION = 4

Pipeline compilation that was triggered to optimize the current scene.

PipelineSource PIPELINE_SOURCE_MAX = 5

Represents the size of the PipelineSource enum.

---

enum SplashStretchMode
SplashStretchMode SPLASH_STRETCH_MODE_DISABLED = 0

No stretching is applied.

SplashStretchMode SPLASH_STRETCH_MODE_KEEP = 1

Stretches image to fullscreen while preserving aspect ratio.

SplashStretchMode SPLASH_STRETCH_MODE_KEEP_WIDTH = 2

Stretches the height of the image based on the width of the screen.

SplashStretchMode SPLASH_STRETCH_MODE_KEEP_HEIGHT = 3

Stretches the width of the image based on the height of the screen.

SplashStretchMode SPLASH_STRETCH_MODE_COVER = 4

Stretches the image to cover the entire screen while preserving aspect ratio.

SplashStretchMode SPLASH_STRETCH_MODE_IGNORE = 5

Stretches the image to cover the entire screen but doesn't preserve aspect ratio.

---

enum Features
Features FEATURE_SHADERS = 0

Deprecated: This constant has not been used since Godot 3.0.

Features FEATURE_MULTITHREADED = 1

Deprecated: This constant has not been used since Godot 3.0.

---

## Constants

NO_INDEX_ARRAY = -1 

Marks an error that shows that the index array is empty.

ARRAY_WEIGHTS_SIZE = 4 

Number of weights/bones per vertex.

CANVAS_ITEM_Z_MIN = -4096 

The minimum Z-layer for canvas items.

CANVAS_ITEM_Z_MAX = 4096 

The maximum Z-layer for canvas items.

CANVAS_LAYER_MIN = -2147483648 

The minimum canvas layer.

CANVAS_LAYER_MAX = 2147483647 

The maximum canvas layer.

MAX_GLOW_LEVELS = 7 

The maximum number of glow levels that can be used with the glow post-processing effect.

MAX_CURSORS = 8 

Deprecated: This constant is not used by the engine.

MAX_2D_DIRECTIONAL_LIGHTS = 8 

The maximum number of directional lights that can be rendered at a given time in 2D.

MAX_MESH_SURFACES = 256 

The maximum number of surfaces a mesh can have.

MATERIAL_RENDER_PRIORITY_MIN = -128 

The minimum renderpriority of all materials.

MATERIAL_RENDER_PRIORITY_MAX = 127 

The maximum renderpriority of all materials.

ARRAY_CUSTOM_COUNT = 4 

The number of custom data arrays available (ARRAY_CUSTOM0, ARRAY_CUSTOM1, ARRAY_CUSTOM2, ARRAY_CUSTOM3).

PARTICLES_EMIT_FLAG_POSITION = 1 

Particle starts at the specified position.

PARTICLES_EMIT_FLAG_ROTATION_SCALE = 2 

Particle starts with specified rotation and scale.

PARTICLES_EMIT_FLAG_VELOCITY = 4 

Particle starts with the specified velocity vector, which defines the emission direction and speed.

PARTICLES_EMIT_FLAG_COLOR = 8 

Particle starts with specified color.

PARTICLES_EMIT_FLAG_CUSTOM = 16 

Particle starts with specified CUSTOM data.

---

## Property Descriptions

bool render_loop_enabled 

- void set_render_loop_enabled(value: bool)
- bool is_render_loop_enabled()

If false, disables rendering completely, but the engine logic is still being processed. You can call force_draw() to draw a frame even with rendering disabled.

---

## Method Descriptions

RID area_light_create() 

Creates a new area light and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID can be used in most light_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

To place in a scene, attach this area light to an instance using instance_set_base() using the returned RID.

Note: The equivalent node is AreaLight3D.

---

Array[Image] bake_render_uv2(base: RID, material_overrides: Array[RID], image_size: Vector2i) 

Bakes the material data of the Mesh passed in the base parameter with optional material_overrides to a set of Images of size image_size. Returns an array of Images containing material properties as specified in BakeChannels.

---

void call_on_render_thread(callable: Callable) 

As the RenderingServer actual logic may run on a separate thread, accessing its internals from the main (or any other) thread will result in errors. To make it easier to run code that can safely access the rendering internals (such as RenderingDevice and similar RD classes), push a callable via this function so it will be executed on the render thread.

---

RID camera_attributes_create() 

Creates a camera attributes object and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all camera_attributes_ RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

Note: The equivalent resource is CameraAttributes.

---

void camera_attributes_set_auto_exposure(camera_attributes: RID, enable: bool, min_sensitivity: float, max_sensitivity: float, speed: float, scale: float) 

Sets the parameters to use with the auto-exposure effect. These parameters take on the same meaning as their counterparts in CameraAttributes and CameraAttributesPractical.

---

void camera_attributes_set_dof_blur(camera_attributes: RID, far_enable: bool, far_distance: float, far_transition: float, near_enable: bool, near_distance: float, near_transition: float, amount: float) 

Sets the parameters to use with the DOF blur effect. These parameters take on the same meaning as their counterparts in CameraAttributesPractical.

---

void camera_attributes_set_dof_blur_bokeh_shape(shape: DOFBokehShape) 

Sets the shape of the DOF bokeh pattern to shape. Different shapes may be used to achieve artistic effect, or to meet performance targets.

---

void camera_attributes_set_dof_blur_quality(quality: DOFBlurQuality, use_jitter: bool) 

Sets the quality level of the DOF blur effect to quality. use_jitter can be used to jitter samples taken during the blur pass to hide artifacts at the cost of looking more fuzzy.

---

void camera_attributes_set_exposure(camera_attributes: RID, multiplier: float, normalization: float) 

Sets the exposure values that will be used by the renderers. The normalization amount is used to bake a given Exposure Value (EV) into rendering calculations to reduce the dynamic range of the scene.

The normalization factor can be calculated from exposure value (EV100) as follows:

```gdscript
func get_exposure_normalization(ev100: float):
    return 1.0 / (pow(2.0, ev100) * 1.2)
```

The exposure value can be calculated from aperture (in f-stops), shutter speed (in seconds), and sensitivity (in ISO) as follows:

```gdscript
func get_exposure(aperture: float, shutter_speed: float, sensitivity: float):
    return log((aperture * aperture) / shutter_speed * (100.0 / sensitivity)) / log(2)
```

---

RID camera_create() 

Creates a 3D camera and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all camera_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

Note: The equivalent node is Camera3D.

---

void camera_set_camera_attributes(camera: RID, effects: RID) 

Sets the camera_attributes created with camera_attributes_create() to the given camera.

---

void camera_set_compositor(camera: RID, compositor: RID) 

Sets the compositor used by this camera. Equivalent to Camera3D.compositor.

---

void camera_set_cull_mask(camera: RID, layers: int) 

Sets the cull mask associated with this camera. The cull mask describes which 3D layers are rendered by this camera. Equivalent to Camera3D.cull_mask.

---

void camera_set_environment(camera: RID, env: RID) 

Sets the environment used by this camera. Equivalent to Camera3D.environment.

---

void camera_set_frustum(camera: RID, size: float, offset: Vector2, z_near: float, z_far: float) 

Sets camera to use frustum projection. This mode allows adjusting the offset argument to create "tilted frustum" effects.

---

void camera_set_orthogonal(camera: RID, size: float, z_near: float, z_far: float) 

Sets camera to use orthogonal projection, also known as orthographic projection. Objects remain the same size on the screen no matter how far away they are.

---

void camera_set_perspective(camera: RID, fovy_degrees: float, z_near: float, z_far: float) 

Sets camera to use perspective projection. Objects on the screen becomes smaller when they are far away.

---

void camera_set_transform(camera: RID, transform: Transform3D) 

Sets Transform3D of camera.

---

void camera_set_use_vertical_aspect(camera: RID, enable: bool) 

If true, preserves the horizontal aspect ratio which is equivalent to Camera3D.KEEP_WIDTH. If false, preserves the vertical aspect ratio which is equivalent to Camera3D.KEEP_HEIGHT.

---

RID canvas_create() 

Creates a canvas and returns the assigned RID. It can be accessed with the RID that is returned. This RID will be used in all canvas_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

Canvas has no Resource or Node equivalent.

---

void canvas_item_add_animation_slice(item: RID, animation_length: float, slice_begin: float, slice_end: float, offset: float = 0.0) 

Subsequent drawing commands will be ignored unless they fall within the specified animation slice. This is a faster way to implement animations that loop on background rather than redrawing constantly.

---

void canvas_item_add_circle(item: RID, pos: Vector2, radius: float, color: Color, antialiased: bool = false) 

Draws a circle on the CanvasItem pointed to by the item RID. See also CanvasItem.draw_circle().

---

void canvas_item_add_clip_ignore(item: RID, ignore: bool) 

If ignore is true, ignore clipping on items drawn with this canvas item until this is called again with ignore set to false.

---

void canvas_item_add_ellipse(item: RID, pos: Vector2, major: float, minor: float, color: Color, antialiased: bool = false) 

Draws an ellipse with semi-major axis major and semi-minor axis minor on the CanvasItem pointed to by the item RID. See also CanvasItem.draw_ellipse().

---

void canvas_item_add_lcd_texture_rect_region(item: RID, rect: Rect2, texture: RID, src_rect: Rect2, modulate: Color) 

See also CanvasItem.draw_lcd_texture_rect_region().

---

void canvas_item_add_line(item: RID, from: Vector2, to: Vector2, color: Color, width: float = -1.0, antialiased: bool = false) 

Draws a line on the CanvasItem pointed to by the item RID. See also CanvasItem.draw_line().

---

void canvas_item_add_mesh(item: RID, mesh: RID, transform: Transform2D = Transform2D(1, 0, 0, 1, 0, 0), modulate: Color = Color(1, 1, 1, 1), texture: RID = RID()) 

Draws a mesh created with mesh_create() with given transform, modulate color, and texture. This is used internally by MeshInstance2D.

---

void canvas_item_add_msdf_texture_rect_region(item: RID, rect: Rect2, texture: RID, src_rect: Rect2, modulate: Color = Color(1, 1, 1, 1), outline_size: int = 0, px_range: float = 1.0, scale: float = 1.0) 

See also CanvasItem.draw_msdf_texture_rect_region().

---

void canvas_item_add_multiline(item: RID, points: PackedVector2Array, colors: PackedColorArray, width: float = -1.0, antialiased: bool = false) 

Draws a 2D multiline on the CanvasItem pointed to by the item RID. See also CanvasItem.draw_multiline() and CanvasItem.draw_multiline_colors().

---

void canvas_item_add_multimesh(item: RID, mesh: RID, texture: RID = RID()) 

Draws a 2D MultiMesh on the CanvasItem pointed to by the item RID. See also CanvasItem.draw_multimesh().

---

void canvas_item_add_nine_patch(item: RID, rect: Rect2, source: Rect2, texture: RID, topleft: Vector2, bottomright: Vector2, x_axis_mode: NinePatchAxisMode = 0, y_axis_mode: NinePatchAxisMode = 0, draw_center: bool = true, modulate: Color = Color(1, 1, 1, 1)) 

Draws a nine-patch rectangle on the CanvasItem pointed to by the item RID.

---

void canvas_item_add_particles(item: RID, particles: RID, texture: RID) 

Draws particles on the CanvasItem pointed to by the item RID.

---

void canvas_item_add_polygon(item: RID, points: PackedVector2Array, colors: PackedColorArray, uvs: PackedVector2Array = PackedVector2Array(), texture: RID = RID()) 

Draws a 2D polygon on the CanvasItem pointed to by the item RID. If you need more flexibility (such as being able to use bones), use canvas_item_add_triangle_array() instead. See also CanvasItem.draw_polygon().

Note: If you frequently redraw the same polygon with a large number of vertices, consider pre-calculating the triangulation with Geometry2D.triangulate_polygon() and using CanvasItem.draw_mesh(), CanvasItem.draw_multimesh(), or canvas_item_add_triangle_array().

---

void canvas_item_add_polyline(item: RID, points: PackedVector2Array, colors: PackedColorArray, width: float = -1.0, antialiased: bool = false) 

Draws a 2D polyline on the CanvasItem pointed to by the item RID. See also CanvasItem.draw_polyline() and CanvasItem.draw_polyline_colors().

---

void canvas_item_add_primitive(item: RID, points: PackedVector2Array, colors: PackedColorArray, uvs: PackedVector2Array, texture: RID) 

Draws a 2D primitive on the CanvasItem pointed to by the item RID. See also CanvasItem.draw_primitive().

---

void canvas_item_add_rect(item: RID, rect: Rect2, color: Color, antialiased: bool = false) 

Draws a rectangle on the CanvasItem pointed to by the item RID. See also CanvasItem.draw_rect().

---

void canvas_item_add_set_transform(item: RID, transform: Transform2D) 

Sets a Transform2D that will be used to transform subsequent canvas item commands.

---

void canvas_item_add_texture_rect(item: RID, rect: Rect2, texture: RID, tile: bool = false, modulate: Color = Color(1, 1, 1, 1), transpose: bool = false) 

Draws a 2D textured rectangle on the CanvasItem pointed to by the item RID. See also CanvasItem.draw_texture_rect() and Texture2D.draw_rect().

---

void canvas_item_add_texture_rect_region(item: RID, rect: Rect2, texture: RID, src_rect: Rect2, modulate: Color = Color(1, 1, 1, 1), transpose: bool = false, clip_uv: bool = true) 

Draws the specified region of a 2D textured rectangle on the CanvasItem pointed to by the item RID. See also CanvasItem.draw_texture_rect_region() and Texture2D.draw_rect_region().

---

void canvas_item_add_triangle_array(item: RID, indices: PackedInt32Array, points: PackedVector2Array, colors: PackedColorArray, uvs: PackedVector2Array = PackedVector2Array(), bones: PackedInt32Array = PackedInt32Array(), weights: PackedFloat32Array = PackedFloat32Array(), texture: RID = RID(), count: int = -1) 

Draws a triangle array on the CanvasItem pointed to by the item RID. This is internally used by Line2D and StyleBoxFlat for rendering. canvas_item_add_triangle_array() is highly flexible, but more complex to use than canvas_item_add_polygon().

Note: If count is set to a non-negative value, only the first count * 3 indices (corresponding to count triangles) will be drawn. Otherwise, all indices are drawn.

---

void canvas_item_attach_skeleton(item: RID, skeleton: RID) 

Attaches a skeleton to the CanvasItem. Removes the previous skeleton.

---

void canvas_item_clear(item: RID) 

Clears the CanvasItem and removes all commands in it.

---

RID canvas_item_create() 

Creates a new CanvasItem instance and returns its RID. It can be accessed with the RID that is returned. This RID will be used in all canvas_item_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

Note: The equivalent node is CanvasItem.

---

Variant canvas_item_get_instance_shader_parameter(instance: RID, parameter: StringName) const 

Returns the value of the per-instance shader uniform from the specified canvas item instance. Equivalent to CanvasItem.get_instance_shader_parameter().

---

Variant canvas_item_get_instance_shader_parameter_default_value(instance: RID, parameter: StringName) const 

Returns the default value of the per-instance shader uniform from the specified canvas item instance. Equivalent to CanvasItem.get_instance_shader_parameter().

---

Array[Dictionary] canvas_item_get_instance_shader_parameter_list(instance: RID) const 

Returns a dictionary of per-instance shader uniform names of the per-instance shader uniform from the specified canvas item instance.

The returned dictionary is in PropertyInfo format, with the keys name, class_name, type, hint, hint_string, and usage.

---

void canvas_item_reset_physics_interpolation(item: RID) 

Prevents physics interpolation for the current physics tick.

This is useful when moving a canvas item to a new location, to give an instantaneous change rather than interpolation from the previous location.

---

void canvas_item_set_canvas_group_mode(item: RID, mode: CanvasGroupMode, clear_margin: float = 5.0, fit_empty: bool = false, fit_margin: float = 0.0, blur_mipmaps: bool = false) 

Sets the canvas group mode used during 2D rendering for the canvas item specified by the item RID. For faster but more limited clipping, use canvas_item_set_clip() instead.

Note: The equivalent node functionality is found in CanvasGroup and CanvasItem.clip_children.

---

void canvas_item_set_clip(item: RID, clip: bool) 

If clip is true, makes the canvas item specified by the item RID not draw anything outside of its rect's coordinates. This clipping is fast, but works only with axis-aligned rectangles. This means that rotation is ignored by the clipping rectangle. For more advanced clipping shapes, use canvas_item_set_canvas_group_mode() instead.

Note: The equivalent node functionality is found in Label.clip_text, RichTextLabel (always enabled) and more.

---

void canvas_item_set_copy_to_backbuffer(item: RID, enabled: bool, rect: Rect2) 

Sets the CanvasItem to copy a rect to the backbuffer.

---

void canvas_item_set_custom_rect(item: RID, use_custom_rect: bool, rect: Rect2 = Rect2(0, 0, 0, 0)) 

If use_custom_rect is true, sets the custom visibility rectangle (used for culling) to rect for the canvas item specified by item. Setting a custom visibility rect can reduce CPU load when drawing lots of 2D instances. If use_custom_rect is false, automatically computes a visibility rectangle based on the canvas item's draw commands.

---

void canvas_item_set_default_texture_filter(item: RID, filter: CanvasItemTextureFilter) 

Sets the default texture filter mode for the canvas item specified by the item RID. Equivalent to CanvasItem.texture_filter.

---

void canvas_item_set_default_texture_repeat(item: RID, repeat: CanvasItemTextureRepeat) 

Sets the default texture repeat mode for the canvas item specified by the item RID. Equivalent to CanvasItem.texture_repeat.

---

void canvas_item_set_distance_field_mode(item: RID, enabled: bool) 

If enabled is true, enables multichannel signed distance field rendering mode for the canvas item specified by the item RID. This is meant to be used for font rendering, or with specially generated images using msdfgen [https://github.com/Chlumsky/msdfgen].

---

void canvas_item_set_draw_behind_parent(item: RID, enabled: bool) 

If enabled is true, draws the canvas item specified by the item RID behind its parent. Equivalent to CanvasItem.show_behind_parent.

---

void canvas_item_set_draw_index(item: RID, index: int) 

Sets the index for the CanvasItem.

---

void canvas_item_set_instance_shader_parameter(instance: RID, parameter: StringName, value: Variant) 

Sets the per-instance shader uniform on the specified canvas item instance. Equivalent to CanvasItem.set_instance_shader_parameter().

---

void canvas_item_set_interpolated(item: RID, interpolated: bool) 

If interpolated is true, turns on physics interpolation for the canvas item.

---

void canvas_item_set_light_mask(item: RID, mask: int) 

Sets the light mask for the canvas item specified by the item RID. Equivalent to CanvasItem.light_mask.

---

void canvas_item_set_material(item: RID, material: RID) 

Sets a new material to the canvas item specified by the item RID. Equivalent to CanvasItem.material.

---

void canvas_item_set_modulate(item: RID, color: Color) 

Multiplies the color of the canvas item specified by the item RID, while affecting its children. See also canvas_item_set_self_modulate(). Equivalent to CanvasItem.modulate.

---

void canvas_item_set_parent(item: RID, parent: RID) 

Sets a parent CanvasItem to the CanvasItem. The item will inherit transform, modulation and visibility from its parent, like CanvasItem nodes in the scene tree.

---

void canvas_item_set_self_modulate(item: RID, color: Color) 

Multiplies the color of the canvas item specified by the item RID, without affecting its children. See also canvas_item_set_modulate(). Equivalent to CanvasItem.self_modulate.

---

void canvas_item_set_sort_children_by_y(item: RID, enabled: bool) 

If enabled is true, child nodes with the lowest Y position are drawn before those with a higher Y position. Y-sorting only affects children that inherit from the canvas item specified by the item RID, not the canvas item itself. Equivalent to CanvasItem.y_sort_enabled.

---

void canvas_item_set_transform(item: RID, transform: Transform2D) 

Sets the transform of the canvas item specified by the item RID. This affects where and how the item will be drawn. Child canvas items' transforms are multiplied by their parent's transform. Equivalent to Node2D.transform.

---

void canvas_item_set_use_parent_material(item: RID, enabled: bool) 

Sets if the CanvasItem uses its parent's material.

---

void canvas_item_set_visibility_layer(item: RID, visibility_layer: int) 

Sets the rendering visibility layer associated with this CanvasItem. Only Viewport nodes with a matching rendering mask will render this CanvasItem.

---

void canvas_item_set_visibility_notifier(item: RID, enable: bool, area: Rect2, enter_callable: Callable, exit_callable: Callable) 

Sets the given CanvasItem as visibility notifier. area defines the area of detecting visibility. enter_callable is called when the CanvasItem enters the screen, exit_callable is called when the CanvasItem exits the screen. If enable is false, the item will no longer function as notifier.

This method can be used to manually mimic VisibleOnScreenNotifier2D.

---

void canvas_item_set_visible(item: RID, visible: bool) 

Sets the visibility of the CanvasItem.

---

void canvas_item_set_z_as_relative_to_parent(item: RID, enabled: bool) 

If this is enabled, the Z index of the parent will be added to the children's Z index.

---

void canvas_item_set_z_index(item: RID, z_index: int) 

Sets the CanvasItem's Z index, i.e. its draw order (lower indexes are drawn first).

---

void canvas_item_transform_physics_interpolation(item: RID, transform: Transform2D) 

Transforms both the current and previous stored transform for a canvas item.

This allows transforming a canvas item without creating a "glitch" in the interpolation, which is particularly useful for large worlds utilizing a shifting origin.

---

void canvas_light_attach_to_canvas(light: RID, canvas: RID) 

Attaches the canvas light to the canvas. Removes it from its previous canvas.

---

RID canvas_light_create() 

Creates a canvas light and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all canvas_light_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

Note: The equivalent node is Light2D.

---

void canvas_light_occluder_attach_to_canvas(occluder: RID, canvas: RID) 

Attaches a light occluder to the canvas. Removes it from its previous canvas.

---

RID canvas_light_occluder_create() 

Creates a light occluder and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all canvas_light_occluder_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

Note: The equivalent node is LightOccluder2D.

---

void canvas_light_occluder_reset_physics_interpolation(occluder: RID) 

Prevents physics interpolation for the current physics tick.

This is useful when moving an occluder to a new location, to give an instantaneous change rather than interpolation from the previous location.

---

void canvas_light_occluder_set_as_sdf_collision(occluder: RID, enable: bool) 

Enables or disables using the light occluder as a signed distance field for 2D particle collision.

---

void canvas_light_occluder_set_enabled(occluder: RID, enabled: bool) 

Enables or disables light occluder.

---

void canvas_light_occluder_set_interpolated(occluder: RID, interpolated: bool) 

If interpolated is true, turns on physics interpolation for the light occluder.

---

void canvas_light_occluder_set_light_mask(occluder: RID, mask: int) 

The light mask. See LightOccluder2D for more information on light masks.

---

void canvas_light_occluder_set_polygon(occluder: RID, polygon: RID) 

Sets a light occluder's polygon.

---

void canvas_light_occluder_set_transform(occluder: RID, transform: Transform2D) 

Sets a light occluder's Transform2D.

---

void canvas_light_occluder_transform_physics_interpolation(occluder: RID, transform: Transform2D) 

Transforms both the current and previous stored transform for a light occluder.

This allows transforming an occluder without creating a "glitch" in the interpolation, which is particularly useful for large worlds utilizing a shifting origin.

---

void canvas_light_reset_physics_interpolation(light: RID) 

Prevents physics interpolation for the current physics tick.

This is useful when moving a canvas item to a new location, to give an instantaneous change rather than interpolation from the previous location.

---

void canvas_light_set_blend_mode(light: RID, mode: CanvasLightBlendMode) 

Sets the blend mode for the given canvas light to mode. Equivalent to Light2D.blend_mode.

---

void canvas_light_set_color(light: RID, color: Color) 

Sets the color for a light.

---

void canvas_light_set_enabled(light: RID, enabled: bool) 

Enables or disables a canvas light.

---

void canvas_light_set_energy(light: RID, energy: float) 

Sets a canvas light's energy.

---

void canvas_light_set_height(light: RID, height: float) 

Sets a canvas light's height.

---

void canvas_light_set_interpolated(light: RID, interpolated: bool) 

If interpolated is true, turns on physics interpolation for the canvas light.

---

void canvas_light_set_item_cull_mask(light: RID, mask: int) 

The light mask. See LightOccluder2D for more information on light masks.

---

void canvas_light_set_item_shadow_cull_mask(light: RID, mask: int) 

The binary mask used to determine which layers this canvas light's shadows affects. See LightOccluder2D for more information on light masks.

---

void canvas_light_set_layer_range(light: RID, min_layer: int, max_layer: int) 

The layer range that gets rendered with this light.

---

void canvas_light_set_mode(light: RID, mode: CanvasLightMode) 

Sets the mode of the canvas light.

---

void canvas_light_set_shadow_color(light: RID, color: Color) 

Sets the color of the canvas light's shadow.

---

void canvas_light_set_shadow_enabled(light: RID, enabled: bool) 

Enables or disables the canvas light's shadow.

---

void canvas_light_set_shadow_filter(light: RID, filter: CanvasLightShadowFilter) 

Sets the canvas light's shadow's filter.

---

void canvas_light_set_shadow_smooth(light: RID, smooth: float) 

Smoothens the shadow. The lower, the smoother.

---

void canvas_light_set_texture(light: RID, texture: RID) 

Sets the texture to be used by a PointLight2D. Equivalent to PointLight2D.texture.

---

void canvas_light_set_texture_offset(light: RID, offset: Vector2) 

Sets the offset of a PointLight2D's texture. Equivalent to PointLight2D.offset.

---

void canvas_light_set_texture_scale(light: RID, scale: float) 

Sets the scale factor of a PointLight2D's texture. Equivalent to PointLight2D.texture_scale.

---

void canvas_light_set_transform(light: RID, transform: Transform2D) 

Sets the canvas light's Transform2D.

---

void canvas_light_set_z_range(light: RID, min_z: int, max_z: int) 

Sets the Z range of objects that will be affected by this light. Equivalent to Light2D.range_z_min and Light2D.range_z_max.

---

void canvas_light_transform_physics_interpolation(light: RID, transform: Transform2D) 

Transforms both the current and previous stored transform for a canvas light.

This allows transforming a light without creating a "glitch" in the interpolation, which is particularly useful for large worlds utilizing a shifting origin.

---

RID canvas_occluder_polygon_create() 

Creates a new light occluder polygon and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all canvas_occluder_polygon_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

Note: The equivalent resource is OccluderPolygon2D.

---

void canvas_occluder_polygon_set_cull_mode(occluder_polygon: RID, mode: CanvasOccluderPolygonCullMode) 

Sets an occluder polygon's cull mode.

---

void canvas_occluder_polygon_set_shape(occluder_polygon: RID, shape: PackedVector2Array, closed: bool) 

Sets the shape of the occluder polygon.

---

void canvas_set_disable_scale(disable: bool) 

If disable is true, makes 2D rendering ignore the canvas scale defined for each canvas layer. This affects CanvasLayers with the CanvasLayer.follow_viewport_enabled property set to true.

In the editor, this is set to true by default, and set to false when View > Preview Canvas Scale is enabled at the top of the 2D editor viewport.

Note: Setting this to true does not impact the behavior of CanvasLayer.scale, Node2D.scale, or Control.scale.

---

void canvas_set_item_mirroring(canvas: RID, item: RID, mirroring: Vector2) 

A copy of the canvas item will be drawn with a local offset of the mirroring.

Note: This is equivalent to calling canvas_set_item_repeat() like canvas_set_item_repeat(item, mirroring, 1), with an additional check ensuring canvas is a parent of item.

---

void canvas_set_item_repeat(item: RID, repeat_size: Vector2, repeat_times: int) 

A copy of the canvas item will be drawn with a local offset of the repeat_size by the number of times of the repeat_times. As the repeat_times increases, the copies will spread away from the origin texture.

---

void canvas_set_modulate(canvas: RID, color: Color) 

Modulates all colors in the given canvas.

---

void canvas_set_shadow_texture_size(size: int) 

Sets the ProjectSettings.rendering/2d/shadow_atlas/size to use for Light2D shadow rendering (in pixels). The value is rounded up to the nearest power of 2.

---

RID canvas_texture_create() 

Creates a canvas texture and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all canvas_texture_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method. See also texture_2d_create().

Note: The equivalent resource is CanvasTexture and is only meant to be used in 2D rendering, not 3D.

---

void canvas_texture_set_channel(canvas_texture: RID, channel: CanvasTextureChannel, texture: RID) 

Sets the channel's texture for the canvas texture specified by the canvas_texture RID. Equivalent to CanvasTexture.diffuse_texture, CanvasTexture.normal_texture and CanvasTexture.specular_texture.

---

void canvas_texture_set_shading_parameters(canvas_texture: RID, base_color: Color, shininess: float) 

Sets the base_color and shininess to use for the canvas texture specified by the canvas_texture RID. Equivalent to CanvasTexture.specular_color and CanvasTexture.specular_shininess.

---

void canvas_texture_set_texture_filter(canvas_texture: RID, filter: CanvasItemTextureFilter) 

Sets the texture filter mode to use for the canvas texture specified by the canvas_texture RID.

---

void canvas_texture_set_texture_repeat(canvas_texture: RID, repeat: CanvasItemTextureRepeat) 

Sets the texture repeat mode to use for the canvas texture specified by the canvas_texture RID.

---

RID compositor_create() 

Creates a new compositor and adds it to the RenderingServer. It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

---

RID compositor_effect_create() 

Creates a new rendering effect and adds it to the RenderingServer. It can be accessed with the RID that is returned.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

---

void compositor_effect_set_callback(effect: RID, callback_type: CompositorEffectCallbackType, callback: Callable) 

Sets the callback type (callback_type) and callback method(callback) for this rendering effect.

---

void compositor_effect_set_enabled(effect: RID, enabled: bool) 

Enables/disables this rendering effect.

---

void compositor_effect_set_flag(effect: RID, flag: CompositorEffectFlags, set: bool) 

Sets the flag (flag) for this rendering effect to true or false (set).

---

void compositor_set_compositor_effects(compositor: RID, effects: Array[RID]) 

Sets the compositor effects for the specified compositor RID. effects should be an array containing RIDs created with compositor_effect_create().

---

RenderingDevice create_local_rendering_device() const 

Creates a RenderingDevice that can be used to do draw and compute operations on a separate thread. Cannot draw to the screen nor share data with the global RenderingDevice.

Note: When using the OpenGL rendering driver or when running in headless mode, this function always returns null.

---

Rect2 debug_canvas_item_get_rect(item: RID) 

Returns the bounding rectangle for a canvas item in local space, as calculated by the renderer. This bound is used internally for culling.

Warning: This function is intended for debugging in the editor, and will pass through and return a zero Rect2 in exported projects.

---

RID decal_create() 

Creates a decal and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all decal_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

To place in a scene, attach this decal to an instance using instance_set_base() using the returned RID.

Note: The equivalent node is Decal.

---

void decal_set_albedo_mix(decal: RID, albedo_mix: float) 

Sets the albedo_mix in the decal specified by the decal RID. Equivalent to Decal.albedo_mix.

---

void decal_set_cull_mask(decal: RID, mask: int) 

Sets the cull mask in the decal specified by the decal RID. Equivalent to Decal.cull_mask.

---

void decal_set_distance_fade(decal: RID, enabled: bool, begin: float, length: float) 

Sets the distance fade parameters in the decal specified by the decal RID. Equivalent to Decal.distance_fade_enabled, Decal.distance_fade_begin and Decal.distance_fade_length.

---

void decal_set_emission_energy(decal: RID, energy: float) 

Sets the emission energy in the decal specified by the decal RID. Equivalent to Decal.emission_energy.

---

void decal_set_fade(decal: RID, above: float, below: float) 

Sets the upper fade (above) and lower fade (below) in the decal specified by the decal RID. Equivalent to Decal.upper_fade and Decal.lower_fade.

---

void decal_set_modulate(decal: RID, color: Color) 

Sets the color multiplier in the decal specified by the decal RID to color. Equivalent to Decal.modulate.

---

void decal_set_normal_fade(decal: RID, fade: float) 

Sets the normal fade in the decal specified by the decal RID. Equivalent to Decal.normal_fade.

---

void decal_set_size(decal: RID, size: Vector3) 

Sets the size of the decal specified by the decal RID. Equivalent to Decal.size.

---

void decal_set_texture(decal: RID, type: DecalTexture, texture: RID) 

Sets the texture in the given texture type slot for the specified decal. Equivalent to Decal.set_texture().

---

void decals_set_filter(filter: DecalFilter) 

Sets the texture filter mode to use when rendering decals. This parameter is global and cannot be set on a per-decal basis.

---

RID directional_light_create() 

Creates a directional light and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID can be used in most light_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

To place in a scene, attach this directional light to an instance using instance_set_base() using the returned RID.

Note: The equivalent node is DirectionalLight3D.

---

void directional_shadow_atlas_set_size(size: int, is_16bits: bool) 

Sets the size of the directional light shadows in 3D. See also ProjectSettings.rendering/lights_and_shadows/directional_shadow/size. This parameter is global and cannot be set on a per-viewport basis.

---

void directional_soft_shadow_filter_set_quality(quality: ShadowQuality) 

Sets the filter quality for directional light shadows in 3D. See also ProjectSettings.rendering/lights_and_shadows/directional_shadow/soft_shadow_filter_quality. This parameter is global and cannot be set on a per-viewport basis.

---

Image environment_bake_panorama(environment: RID, bake_irradiance: bool, size: Vector2i) 

Generates and returns an Image containing the radiance map for the specified environment RID's sky. This supports built-in sky material and custom sky shaders. If bake_irradiance is true, the irradiance map is saved instead of the radiance map. The radiance map is used to render reflected light, while the irradiance map is used to render ambient light. See also sky_bake_panorama().

Note: The image is saved using linear encoding without any tonemapping performed, which means it will look too dark if viewed directly in an image editor.

Note: size should be a 2:1 aspect ratio for the generated panorama to have square pixels. For radiance maps, there is no point in using a height greater than Sky.radiance_size, as it won't increase detail. Irradiance maps only contain low-frequency data, so there is usually no point in going past a size of 128×64 pixels when saving an irradiance map.

---

RID environment_create() 

Creates an environment and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all environment_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

Note: The equivalent resource is Environment.

---

void environment_glow_set_use_bicubic_upscale(enable: bool) 

If enable is true, enables bicubic upscaling for glow which improves quality at the cost of performance. Equivalent to ProjectSettings.rendering/environment/glow/upscale_mode.

Note: This setting is only effective when using the Forward+ or Mobile rendering methods, as Compatibility uses a different glow implementation.

---

void environment_set_adjustment(env: RID, enable: bool, brightness: float, contrast: float, saturation: float, use_1d_color_correction: bool, color_correction: RID) 

Sets the values to be used with the "adjustments" post-process effect. See Environment for more details.

---

void environment_set_ambient_light(env: RID, color: Color, ambient: EnvironmentAmbientSource = 0, energy: float = 1.0, sky_contribution: float = 0.0, reflection_source: EnvironmentReflectionSource = 0) 

Sets the values to be used for ambient light rendering. See Environment for more details.

---

void environment_set_background(env: RID, bg: EnvironmentBG) 

Sets the environment's background mode. Equivalent to Environment.background_mode.

---

void environment_set_bg_color(env: RID, color: Color) 

Color displayed for clear areas of the scene. Only effective if using the ENV_BG_COLOR background mode.

---

void environment_set_bg_energy(env: RID, multiplier: float, exposure_value: float) 

Sets the intensity of the background color.

---

void environment_set_camera_id(env: RID, id: int) 

Sets the camera ID to be used as environment background.

---

void environment_set_canvas_max_layer(env: RID, max_layer: int) 

Sets the maximum layer to use if using Canvas background mode.

---

void environment_set_fog(env: RID, enable: bool, light_color: Color, light_energy: float, sun_scatter: float, density: float, height: float, height_density: float, aerial_perspective: float, sky_affect: float, fog_mode: EnvironmentFogMode = 0) 

Configures fog for the specified environment RID. See fog_* properties in Environment for more information.

---

void environment_set_fog_depth(env: RID, curve: float, begin: float, end: float) 

Configures fog depth for the specified environment RID. Only has an effect when the fog mode of the environment is ENV_FOG_MODE_DEPTH. See fog_depth_* properties in Environment for more information.

---

void environment_set_glow(env: RID, enable: bool, levels: PackedFloat32Array, intensity: float, strength: float, mix: float, bloom_threshold: float, blend_mode: EnvironmentGlowBlendMode, hdr_bleed_threshold: float, hdr_bleed_scale: float, hdr_luminance_cap: float, glow_map_strength: float, glow_map: RID) 

Configures glow for the specified environment RID. See glow_* properties in Environment for more information.

---

void environment_set_sdfgi(env: RID, enable: bool, cascades: int, min_cell_size: float, y_scale: EnvironmentSDFGIYScale, use_occlusion: bool, bounce_feedback: float, read_sky: bool, energy: float, normal_bias: float, probe_bias: float) 

Configures signed distance field global illumination for the specified environment RID. See sdfgi_* properties in Environment for more information.

---

void environment_set_sdfgi_frames_to_converge(frames: EnvironmentSDFGIFramesToConverge) 

Sets the number of frames to use for converging signed distance field global illumination. Equivalent to ProjectSettings.rendering/global_illumination/sdfgi/frames_to_converge.

---

void environment_set_sdfgi_frames_to_update_light(frames: EnvironmentSDFGIFramesToUpdateLight) 

Sets the update speed for dynamic lights' indirect lighting when computing signed distance field global illumination. Equivalent to ProjectSettings.rendering/global_illumination/sdfgi/frames_to_update_lights.

---

void environment_set_sdfgi_ray_count(ray_count: EnvironmentSDFGIRayCount) 

Sets the number of rays to throw per frame when computing signed distance field global illumination. Equivalent to ProjectSettings.rendering/global_illumination/sdfgi/probe_ray_count.

---

void environment_set_sky(env: RID, sky: RID) 

Sets the Sky to be used as the environment's background when using BGMode sky. Equivalent to Environment.sky.

---

void environment_set_sky_custom_fov(env: RID, scale: float) 

Sets a custom field of view for the background Sky. Equivalent to Environment.sky_custom_fov.

---

void environment_set_sky_orientation(env: RID, orientation: Basis) 

Sets the rotation of the background Sky expressed as a Basis. Equivalent to Environment.sky_rotation, where the rotation vector is used to construct the Basis.

---

void environment_set_ssao(env: RID, enable: bool, radius: float, intensity: float, power: float, detail: float, horizon: float, sharpness: float, light_affect: float, ao_channel_affect: float) 

Sets the variables to be used with the screen-space ambient occlusion (SSAO) post-process effect. See Environment for more details.

---

void environment_set_ssao_quality(quality: EnvironmentSSAOQuality, half_size: bool, adaptive_target: float, blur_passes: int, fadeout_from: float, fadeout_to: float) 

Sets the quality level of the screen-space ambient occlusion (SSAO) post-process effect. See Environment for more details.

---

void environment_set_ssil_quality(quality: EnvironmentSSILQuality, half_size: bool, adaptive_target: float, blur_passes: int, fadeout_from: float, fadeout_to: float) 

Sets the quality level of the screen-space indirect lighting (SSIL) post-process effect. See Environment for more details.

---

void environment_set_ssr(env: RID, enable: bool, max_steps: int, fade_in: float, fade_out: float, depth_tolerance: float) 

Sets the variables to be used with the screen-space reflections (SSR) post-process effect. See Environment for more details.

---

void environment_set_ssr_half_size(half_size: bool) 

Sets whether screen-space reflections will be rendered at full or half size. Half size is faster, but may look pixelated or cause flickering.

---

void environment_set_ssr_roughness_quality(quality: EnvironmentSSRRoughnessQuality) 

Deprecated: This option no longer does anything.

---

void environment_set_tonemap(env: RID, tone_mapper: EnvironmentToneMapper, exposure: float, white: float) 

Sets the variables to be used with the "tonemap" post-process effect. See Environment for more details.

---

void environment_set_tonemap_agx_contrast(env: RID, agx_contrast: float) 

See Environment.tonemap_agx_contrast for more details.

---

void environment_set_volumetric_fog(env: RID, enable: bool, density: float, albedo: Color, emission: Color, emission_energy: float, anisotropy: float, length: float, detail_spread: float, gi_inject: float, temporal_reprojection: bool, temporal_reprojection_amount: float, ambient_inject: float, sky_affect: float) 

Sets the variables to be used with the volumetric fog post-process effect. See Environment for more details.

---

void environment_set_volumetric_fog_filter_active(active: bool) 

Enables filtering of the volumetric fog scattering buffer. This results in much smoother volumes with very few under-sampling artifacts.

---

void environment_set_volumetric_fog_volume_size(size: int, depth: int) 

Sets the resolution of the volumetric fog's froxel buffer. size is modified by the screen's aspect ratio and then used to set the width and height of the buffer. While depth is directly used to set the depth of the buffer.

---

RID fog_volume_create() 

Creates a new fog volume and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all fog_volume_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

Note: The equivalent node is FogVolume.

---

void fog_volume_set_material(fog_volume: RID, material: RID) 

Sets the Material of the fog volume. Can be either a FogMaterial or a custom ShaderMaterial.

---

void fog_volume_set_shape(fog_volume: RID, shape: FogVolumeShape) 

Sets the shape of the fog volume to either FOG_VOLUME_SHAPE_ELLIPSOID, FOG_VOLUME_SHAPE_CONE, FOG_VOLUME_SHAPE_CYLINDER, FOG_VOLUME_SHAPE_BOX or FOG_VOLUME_SHAPE_WORLD.

---

void fog_volume_set_size(fog_volume: RID, size: Vector3) 

Sets the size of the fog volume when shape is FOG_VOLUME_SHAPE_ELLIPSOID, FOG_VOLUME_SHAPE_CONE, FOG_VOLUME_SHAPE_CYLINDER or FOG_VOLUME_SHAPE_BOX.

---

void force_draw(swap_buffers: bool = true, frame_step: float = 0.0) 

Forces redrawing of all viewports at once. Must be called from the main thread.

---

void force_sync() 

Forces a synchronization between the CPU and GPU, which may be required in certain cases. Only call this when needed, as CPU-GPU synchronization has a performance cost.

---

void free_rid(rid: RID) 

Tries to free an object in the RenderingServer. To avoid memory leaks, this should be called after using an object as memory management does not occur automatically when using RenderingServer directly.

---

String get_current_rendering_driver_name() const 

Returns the name of the current rendering driver. This can be vulkan, d3d12, metal, opengl3, opengl3_es, or opengl3_angle. See also get_current_rendering_method().

When ProjectSettings.rendering/renderer/rendering_method is forward_plus or mobile, the rendering driver is determined by ProjectSettings.rendering/rendering_device/driver.

When ProjectSettings.rendering/renderer/rendering_method is gl_compatibility, the rendering driver is determined by ProjectSettings.rendering/gl_compatibility/driver.

The rendering driver is also determined by the --rendering-driver command line argument that overrides this project setting, or an automatic fallback that is applied depending on the hardware.

---

String get_current_rendering_method() const 

Returns the name of the current rendering method. This can be forward_plus, mobile, or gl_compatibility. See also get_current_rendering_driver_name().

The rendering method is determined by ProjectSettings.rendering/renderer/rendering_method, the --rendering-method command line argument that overrides this project setting, or an automatic fallback that is applied depending on the hardware.

---

Color get_default_clear_color() 

Returns the default clear color which is used when a specific clear color has not been selected. See also set_default_clear_color().

---

float get_frame_setup_time_cpu() const 

Returns the time taken to setup rendering on the CPU in milliseconds. This value is shared across all viewports and does not require viewport_set_measure_render_time() to be enabled on a viewport to be queried. See also viewport_get_measured_render_time_cpu().

---

RenderingDevice get_rendering_device() const 

Returns the global RenderingDevice.

Note: When using the OpenGL rendering driver or when running in headless mode, this function always returns null.

---

int get_rendering_info(info: RenderingInfo) 

Returns a statistic about the rendering engine which can be used for performance profiling. See also viewport_get_render_info(), which returns information specific to a viewport.

Note: Only 3D rendering is currently taken into account by some of these values, such as the number of draw calls.

Note: Rendering information is not available until at least 2 frames have been rendered by the engine. If rendering information is not available, get_rendering_info() returns 0. To print rendering information in _ready() successfully, use the following:

```gdscript
func _ready():
    for _i in 2:
        await get_tree().process_frame
    print(RenderingServer.get_rendering_info(RENDERING_INFO_TOTAL_DRAW_CALLS_IN_FRAME))
```

---

Array[Dictionary] get_shader_parameter_list(shader: RID) const 

Returns the parameters of a shader.

---

RID get_test_cube() 

Returns the RID of the test cube. This mesh will be created and returned on the first call to get_test_cube(), then it will be cached for subsequent calls. See also make_sphere_mesh().

---

RID get_test_texture() 

Returns the RID of a 256×256 texture with a testing pattern on it (in Image.FORMAT_RGB8 format). This texture will be created and returned on the first call to get_test_texture(), then it will be cached for subsequent calls. See also get_white_texture().

Example: Get the test texture and apply it to a Sprite2D node:

```gdscript
var texture_rid = RenderingServer.get_test_texture()
var texture = ImageTexture.create_from_image(RenderingServer.texture_2d_get(texture_rid))
$Sprite2D.texture = texture
```

---

String get_video_adapter_api_version() const 

Returns the version of the graphics video adapter currently in use (e.g. "1.2.189" for Vulkan, "3.3.0 NVIDIA 510.60.02" for OpenGL). This version may be different from the actual latest version supported by the hardware, as Godot may not always request the latest version. See also OS.get_video_adapter_driver_info().

Note: When running a headless or server binary, this function returns an empty string.

---

String get_video_adapter_name() const 

Returns the name of the video adapter (e.g. "GeForce GTX 1080/PCIe/SSE2").

Note: When running a headless or server binary, this function returns an empty string.

Note: On the web platform, some browsers such as Firefox may report a different, fixed GPU name such as "GeForce GTX 980" (regardless of the user's actual GPU model). This is done to make fingerprinting more difficult.

---

DeviceType get_video_adapter_type() const 

Returns the type of the video adapter. Since dedicated graphics cards from a given generation will usually be significantly faster than integrated graphics made in the same generation, the device type can be used as a basis for automatic graphics settings adjustment. However, this is not always true, so make sure to provide users with a way to manually override graphics settings.

Note: When using the OpenGL rendering driver or when running in headless mode, this function always returns RenderingDevice.DEVICE_TYPE_OTHER.

---

String get_video_adapter_vendor() const 

Returns the vendor of the video adapter (e.g. "NVIDIA Corporation").

Note: When running a headless or server binary, this function returns an empty string.

---

RID get_white_texture() 

Returns the ID of a 4×4 white texture (in Image.FORMAT_RGB8 format). This texture will be created and returned on the first call to get_white_texture(), then it will be cached for subsequent calls. See also get_test_texture().

Example: Get the white texture and apply it to a Sprite2D node:

```gdscript
var texture_rid = RenderingServer.get_white_texture()
var texture = ImageTexture.create_from_image(RenderingServer.texture_2d_get(texture_rid))
$Sprite2D.texture = texture
```

---

void gi_set_use_half_resolution(half_resolution: bool) 

If half_resolution is true, renders VoxelGI and SDFGI (Environment.sdfgi_enabled) buffers at halved resolution on each axis (e.g. 960×540 when the viewport size is 1920×1080). This improves performance significantly when VoxelGI or SDFGI is enabled, at the cost of artifacts that may be visible on polygon edges. The loss in quality becomes less noticeable as the viewport resolution increases. LightmapGI rendering is not affected by this setting. Equivalent to ProjectSettings.rendering/global_illumination/gi/use_half_resolution.

---

void global_shader_parameter_add(name: StringName, type: GlobalShaderParameterType, default_value: Variant) 

Creates a new global shader uniform.

Note: Global shader parameter names are case-sensitive.

---

Variant global_shader_parameter_get(name: StringName) const 

Returns the value of the global shader uniform specified by name.

Note: global_shader_parameter_get() has a large performance penalty as the rendering thread needs to synchronize with the calling thread, which is slow. Do not use this method during gameplay to avoid stuttering. If you need to read values in a script after setting them, consider creating an autoload where you store the values you need to query at the same time you're setting them as global parameters.

---

Array[StringName] global_shader_parameter_get_list() const 

Returns the list of global shader uniform names.

Note: global_shader_parameter_get() has a large performance penalty as the rendering thread needs to synchronize with the calling thread, which is slow. Do not use this method during gameplay to avoid stuttering. If you need to read values in a script after setting them, consider creating an autoload where you store the values you need to query at the same time you're setting them as global parameters.

---

GlobalShaderParameterType global_shader_parameter_get_type(name: StringName) const 

Returns the type associated to the global shader uniform specified by name.

Note: global_shader_parameter_get() has a large performance penalty as the rendering thread needs to synchronize with the calling thread, which is slow. Do not use this method during gameplay to avoid stuttering. If you need to read values in a script after setting them, consider creating an autoload where you store the values you need to query at the same time you're setting them as global parameters.

---

void global_shader_parameter_remove(name: StringName) 

Removes the global shader uniform specified by name.

---

void global_shader_parameter_set(name: StringName, value: Variant) 

Sets the global shader uniform name to value.

---

void global_shader_parameter_set_override(name: StringName, value: Variant) 

Overrides the global shader uniform name with value. Equivalent to the ShaderGlobalsOverride node.

---

bool has_changed() const 

Returns true if changes have been made to the RenderingServer's data. force_draw() is usually called if this happens.

---

bool has_feature(feature: Features) const 

Deprecated: This method has not been used since Godot 3.0.

This method does nothing and always returns false.

---

bool has_os_feature(feature: String) const 

Returns true if the OS supports a certain feature. Features might be s3tc, etc, and etc2.

---

void instance_attach_object_instance_id(instance: RID, id: int) 

Attaches a unique Object ID to instance. Object ID must be attached to instance for proper culling with instances_cull_aabb(), instances_cull_convex(), and instances_cull_ray().

---

void instance_attach_skeleton(instance: RID, skeleton: RID) 

Attaches a skeleton to an instance. Removes the previous skeleton from the instance.

---

RID instance_create() 

Creates a visual instance and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all instance_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

An instance is a way of placing a 3D object in the scenario. Objects like particles, meshes, reflection probes and decals need to be associated with an instance to be visible in the scenario using instance_set_base().

Note: The equivalent node is VisualInstance3D.

---

RID instance_create2(base: RID, scenario: RID) 

Creates a visual instance, adds it to the RenderingServer, and sets both base and scenario. It can be accessed with the RID that is returned. This RID will be used in all instance_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method. This is a shorthand for using instance_create() and setting the base and scenario manually.

---

Variant instance_geometry_get_shader_parameter(instance: RID, parameter: StringName) const 

Returns the value of the per-instance shader uniform from the specified 3D geometry instance. Equivalent to GeometryInstance3D.get_instance_shader_parameter().

Note: Per-instance shader parameter names are case-sensitive.

---

Variant instance_geometry_get_shader_parameter_default_value(instance: RID, parameter: StringName) const 

Returns the default value of the per-instance shader uniform from the specified 3D geometry instance. Equivalent to GeometryInstance3D.get_instance_shader_parameter().

---

Array[Dictionary] instance_geometry_get_shader_parameter_list(instance: RID) const 

Returns a dictionary of per-instance shader uniform names of the per-instance shader uniform from the specified 3D geometry instance. The returned dictionary is in PropertyInfo format, with the keys name, class_name, type, hint, hint_string and usage. Equivalent to GeometryInstance3D.get_instance_shader_parameter().

---

void instance_geometry_set_cast_shadows_setting(instance: RID, shadow_casting_setting: ShadowCastingSetting) 

Sets the shadow casting setting. Equivalent to GeometryInstance3D.cast_shadow.

---

void instance_geometry_set_flag(instance: RID, flag: InstanceFlags, enabled: bool) 

Sets the flag for a given instance to enabled.

---

void instance_geometry_set_lightmap(instance: RID, lightmap: RID, lightmap_uv_scale: Rect2, lightmap_slice: int) 

Sets the lightmap GI instance to use for the specified 3D geometry instance. The lightmap UV scale for the specified instance (equivalent to GeometryInstance3D.gi_lightmap_scale) and lightmap atlas slice must also be specified.

---

void instance_geometry_set_lod_bias(instance: RID, lod_bias: float) 

Sets the level of detail bias to use when rendering the specified 3D geometry instance. Higher values result in higher detail from further away. Equivalent to GeometryInstance3D.lod_bias.

---

void instance_geometry_set_material_overlay(instance: RID, material: RID) 

Sets a material that will be rendered for all surfaces on top of active materials for the mesh associated with this instance. Equivalent to GeometryInstance3D.material_overlay.

---

void instance_geometry_set_material_override(instance: RID, material: RID) 

Sets a material that will override the material for all surfaces on the mesh associated with this instance. Equivalent to GeometryInstance3D.material_override.

---

void instance_geometry_set_shader_parameter(instance: RID, parameter: StringName, value: Variant) 

Sets the per-instance shader uniform on the specified 3D geometry instance. Equivalent to GeometryInstance3D.set_instance_shader_parameter().

---

void instance_geometry_set_transparency(instance: RID, transparency: float) 

Sets the transparency for the given geometry instance. Equivalent to GeometryInstance3D.transparency.

A transparency of 0.0 is fully opaque, while 1.0 is fully transparent. Values greater than 0.0 (exclusive) will force the geometry's materials to go through the transparent pipeline, which is slower to render and can exhibit rendering issues due to incorrect transparency sorting. However, unlike using a transparent material, setting transparency to a value greater than 0.0 (exclusive) will not disable shadow rendering.

In spatial shaders, 1.0 - transparency is set as the default value of the ALPHA built-in.

Note: transparency is clamped between 0.0 and 1.0, so this property cannot be used to make transparent materials more opaque than they originally are.

---

void instance_geometry_set_visibility_range(instance: RID, min: float, max: float, min_margin: float, max_margin: float, fade_mode: VisibilityRangeFadeMode) 

Sets the visibility range values for the given geometry instance. Equivalent to GeometryInstance3D.visibility_range_begin and related properties.

---

void instance_set_base(instance: RID, base: RID) 

Sets the base of the instance. A base can be any of the 3D objects that are created in the RenderingServer that can be displayed. For example, any of the light types, mesh, multimesh, particle system, reflection probe, decal, lightmap, voxel GI and visibility notifiers are all types that can be set as the base of an instance in order to be displayed in the scenario.

---

void instance_set_blend_shape_weight(instance: RID, shape: int, weight: float) 

Sets the weight for a given blend shape associated with this instance.

---

void instance_set_custom_aabb(instance: RID, aabb: AABB) 

Sets a custom AABB to use when culling objects from the view frustum. Equivalent to setting GeometryInstance3D.custom_aabb.

---

void instance_set_extra_visibility_margin(instance: RID, margin: float) 

Sets a margin to increase the size of the AABB when culling objects from the view frustum. This allows you to avoid culling objects that fall outside the view frustum. Equivalent to GeometryInstance3D.extra_cull_margin.

---

void instance_set_ignore_culling(instance: RID, enabled: bool) 

If true, ignores all culling on the specified 3D geometry instance, including frustum culling, occlusion culling, and layer culling. This is not the same as GeometryInstance3D.ignore_occlusion_culling, which only ignores occlusion culling but leaves frustum and layer culling intact.

---

void instance_set_layer_mask(instance: RID, mask: int) 

Sets the render layers that this instance will be drawn to. Equivalent to VisualInstance3D.layers.

---

void instance_set_pivot_data(instance: RID, sorting_offset: float, use_aabb_center: bool) 

Sets the sorting offset and switches between using the bounding box or instance origin for depth sorting.

---

void instance_set_scenario(instance: RID, scenario: RID) 

Sets the scenario that the instance is in. The scenario is the 3D world that the objects will be displayed in.

---

void instance_set_surface_override_material(instance: RID, surface: int, material: RID) 

Sets the override material of a specific surface. Equivalent to MeshInstance3D.set_surface_override_material().

---

void instance_set_transform(instance: RID, transform: Transform3D) 

Sets the world space transform of the instance. Equivalent to Node3D.global_transform.

---

void instance_set_visibility_parent(instance: RID, parent: RID) 

Sets the visibility parent for the given instance. Equivalent to Node3D.visibility_parent.

---

void instance_set_visible(instance: RID, visible: bool) 

Sets whether an instance is drawn or not. Equivalent to Node3D.visible.

---

void instance_teleport(instance: RID) 

Resets motion vectors and other interpolated values. Use this after teleporting a mesh from one position to another to avoid ghosting artifacts.

---

PackedInt64Array instances_cull_aabb(aabb: AABB, scenario: RID = RID()) const 

Returns an array of object IDs intersecting with the provided AABB. Only 3D nodes that inherit from VisualInstance3D are considered, such as MeshInstance3D or DirectionalLight3D. Use @GlobalScope.instance_from_id() to obtain the actual nodes. A scenario RID must be provided, which is available in the World3D you want to query. This forces an update for all resources queued to update.

Warning: This function is primarily intended for editor usage. For in-game use cases, prefer physics collision.

---

PackedInt64Array instances_cull_convex(convex: Array[Plane], scenario: RID = RID()) const 

Returns an array of object IDs intersecting with the provided convex shape. Only 3D nodes that inherit from VisualInstance3D are considered, such as MeshInstance3D or DirectionalLight3D. Use @GlobalScope.instance_from_id() to obtain the actual nodes. A scenario RID must be provided, which is available in the World3D you want to query. This forces an update for all resources queued to update.

Warning: This function is primarily intended for editor usage. For in-game use cases, prefer physics collision.

---

PackedInt64Array instances_cull_ray(from: Vector3, to: Vector3, scenario: RID = RID()) const 

Returns an array of object IDs intersecting with the provided 3D ray. Only 3D nodes that inherit from VisualInstance3D are considered, such as MeshInstance3D or DirectionalLight3D. Use @GlobalScope.instance_from_id() to obtain the actual nodes. A scenario RID must be provided, which is available in the World3D you want to query. This forces an update for all resources queued to update.

Warning: This function is primarily intended for editor usage. For in-game use cases, prefer physics collision.

---

bool is_on_render_thread() 

Returns true if our code is currently executing on the rendering thread.

---

void light_area_set_normalize_energy(light: RID, enable: bool) 

Defines whether the energy of an AreaLight3D is normalized (divided) by its area. If set to true, changing the size does not affect the total energy output. Equivalent to AreaLight3D.area_normalize_energy.

---

void light_area_set_size(light: RID, size: Vector2) 

Sets the extents (width and height) in meters for this area light. Equivalent to AreaLight3D.area_size.

---

void light_directional_set_blend_splits(light: RID, enable: bool) 

If true, this directional light will blend between shadow map splits resulting in a smoother transition between them. Equivalent to DirectionalLight3D.directional_shadow_blend_splits.

---

void light_directional_set_shadow_mode(light: RID, mode: LightDirectionalShadowMode) 

Sets the shadow mode for this directional light. Equivalent to DirectionalLight3D.directional_shadow_mode.

---

void light_directional_set_sky_mode(light: RID, mode: LightDirectionalSkyMode) 

If true, this light will not be used for anything except sky shaders. Use this for lights that impact your sky shader that you may want to hide from affecting the rest of the scene. For example, you may want to enable this when the sun in your sky shader falls below the horizon.

---

void light_omni_set_shadow_mode(light: RID, mode: LightOmniShadowMode) 

Sets whether to use a dual paraboloid or a cubemap for the shadow map. Dual paraboloid is faster but may suffer from artifacts. Equivalent to OmniLight3D.omni_shadow_mode.

---

void light_projectors_set_filter(filter: LightProjectorFilter) 

Sets the texture filter mode to use when rendering light projectors. This parameter is global and cannot be set on a per-light basis.

---

void light_set_bake_mode(light: RID, bake_mode: LightBakeMode) 

Sets the bake mode to use for the specified 3D light. Equivalent to Light3D.light_bake_mode.

---

void light_set_color(light: RID, color: Color) 

Sets the color of the light. Equivalent to Light3D.light_color.

---

void light_set_cull_mask(light: RID, mask: int) 

Sets the cull mask for this 3D light. Lights only affect objects in the selected layers. Equivalent to Light3D.light_cull_mask.

---

void light_set_distance_fade(decal: RID, enabled: bool, begin: float, shadow: float, length: float) 

Sets the distance fade for this 3D light. This acts as a form of level of detail (LOD) and can be used to improve performance. Equivalent to Light3D.distance_fade_enabled, Light3D.distance_fade_begin, Light3D.distance_fade_shadow, and Light3D.distance_fade_length.

---

void light_set_max_sdfgi_cascade(light: RID, cascade: int) 

Sets the maximum SDFGI cascade in which the 3D light's indirect lighting is rendered. Higher values allow the light to be rendered in SDFGI further away from the camera.

---

void light_set_negative(light: RID, enable: bool) 

If true, the 3D light will subtract light instead of adding light. Equivalent to Light3D.light_negative.

---

void light_set_param(light: RID, param: LightParam, value: float) 

Sets the specified 3D light parameter. Equivalent to Light3D.set_param().

---

void light_set_projector(light: RID, texture: RID) 

Sets the projector texture to use for the specified 3D light. Equivalent to Light3D.light_projector.

---

void light_set_reverse_cull_face_mode(light: RID, enabled: bool) 

If true, reverses the backface culling of the mesh. This can be useful when you have a flat mesh that has a light behind it. If you need to cast a shadow on both sides of the mesh, set the mesh to use double-sided shadows with instance_geometry_set_cast_shadows_setting(). Equivalent to Light3D.shadow_reverse_cull_face.

---

void light_set_shadow(light: RID, enabled: bool) 

If true, light will cast shadows. Equivalent to Light3D.shadow_enabled.

---

void light_set_shadow_caster_mask(light: RID, mask: int) 

Sets the shadow caster mask for this 3D light. Shadows will only be cast using objects in the selected layers. Equivalent to Light3D.shadow_caster_mask.

---

RID lightmap_create() 

Creates a new lightmap global illumination instance and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all lightmap_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

Note: The equivalent node is LightmapGI.

---

PackedInt32Array lightmap_get_probe_capture_bsp_tree(lightmap: RID) const 

Returns the BSP tree data used for accelerating probe lookups. The BSP data is structured as a series of six signed 32-bit values per BSP node in this order: float plane_x, float plane_y, float plane_z, float plane_distance, int32_t over, int32_t under. An empty leaf is denoted by the value -2147483648 (the minimum 32-bit signed integer). See also lightmap_set_probe_capture_data().

---

PackedVector3Array lightmap_get_probe_capture_points(lightmap: RID) const 

Returns the local space positions of each lightmap probe capture point. Keep in mind the lightmap instance may have a non-zero transform, which will affect the position of the probe capture points. See also lightmap_set_probe_capture_data().

---

PackedColorArray lightmap_get_probe_capture_sh(lightmap: RID) const 

Returns the L0, L1, and L2 spherical harmonics [https://en.wikipedia.org/wiki/Spherical_harmonics] data for each lightmap probe capture point. This is specified as 9 Color values per probe, which means the size of the returned data is always 9 times the number of probe points. See also lightmap_set_probe_capture_data().

---

PackedInt32Array lightmap_get_probe_capture_tetrahedra(lightmap: RID) const 

Returns the tetrahedralization data used for interpolating between lightmap probe capture points. Each tetrahedron is specified as a series of 4 numbers, each being an index into the probe capture points array returned by lightmap_get_probe_capture_points(). See also lightmap_set_probe_capture_data().

---

void lightmap_set_baked_exposure_normalization(lightmap: RID, baked_exposure: float) 

Used to inform the renderer what exposure normalization value was used while baking the lightmap. This value will be used and modulated at run time to ensure that the lightmap maintains a consistent level of exposure even if the scene-wide exposure normalization is changed at run time. For more information see camera_attributes_set_exposure().

---

void lightmap_set_probe_bounds(lightmap: RID, bounds: AABB) 

Sets the bounds that this lightmap instance should visually affect, both in terms of static lightmap baking and probe-based global illumination.

---

void lightmap_set_probe_capture_data(lightmap: RID, points: PackedVector3Array, point_sh: PackedColorArray, tetrahedra: PackedInt32Array, bsp_tree: PackedInt32Array) 

Sets the probe capture data for the given lightmap instance. See lightmap_get_probe_capture_points(), lightmap_get_probe_capture_sh(), lightmap_get_probe_capture_tetrahedra(), and lightmap_get_probe_capture_bsp_tree() for the expected data formats.

---

void lightmap_set_probe_capture_update_speed(speed: float) 

The framerate-independent update speed when representing dynamic object lighting from LightmapProbes. Higher values make dynamic object lighting update faster. Higher values can prevent fast-moving objects from having "outdated" indirect lighting displayed on them, at the cost of possible flickering when an object moves from a bright area to a shaded area. See also ProjectSettings.rendering/lightmapping/probe_capture/update_speed.

---

void lightmap_set_probe_interior(lightmap: RID, interior: bool) 

Sets whether the lightmap instance should be considered as interior (when interior is true). If the lightmap is marked as interior, environment lighting is ignored when baking lightmaps.

---

void lightmap_set_textures(lightmap: RID, light: RID, uses_sh: bool) 

Set the textures on the given lightmap GI instance to the texture array pointed to by the light RID. If the lightmap texture was baked with LightmapGI.directional set to true, then uses_sh must also be true.

---

void lightmaps_set_bicubic_filter(enable: bool) 

Toggles whether a bicubic filter should be used when lightmaps are sampled. This smoothens their appearance at a performance cost.

---

RID make_sphere_mesh(latitudes: int, longitudes: int, radius: float) 

Returns a mesh of a sphere with the given number of horizontal subdivisions, vertical subdivisions and radius. See also get_test_cube().

---

RID material_create() 

Creates an empty material and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all material_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

Note: The equivalent resource is Material.

---

Variant material_get_param(material: RID, parameter: StringName) const 

Returns the value of a certain material's parameter.

---

void material_set_next_pass(material: RID, next_material: RID) 

Sets an object's next material.

---

void material_set_param(material: RID, parameter: StringName, value: Variant) 

Sets a material's parameter.

---

void material_set_render_priority(material: RID, priority: int) 

Sets a material's render priority.

---

void material_set_shader(shader_material: RID, shader: RID) 

Sets a shader material's shader.

---

void material_set_use_debanding(enable: bool) 

When using the Mobile renderer, material_set_use_debanding() can be used to enable or disable the debanding feature of 3D materials (BaseMaterial3D and ShaderMaterial).

material_set_use_debanding() has no effect when using the Compatibility or Forward+ renderer. In Forward+, Viewport debanding can be used instead.

See also ProjectSettings.rendering/anti_aliasing/quality/use_debanding and viewport_set_use_debanding().

---

void mesh_add_surface(mesh: RID, surface: Dictionary) 

Creates a new surface on the given mesh. Equivalent to mesh_add_surface_from_arrays(), but takes a single Dictionary argument instead of separate arguments. The dictionary must follow this structure:

```gdscript
{
    # Required:
    "primitive": RenderingServer.PrimitiveType,
    "format": RenderingServer.ArrayFormat,
    "vertex_data": PackedByteArray,
    "vertex_count": int,
    "aabb": AABB,
    # Optional:
    "attribute_data": PackedByteArray,
    "skin_data": PackedByteArray,
    "index_data": PackedByteArray,
    "index_count": int, # Required if `index_data` is specified.
    "uv_scale": Vector4,
    "lods": [
        # Both values are required for each LOD level.
        {
            "edge_length": float,
            "index_data": PackedByteArray,
        },
    ],
    "bone_aabbs": Array[AABB],
    "blend_shape_data": PackedByteArray,
    "material": Material,
}
```

See also mesh_get_surface(), which returns data in the same structure defined above.

---

void mesh_add_surface_from_arrays(mesh: RID, primitive: PrimitiveType, arrays: Array, blend_shapes: Array = [], lods: Dictionary = {}, compress_format: BitField[ArrayFormat] = 0) 

Creates a new surface on the given mesh. mesh_get_surface_count() will become the surface index for this new surface.

Surfaces are created to be rendered using a primitive, which may be any of the values defined in PrimitiveType.

The arrays argument is an array of arrays. Each of the Mesh.ARRAY_MAX elements contains an array with some of the mesh data for this surface as described by the corresponding member of ArrayType or null if it is not used by the surface. For example, arrays[0] is the array of vertices. That first vertex sub-array is always required; the others are optional. Adding an index array puts this surface into "index mode" where the vertex and other arrays become the sources of data and the index array defines the vertex order. All sub-arrays must have the same length as the vertex array (or be an exact multiple of the vertex array's length, when multiple elements of a sub-array correspond to a single vertex) or be empty, except for Mesh.ARRAY_INDEX if it is used.

The blend_shapes argument is an array of vertex data for each blend shape. Each element is an array of the same structure as arrays, but Mesh.ARRAY_VERTEX, Mesh.ARRAY_NORMAL, and Mesh.ARRAY_TANGENT are set if and only if they are set in arrays and all other entries are null.

The lods argument is a dictionary with float keys and PackedInt32Array values. Each entry in the dictionary represents an LOD level of the surface, where the value is the Mesh.ARRAY_INDEX array to use for the LOD level and the key is roughly proportional to the distance at which the LOD stats being used. I.e., increasing the key of an LOD also increases the distance that the objects has to be from the camera before the LOD is used.

The compress_format argument is the bitwise OR of, as required: One value of ArrayFormat left shifted by ARRAY_FORMAT_CUSTOMn_SHIFT for each custom channel in use, ARRAY_FLAG_USE_DYNAMIC_UPDATE, ARRAY_FLAG_USE_8_BONE_WEIGHTS, or ARRAY_FLAG_USES_EMPTY_VERTEX_ARRAY.

See ArrayMesh.add_surface_from_arrays() and ImporterMesh.add_surface() for higher-level equivalents of this method.

Note: When using indices, it is recommended to only use points, lines, or triangles.

---

void mesh_clear(mesh: RID) 

Removes all surfaces from a mesh.

---

RID mesh_create() 

Creates a new mesh and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all mesh_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

To place in a scene, attach this mesh to an instance using instance_set_base() using the returned RID.

Note: The equivalent resource is Mesh.

---

RID mesh_create_from_surfaces(surfaces: Array[Dictionary], blend_shape_count: int = 0) 

Creates a new mesh with predefined surfaces for it and adds the mesh to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all mesh_* RenderingServer functions. This method is more efficient for creating meshes with multiple surfaces compared to creating an empty mesh with mesh_create() and adding surfaces one by one with mesh_add_surface().

Each element in the surfaces array must follow the same structure as described in mesh_add_surface(). The blend_shape_count parameter must match the blend shape data defined in all surfaces.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

To place in a scene, attach this mesh to an instance using instance_set_base() using the returned RID.

Note: The equivalent resource is Mesh.

---

int mesh_get_blend_shape_count(mesh: RID) const 

Returns a mesh's blend shape count.

---

BlendShapeMode mesh_get_blend_shape_mode(mesh: RID) const 

Returns a mesh's blend shape mode.

---

AABB mesh_get_custom_aabb(mesh: RID) const 

Returns a mesh's custom aabb.

---

Dictionary mesh_get_surface(mesh: RID, surface: int) 

Returns a mesh's surface as a dictionary following the same structure as described in mesh_add_surface().

---

int mesh_get_surface_count(mesh: RID) const 

Returns a mesh's number of surfaces.

---

void mesh_set_blend_shape_mode(mesh: RID, mode: BlendShapeMode) 

Sets a mesh's blend shape mode.

---

void mesh_set_custom_aabb(mesh: RID, aabb: AABB) 

Sets a mesh's custom aabb.

---

void mesh_set_shadow_mesh(mesh: RID, shadow_mesh: RID) 

Sets an optional second mesh which can be used for rendering shadows and the depth prepass. Can be used to increase performance by supplying a mesh with fused vertices and only vertex position data (without normals, UVs, colors, etc.).

Note: This mesh must have exactly the same vertex positions as the source mesh (including the source mesh's LODs, if present). If vertex positions differ, then the mesh will not draw correctly.

---

Array mesh_surface_get_arrays(mesh: RID, surface: int) const 

Returns a mesh's surface's buffer arrays.

---

Array[Array] mesh_surface_get_blend_shape_arrays(mesh: RID, surface: int) const 

Returns a mesh's surface's arrays for blend shapes.

---

int mesh_surface_get_format_attribute_stride(format: BitField[ArrayFormat], vertex_count: int) const 

Returns the stride of the attribute buffer for a mesh with given format.

---

int mesh_surface_get_format_index_stride(format: BitField[ArrayFormat], vertex_count: int) const 

Returns the stride of the index buffer for a mesh with the given format.

---

int mesh_surface_get_format_normal_tangent_stride(format: BitField[ArrayFormat], vertex_count: int) const 

Returns the stride of the combined normals and tangents for a mesh with given format. Note importantly that, while normals and tangents are in the vertex buffer with vertices, they are only interleaved with each other and so have a different stride than vertex positions.

---

int mesh_surface_get_format_offset(format: BitField[ArrayFormat], vertex_count: int, array_index: int) const 

Returns the offset of a given attribute by array_index in the start of its respective buffer.

---

int mesh_surface_get_format_skin_stride(format: BitField[ArrayFormat], vertex_count: int) const 

Returns the stride of the skin buffer for a mesh with given format.

---

int mesh_surface_get_format_vertex_stride(format: BitField[ArrayFormat], vertex_count: int) const 

Returns the stride of the vertex positions for a mesh with given format. Note importantly that vertex positions are stored consecutively and are not interleaved with the other attributes in the vertex buffer (normals and tangents).

---

RID mesh_surface_get_material(mesh: RID, surface: int) const 

Returns a mesh's surface's material.

---

void mesh_surface_remove(mesh: RID, surface: int) 

Removes the surface at the given index from the Mesh, shifting surfaces with higher index down by one.

---

void mesh_surface_set_material(mesh: RID, surface: int, material: RID) 

Sets a mesh's surface's material.

---

void mesh_surface_update_attribute_region(mesh: RID, surface: int, offset: int, data: PackedByteArray) 

Updates the attribute buffer of the mesh surface with the given data. The expected data per attribute is 8 or 12 bytes (4 bytes per float, 2 floats per Vector2, and 3 floats per Vector3) depending on if the mesh is using Vector2 or Vector3 vertices. This value can be determined with mesh_surface_get_format_attribute_stride() instead.

The starting point of the updates can be changed with offset. The value of offset should be a multiple of 12 bytes in most cases to align to each attribute.

A PackedVector3Array of attribute locations can be converted into a PackedByteArray using PackedVector3Array.to_byte_array() for use in data.

---

void mesh_surface_update_index_region(mesh: RID, surface: int, offset: int, data: PackedByteArray) 

Updates the index buffer of the mesh surface with the given data. The expected data are 16 or 32-bit unsigned integers, which can be determined with mesh_surface_get_format_index_stride().

---

void mesh_surface_update_skin_region(mesh: RID, surface: int, offset: int, data: PackedByteArray) 

Updates the skin buffer of the mesh surface with the given data. The expected data per skin is 8 or 12 bytes (4 bytes per float, 2 floats per Vector2, and 3 floats per Vector3) depending on if the mesh is using Vector2 or Vector3 vertices. This value can be determined with mesh_surface_get_format_skin_stride() instead.

The starting point of the updates can be changed with offset. The value of offset should be a multiple of 12 bytes in most cases to align to each skin.

A PackedVector3Array of skin locations can be converted into a PackedByteArray using PackedVector3Array.to_byte_array() for use in data.

---

void mesh_surface_update_vertex_region(mesh: RID, surface: int, offset: int, data: PackedByteArray) 

Updates the vertex buffer of the mesh surface with the given data. The expected data per vertex is 8 or 12 bytes (4 bytes per float, 2 floats per Vector2, and 3 floats per Vector3) depending on if the mesh is using Vector2 or Vector3 vertices. This value can be determined with mesh_surface_get_format_vertex_stride() instead.

The starting point of the updates can be changed with offset. The value of offset should be a multiple of 12 bytes in most cases to align to each vertex.

A PackedVector3Array of vertex locations can be converted into a PackedByteArray using PackedVector3Array.to_byte_array() for use in data.

---

void multimesh_allocate_data(multimesh: RID, instances: int, transform_format: MultimeshTransformFormat, color_format: bool = false, custom_data_format: bool = false, use_indirect: bool = false) 

Sets up the multimesh using the specified data. The number of instances is set by instances. The format of the instance transforms is set by transform_format, which should be set according to whether the multimesh is meant to be rendered in 2D or 3D. If color_format is true, each instance will have a color associated with it. If custom_data_format is true, each instance will have a custom data vector associated with it. If use_indirect is true, an indirect command buffer will be created for this multimesh, allowing the instance count to be modified directly on the GPU. See also multimesh_get_command_buffer_rd_rid().

---

RID multimesh_create() 

Creates a new multimesh on the RenderingServer and returns an RID handle. This RID will be used in all multimesh_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

To place in a scene, attach this multimesh to an instance using instance_set_base() using the returned RID.

Note: The equivalent resource is MultiMesh.

---

AABB multimesh_get_aabb(multimesh: RID) const 

Calculates and returns the axis-aligned bounding box that encloses all instances within the multimesh.

---

PackedFloat32Array multimesh_get_buffer(multimesh: RID) const 

Returns the MultiMesh data (such as instance transforms, colors, etc.). See multimesh_set_buffer() for details on the returned data.

Note: If the buffer is in the engine's internal cache, it will have to be fetched from GPU memory and possibly decompressed. This means multimesh_get_buffer() is potentially a slow operation and should be avoided whenever possible.

---

RID multimesh_get_buffer_rd_rid(multimesh: RID) const 

Returns the RenderingDevice RID handle of the MultiMesh, which can be used as any other buffer on the Rendering Device.

---

RID multimesh_get_command_buffer_rd_rid(multimesh: RID) const 

Returns the RenderingDevice RID handle of the MultiMesh command buffer. This RID is only valid if use_indirect is set to true when allocating data through multimesh_allocate_data(). It can be used to directly modify the instance count via buffer.

The data structure is dependent on both how many surfaces the mesh contains and whether it is indexed or not, the buffer has 5 integers in it, with the last unused if the mesh is not indexed.

Each of the values in the buffer correspond to these options:

```
Indexed:
  0 - indexCount;
  1 - instanceCount;
  2 - firstIndex;
  3 - vertexOffset;
  4 - firstInstance;
Non-indexed:
  0 - vertexCount;
  1 - instanceCount;
  2 - firstVertex;
  3 - firstInstance;
  4 - unused;
```

---

AABB multimesh_get_custom_aabb(multimesh: RID) const 

Returns the custom AABB defined for this MultiMesh resource.

---

int multimesh_get_instance_count(multimesh: RID) const 

Returns the number of instances allocated for this multimesh.

---

RID multimesh_get_mesh(multimesh: RID) const 

Returns the RID of the mesh that will be used in drawing this multimesh.

---

int multimesh_get_visible_instances(multimesh: RID) const 

Returns the number of visible instances for this multimesh.

---

Color multimesh_instance_get_color(multimesh: RID, index: int) const 

Returns the color by which the specified instance will be modulated.

---

Color multimesh_instance_get_custom_data(multimesh: RID, index: int) const 

Returns the custom data associated with the specified instance.

---

Transform3D multimesh_instance_get_transform(multimesh: RID, index: int) const 

Returns the Transform3D of the specified instance.

---

Transform2D multimesh_instance_get_transform_2d(multimesh: RID, index: int) const 

Returns the Transform2D of the specified instance. For use when the multimesh is set to use 2D transforms.

---

void multimesh_instance_reset_physics_interpolation(multimesh: RID, index: int) 

Prevents physics interpolation for the specified instance during the current physics tick.

This is useful when moving an instance to a new location, to give an instantaneous change rather than interpolation from the previous location.

---

void multimesh_instance_set_color(multimesh: RID, index: int, color: Color) 

Sets the color by which this instance will be modulated. Equivalent to MultiMesh.set_instance_color().

---

void multimesh_instance_set_custom_data(multimesh: RID, index: int, custom_data: Color) 

Sets the custom data for this instance. Custom data is passed as a Color, but is interpreted as a vec4 in the shader. Equivalent to MultiMesh.set_instance_custom_data().

---

void multimesh_instance_set_transform(multimesh: RID, index: int, transform: Transform3D) 

Sets the Transform3D for this instance. Equivalent to MultiMesh.set_instance_transform().

---

void multimesh_instance_set_transform_2d(multimesh: RID, index: int, transform: Transform2D) 

Sets the Transform2D for this instance. For use when multimesh is used in 2D. Equivalent to MultiMesh.set_instance_transform_2d().

---

void multimesh_instances_reset_physics_interpolation(multimesh: RID) 

Prevents physics interpolation for all instances during the current physics tick.

This is useful when moving all instances to new locations, to give instantaneous changes rather than interpolation from the previous locations.

---

void multimesh_set_buffer(multimesh: RID, buffer: PackedFloat32Array) 

Set the entire data to use for drawing the multimesh at once to buffer (such as instance transforms and colors). buffer's size must match the number of instances multiplied by the per-instance data size (which depends on the enabled MultiMesh fields). Otherwise, an error message is printed and nothing is rendered. See also multimesh_get_buffer().

The per-instance data size and expected data order is:

```
2D:
  - Position: 8 floats (8 floats for Transform2D)
  - Position + Vertex color: 12 floats (8 floats for Transform2D, 4 floats for Color)
  - Position + Custom data: 12 floats (8 floats for Transform2D, 4 floats of custom data)
  - Position + Vertex color + Custom data: 16 floats (8 floats for Transform2D, 4 floats for Color, 4 floats of custom data)
3D:
  - Position: 12 floats (12 floats for Transform3D)
  - Position + Vertex color: 16 floats (12 floats for Transform3D, 4 floats for Color)
  - Position + Custom data: 16 floats (12 floats for Transform3D, 4 floats of custom data)
  - Position + Vertex color + Custom data: 20 floats (12 floats for Transform3D, 4 floats for Color, 4 floats of custom data)
```

Instance transforms are in row-major order. Specifically:

- For Transform2D the float-order is: (x.x, y.x, padding_float, origin.x, x.y, y.y, padding_float, origin.y).
- For Transform3D the float-order is: (basis.x.x, basis.y.x, basis.z.x, origin.x, basis.x.y, basis.y.y, basis.z.y, origin.y, basis.x.z, basis.y.z, basis.z.z, origin.z).

---

void multimesh_set_buffer_interpolated(multimesh: RID, buffer: PackedFloat32Array, buffer_previous: PackedFloat32Array) 

Alternative version of multimesh_set_buffer() for use with physics interpolation.

Takes both an array of current data and an array of data for the previous physics tick.

---

void multimesh_set_custom_aabb(multimesh: RID, aabb: AABB) 

Sets the custom AABB for this MultiMesh resource.

---

void multimesh_set_mesh(multimesh: RID, mesh: RID) 

Sets the mesh to be drawn by the multimesh. Equivalent to MultiMesh.mesh.

---

void multimesh_set_physics_interpolated(multimesh: RID, interpolated: bool) 

Turns on and off physics interpolation for this MultiMesh resource.

---

void multimesh_set_physics_interpolation_quality(multimesh: RID, quality: MultimeshPhysicsInterpolationQuality) 

Sets the physics interpolation quality for the MultiMesh.

A value of MULTIMESH_INTERP_QUALITY_FAST gives fast but low quality interpolation, a value of MULTIMESH_INTERP_QUALITY_HIGH gives slower but higher quality interpolation.

---

void multimesh_set_visible_instances(multimesh: RID, visible: int) 

Sets the number of instances visible at a given time. If -1, all instances that have been allocated are drawn. Equivalent to MultiMesh.visible_instance_count.

---

RID occluder_create() 

Creates an occluder instance and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all occluder_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

Note: The equivalent resource is Occluder3D (not to be confused with the OccluderInstance3D node).

---

void occluder_set_mesh(occluder: RID, vertices: PackedVector3Array, indices: PackedInt32Array) 

Sets the mesh data for the given occluder RID, which controls the shape of the occlusion culling that will be performed.

---

RID omni_light_create() 

Creates a new omni light and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID can be used in most light_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

To place in a scene, attach this omni light to an instance using instance_set_base() using the returned RID.

Note: The equivalent node is OmniLight3D.

---

RID particles_collision_create() 

Creates a new 3D GPU particle collision or attractor and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID can be used in most particles_collision_* RenderingServer functions.

Note: The equivalent nodes are GPUParticlesCollision3D and GPUParticlesAttractor3D.

---

void particles_collision_height_field_update(particles_collision: RID) 

Requests an update for the 3D GPU particle collision heightfield. This may be automatically called by the 3D GPU particle collision heightfield depending on its GPUParticlesCollisionHeightField3D.update_mode.

---

void particles_collision_set_attractor_attenuation(particles_collision: RID, curve: float) 

Sets the attenuation curve for the 3D GPU particles attractor specified by the particles_collision RID. Only used for attractors, not colliders. Equivalent to GPUParticlesAttractor3D.attenuation.

---

void particles_collision_set_attractor_directionality(particles_collision: RID, amount: float) 

Sets the directionality amount for the 3D GPU particles attractor specified by the particles_collision RID. Only used for attractors, not colliders. Equivalent to GPUParticlesAttractor3D.directionality.

---

void particles_collision_set_attractor_strength(particles_collision: RID, strength: float) 

Sets the strength for the 3D GPU particles attractor specified by the particles_collision RID. Only used for attractors, not colliders. Equivalent to GPUParticlesAttractor3D.strength.

---

void particles_collision_set_box_extents(particles_collision: RID, extents: Vector3) 

Sets the extents for the 3D GPU particles collision by the particles_collision RID. Equivalent to GPUParticlesCollisionBox3D.size, GPUParticlesCollisionSDF3D.size, GPUParticlesCollisionHeightField3D.size, GPUParticlesAttractorBox3D.size or GPUParticlesAttractorVectorField3D.size depending on the particles_collision type.

---

void particles_collision_set_collision_type(particles_collision: RID, type: ParticlesCollisionType) 

Sets the collision or attractor shape type for the 3D GPU particles collision or attractor specified by the particles_collision RID.

---

void particles_collision_set_cull_mask(particles_collision: RID, mask: int) 

Sets the cull mask for the 3D GPU particles collision or attractor specified by the particles_collision RID. Equivalent to GPUParticlesCollision3D.cull_mask or GPUParticlesAttractor3D.cull_mask depending on the particles_collision type.

---

void particles_collision_set_field_texture(particles_collision: RID, texture: RID) 

Sets the signed distance field texture for the 3D GPU particles collision specified by the particles_collision RID. Equivalent to GPUParticlesCollisionSDF3D.texture or GPUParticlesAttractorVectorField3D.texture depending on the particles_collision type.

---

void particles_collision_set_height_field_mask(particles_collision: RID, mask: int) 

Sets the heightfield mask for the 3D GPU particles heightfield collision specified by the particles_collision RID. Equivalent to GPUParticlesCollisionHeightField3D.heightfield_mask.

---

void particles_collision_set_height_field_resolution(particles_collision: RID, resolution: ParticlesCollisionHeightfieldResolution) 

Sets the heightmap resolution for the 3D GPU particles heightfield collision specified by the particles_collision RID. Equivalent to GPUParticlesCollisionHeightField3D.resolution.

---

void particles_collision_set_sphere_radius(particles_collision: RID, radius: float) 

Sets the radius for the 3D GPU particles sphere collision or attractor specified by the particles_collision RID. Equivalent to GPUParticlesCollisionSphere3D.radius or GPUParticlesAttractorSphere3D.radius depending on the particles_collision type.

---

RID particles_create() 

Creates a GPU-based particle system and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all particles_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

To place in a scene, attach these particles to an instance using instance_set_base() using the returned RID.

Note: The equivalent nodes are GPUParticles2D and GPUParticles3D.

Note: All particles_* methods only apply to GPU-based particles, not CPU-based particles. CPUParticles2D and CPUParticles3D do not have equivalent RenderingServer functions available, as these use MultiMeshInstance2D and MultiMeshInstance3D under the hood (see multimesh_* methods).

---

void particles_emit(particles: RID, transform: Transform3D, velocity: Vector3, color: Color, custom: Color, emit_flags: int) 

Manually emits particles from the particles instance.

---

AABB particles_get_current_aabb(particles: RID) 

Calculates and returns the axis-aligned bounding box that contains all the particles. Equivalent to GPUParticles3D.capture_aabb().

---

bool particles_get_emitting(particles: RID) 

Returns true if particles are currently set to emitting.

---

bool particles_is_inactive(particles: RID) 

Returns true if particles are not emitting and particles are set to inactive.

---

void particles_request_process(particles: RID) 

Add particle system to list of particle systems that need to be updated. Update will take place on the next frame, or on the next call to instances_cull_aabb(), instances_cull_convex(), or instances_cull_ray().

---

void particles_request_process_time(particles: RID, process_time: float, process_time_residual: float = 0.0) 

Requests the particles to process for extra process time during a single frame.

process_time defines the time that the particles will process while emitting is on. process_time_residual defines the time that particles will process with emitting turned off for the simulation. When combined with the particles' speed scale set to 0.0, this is useful to be able to seek a particle system timeline.

---

void particles_restart(particles: RID) 

Reset the particles on the next update. Equivalent to GPUParticles3D.restart().

---

void particles_set_amount(particles: RID, amount: int) 

Sets the number of particles to be drawn and allocates the memory for them. Equivalent to GPUParticles3D.amount.

---

void particles_set_amount_ratio(particles: RID, ratio: float) 

Sets the amount ratio for particles to be emitted. Equivalent to GPUParticles3D.amount_ratio.

---

void particles_set_collision_base_size(particles: RID, size: float) 

Sets the base size for particle collision. Equivalent to GPUParticles3D.collision_base_size.

---

void particles_set_custom_aabb(particles: RID, aabb: AABB) 

Sets a custom axis-aligned bounding box for the particle system. Equivalent to GPUParticles3D.visibility_aabb.

---

void particles_set_draw_order(particles: RID, order: ParticlesDrawOrder) 

Sets the draw order of the particles. Equivalent to GPUParticles3D.draw_order.

---

void particles_set_draw_pass_mesh(particles: RID, pass: int, mesh: RID) 

Sets the mesh to be used for the specified draw pass. Equivalent to GPUParticles3D.draw_pass_1, GPUParticles3D.draw_pass_2, GPUParticles3D.draw_pass_3, and GPUParticles3D.draw_pass_4.

---

void particles_set_draw_passes(particles: RID, count: int) 

Sets the number of draw passes to use. Equivalent to GPUParticles3D.draw_passes.

---

void particles_set_emission_transform(particles: RID, transform: Transform3D) 

Sets the Transform3D that will be used by the particles when they first emit.

---

void particles_set_emitter_velocity(particles: RID, velocity: Vector3) 

Sets the velocity of a particle node, that will be used by ParticleProcessMaterial.inherit_velocity_ratio.

---

void particles_set_emitting(particles: RID, emitting: bool) 

If true, particles will emit over time. Setting to false does not reset the particles, but only stops their emission. Equivalent to GPUParticles3D.emitting.

---

void particles_set_explosiveness_ratio(particles: RID, ratio: float) 

Sets the explosiveness ratio. Equivalent to GPUParticles3D.explosiveness.

---

void particles_set_fixed_fps(particles: RID, fps: int) 

Sets the frame rate that the particle system rendering will be fixed to. Equivalent to GPUParticles3D.fixed_fps.

---

void particles_set_fractional_delta(particles: RID, enable: bool) 

If true, uses fractional delta which smooths the movement of the particles. Equivalent to GPUParticles3D.fract_delta.

---

void particles_set_interp_to_end(particles: RID, factor: float) 

Sets the value that informs a ParticleProcessMaterial to rush all particles towards the end of their lifetime.

---

void particles_set_interpolate(particles: RID, enable: bool) 

Sets whether particles should use interpolation between fixed steps. Equivalent to GPUParticles3D.interpolate.

---

void particles_set_lifetime(particles: RID, lifetime: float) 

Sets the lifetime of each particle in the system. Equivalent to GPUParticles3D.lifetime.

---

void particles_set_mode(particles: RID, mode: ParticlesMode) 

Sets whether the GPU particles specified by the particles RID should be rendered in 2D or 3D according to mode.

---

void particles_set_one_shot(particles: RID, one_shot: bool) 

If true, particles will emit once and then stop. Equivalent to GPUParticles3D.one_shot.

---

void particles_set_pre_process_time(particles: RID, time: float) 

Sets the preprocess time for the particles' animation. This lets you delay starting an animation until after the particles have begun emitting. Equivalent to GPUParticles3D.preprocess.

---

void particles_set_process_material(particles: RID, material: RID) 

Sets the material for processing the particles.

Note: This is not the material used to draw the materials. Equivalent to GPUParticles3D.process_material.

---

void particles_set_randomness_ratio(particles: RID, ratio: float) 

Sets the emission randomness ratio. This randomizes the emission of particles within their phase. Equivalent to GPUParticles3D.randomness.

---

void particles_set_speed_scale(particles: RID, scale: float) 

Sets the speed scale of the particle system. Equivalent to GPUParticles3D.speed_scale.

---

void particles_set_subemitter(particles: RID, subemitter_particles: RID) 

Sets the subemitter particles for the particle system. Equivalent to GPUParticles3D.sub_emitter.

---

void particles_set_trail_bind_poses(particles: RID, bind_poses: Array[Transform3D]) 

Sets the trail bind poses for the particle system. This specified as an array of Transform3Ds representing the bind pose for each draw pass. See GPUParticles3D.draw_skin, Skin.get_bind_count(), and Skin.get_bind_pose(). Set the value for each draw pass to Transform3D.IDENTITY to use the default behavior, which is what built-in trails use (RibbonTrailMesh and TubeTrailMesh).

---

void particles_set_trails(particles: RID, enable: bool, length_sec: float) 

If enable is true, enables trails for the particles with the specified length_sec in seconds. Equivalent to GPUParticles3D.trail_enabled and GPUParticles3D.trail_lifetime.

---

void particles_set_transform_align(particles: RID, align: ParticlesTransformAlign) 

Sets the transform alignment for the particle system. Equivalent to GPUParticles3D.transform_align.

---

void particles_set_transform_align_axis(particles: RID, rotation_axis: ParticlesTransformAlignAxis) 

Sets which axis to use for transform alignment.

---

void particles_set_transform_align_channel_filter(particles: RID, channel_filter: ParticlesTransformAlignCustomSrc) 

When using Z-Billboarding, which CUSTOM channel to read from.

---

void particles_set_use_local_coordinates(particles: RID, enable: bool) 

If true, particles use local coordinates. If false they use global coordinates. Equivalent to GPUParticles3D.local_coords.

---

void positional_soft_shadow_filter_set_quality(quality: ShadowQuality) 

Sets the filter quality for omni and spot light shadows in 3D. See also ProjectSettings.rendering/lights_and_shadows/positional_shadow/soft_shadow_filter_quality. This parameter is global and cannot be set on a per-viewport basis.

---

RID reflection_probe_create() 

Creates a reflection probe and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all reflection_probe_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

To place in a scene, attach this reflection probe to an instance using instance_set_base() using the returned RID.

Note: The equivalent node is ReflectionProbe.

---

void reflection_probe_set_ambient_color(probe: RID, color: Color) 

Sets the reflection probe's custom ambient light color. Equivalent to ReflectionProbe.ambient_color.

---

void reflection_probe_set_ambient_energy(probe: RID, energy: float) 

Sets the reflection probe's custom ambient light energy. Equivalent to ReflectionProbe.ambient_color_energy.

---

void reflection_probe_set_ambient_mode(probe: RID, mode: ReflectionProbeAmbientMode) 

Sets the reflection probe's ambient light mode. Equivalent to ReflectionProbe.ambient_mode.

---

void reflection_probe_set_as_interior(probe: RID, enable: bool) 

If true, reflections will ignore sky contribution. Equivalent to ReflectionProbe.interior.

---

void reflection_probe_set_blend_distance(probe: RID, blend_distance: float) 

Sets the distance in meters over which a probe blends into the scene.

---

void reflection_probe_set_cull_mask(probe: RID, layers: int) 

Sets the render cull mask for this reflection probe. Only instances with a matching layer will be reflected by this probe. Equivalent to ReflectionProbe.cull_mask.

---

void reflection_probe_set_enable_box_projection(probe: RID, enable: bool) 

If true, uses box projection. This can make reflections look more correct in certain situations. Equivalent to ReflectionProbe.box_projection.

---

void reflection_probe_set_enable_shadows(probe: RID, enable: bool) 

If true, computes shadows in the reflection probe. This makes the reflection much slower to compute. Equivalent to ReflectionProbe.enable_shadows.

---

void reflection_probe_set_intensity(probe: RID, intensity: float) 

Sets the intensity of the reflection probe. Intensity modulates the strength of the reflection. Equivalent to ReflectionProbe.intensity.

---

void reflection_probe_set_max_distance(probe: RID, distance: float) 

Sets the max distance away from the probe an object can be before it is culled. Equivalent to ReflectionProbe.max_distance.

---

void reflection_probe_set_mesh_lod_threshold(probe: RID, pixels: float) 

Sets the mesh level of detail to use in the reflection probe rendering. Higher values will use less detailed versions of meshes that have LOD variations generated, which can improve performance. Equivalent to ReflectionProbe.mesh_lod_threshold.

---

void reflection_probe_set_origin_offset(probe: RID, offset: Vector3) 

Sets the origin offset to be used when this reflection probe is in box project mode. Equivalent to ReflectionProbe.origin_offset.

---

void reflection_probe_set_reflection_mask(probe: RID, layers: int) 

Sets the render reflection mask for this reflection probe. Only instances with a matching layer will have reflections applied from this probe. Equivalent to ReflectionProbe.reflection_mask.

---

void reflection_probe_set_resolution(probe: RID, resolution: int) 

Deprecated: This method has not done anything since Godot 3.

Deprecated. This method does nothing.

---

void reflection_probe_set_size(probe: RID, size: Vector3) 

Sets the size of the area that the reflection probe will capture. Equivalent to ReflectionProbe.size.

---

void reflection_probe_set_update_mode(probe: RID, mode: ReflectionProbeUpdateMode) 

Sets how often the reflection probe updates. Can either be once or every frame.

---

void request_frame_drawn_callback(callable: Callable) 

Schedules a callback to the given callable after a frame has been drawn.

---

RID scenario_create() 

Creates a scenario and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all scenario_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

The scenario is the 3D world that all the visual instances exist in.

---

void scenario_set_camera_attributes(scenario: RID, effects: RID) 

Sets the camera attributes (effects) that will be used with this scenario. See also CameraAttributes.

---

void scenario_set_compositor(scenario: RID, compositor: RID) 

Sets the compositor (compositor) that will be used with this scenario. See also Compositor.

---

void scenario_set_environment(scenario: RID, environment: RID) 

Sets the environment that will be used with this scenario. See also Environment.

---

void scenario_set_fallback_environment(scenario: RID, environment: RID) 

Sets the fallback environment to be used by this scenario. The fallback environment is used if no environment is set. Internally, this is used by the editor to provide a default environment.

---

void screen_space_roughness_limiter_set_active(enable: bool, amount: float, limit: float) 

Sets the screen-space roughness limiter parameters, such as whether it should be enabled and its thresholds. Equivalent to ProjectSettings.rendering/anti_aliasing/screen_space_roughness_limiter/enabled, ProjectSettings.rendering/anti_aliasing/screen_space_roughness_limiter/amount and ProjectSettings.rendering/anti_aliasing/screen_space_roughness_limiter/limit.

---

void set_boot_image(image: Image, color: Color, scale: bool, use_filter: bool = true) 

Deprecated: Use set_boot_image_with_stretch() instead.

Sets a boot image. The color defines the background color. The value of scale indicates if the image will be scaled to fit the screen size. If use_filter is true, the image will be scaled with linear interpolation. If use_filter is false, the image will be scaled with nearest-neighbor interpolation.

---

void set_boot_image_with_stretch(image: Image, color: Color, stretch_mode: SplashStretchMode, use_filter: bool = true) 

Sets a boot image. The color defines the background color. The value of stretch_mode indicates how the image will be stretched (see SplashStretchMode for possible values). If use_filter is true, the image will be scaled with linear interpolation. If use_filter is false, the image will be scaled with nearest-neighbor interpolation.

---

void set_debug_generate_wireframes(generate: bool) 

If generate is true, generates debug wireframes for all meshes that are loaded when using the Compatibility renderer. By default, the engine does not generate debug wireframes at runtime, since they slow down loading of assets and take up VRAM.

Note: You must call this method before loading any meshes when using the Compatibility renderer. Otherwise, wireframes will not be used.

---

void set_default_clear_color(color: Color) 

Sets the default clear color which is used when a specific clear color has not been selected. See also get_default_clear_color().

---

RID shader_create() 

Creates an empty shader and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all shader_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

Note: The equivalent resource is Shader.

---

String shader_get_code(shader: RID) const 

Returns a shader's source code as a string.

---

RID shader_get_default_texture_parameter(shader: RID, name: StringName, index: int = 0) const 

Returns a default texture from a shader searched by name.

Note: If the sampler array is used use index to access the specified texture.

---

Variant shader_get_parameter_default(shader: RID, name: StringName) const 

Returns the default value for the specified shader uniform. This is usually the value written in the shader source code.

---

void shader_set_code(shader: RID, code: String) 

Sets the shader's source code (which triggers recompilation after being changed).

---

void shader_set_default_texture_parameter(shader: RID, name: StringName, texture: RID, index: int = 0) 

Sets a shader's default texture. Overwrites the texture given by name.

Note: If the sampler array is used use index to access the specified texture.

---

void shader_set_path_hint(shader: RID, path: String) 

Sets the path hint for the specified shader. This should generally match the Shader resource's Resource.resource_path.

---

void skeleton_allocate_data(skeleton: RID, bones: int, is_2d_skeleton: bool = false) 

Allocates data for this skeleton using the number of bones specified in bones. If is_2d_skeleton is true, the skeleton will be treated as a 2D skeleton instead of a 3D skeleton. See also skeleton_get_bone_count().

---

Transform3D skeleton_bone_get_transform(skeleton: RID, bone: int) const 

Returns the Transform3D set for a specific bone of this skeleton.

---

Transform2D skeleton_bone_get_transform_2d(skeleton: RID, bone: int) const 

Returns the Transform2D set for a specific bone of this skeleton.

---

void skeleton_bone_set_transform(skeleton: RID, bone: int, transform: Transform3D) 

Sets the Transform3D for a specific bone of this skeleton.

---

void skeleton_bone_set_transform_2d(skeleton: RID, bone: int, transform: Transform2D) 

Sets the Transform2D for a specific bone of this skeleton.

---

RID skeleton_create() 

Creates a skeleton and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all skeleton_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

---

int skeleton_get_bone_count(skeleton: RID) const 

Returns the number of bones allocated for this skeleton. See also skeleton_allocate_data().

---

void skeleton_set_base_transform_2d(skeleton: RID, base_transform: Transform2D) 

Sets the base Transform2D to use for the specified skeleton.

---

Image sky_bake_panorama(sky: RID, energy: float, bake_irradiance: bool, size: Vector2i) 

Generates and returns an Image containing the radiance map for the specified sky RID. This supports built-in sky material and custom sky shaders. If bake_irradiance is true, the irradiance map is saved instead of the radiance map. The radiance map is used to render reflected light, while the irradiance map is used to render ambient light. See also environment_bake_panorama().

Note: The image is saved using linear encoding without any tonemapping performed, which means it will look too dark if viewed directly in an image editor. energy values above 1.0 can be used to brighten the resulting image.

Note: size should be a 2:1 aspect ratio for the generated panorama to have square pixels. For radiance maps, there is no point in using a height greater than Sky.radiance_size, as it won't increase detail. Irradiance maps only contain low-frequency data, so there is usually no point in going past a size of 128×64 pixels when saving an irradiance map.

---

RID sky_create() 

Creates an empty sky and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all sky_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

---

void sky_set_material(sky: RID, material: RID) 

Sets the material that the sky uses to render the background, ambient and reflection maps.

---

void sky_set_mode(sky: RID, mode: SkyMode) 

Sets the process mode of the sky specified by the sky RID. Equivalent to Sky.process_mode.

---

void sky_set_radiance_size(sky: RID, radiance_size: int) 

Sets the radiance_size of the sky specified by the sky RID (in pixels). Equivalent to Sky.radiance_size.

---

RID spot_light_create() 

Creates a spot light and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID can be used in most light_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

To place in a scene, attach this spot light to an instance using instance_set_base() using the returned RID.

---

void sub_surface_scattering_set_quality(quality: SubSurfaceScatteringQuality) 

Sets ProjectSettings.rendering/environment/subsurface_scattering/subsurface_scattering_quality to use when rendering materials that have subsurface scattering enabled.

---

void sub_surface_scattering_set_scale(scale: float, depth_scale: float) 

Sets the ProjectSettings.rendering/environment/subsurface_scattering/subsurface_scattering_scale and ProjectSettings.rendering/environment/subsurface_scattering/subsurface_scattering_depth_scale to use when rendering materials that have subsurface scattering enabled.

---

RID texture_2d_create(image: Image) 

Creates a 2-dimensional texture and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all texture_2d_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

Note: The equivalent resource is Texture2D.

Note: Not to be confused with RenderingDevice.texture_create(), which creates the graphics API's own texture type as opposed to the Godot-specific Texture2D resource.

---

Image texture_2d_get(texture: RID) const 

Returns an Image instance from the given texture RID.

Example: Get the test texture from get_test_texture() and apply it to a Sprite2D node:

```gdscript
var texture_rid = RenderingServer.get_test_texture()
var texture = ImageTexture.create_from_image(RenderingServer.texture_2d_get(texture_rid))
$Sprite2D.texture = texture
```

---

Image texture_2d_layer_get(texture: RID, layer: int) const 

Returns an Image instance from the given texture RID and layer.

---

RID texture_2d_layered_create(layers: Array[Image], layered_type: TextureLayeredType) 

Creates a 2-dimensional layered texture and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all texture_2d_layered_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

Note: The equivalent resource is TextureLayered.

---

RID texture_2d_layered_placeholder_create(layered_type: TextureLayeredType) 

Creates a placeholder for a 2-dimensional layered texture and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all texture_2d_layered_* RenderingServer functions, although it does nothing when used. See also texture_2d_placeholder_create().

Note: The equivalent resource is PlaceholderTextureLayered.

---

RID texture_2d_placeholder_create() 

Creates a placeholder for a 2-dimensional layered texture and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all texture_2d_layered_* RenderingServer functions, although it does nothing when used. See also texture_2d_layered_placeholder_create().

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

Note: The equivalent resource is PlaceholderTexture2D.

---

void texture_2d_update(texture: RID, image: Image, layer: int) 

Updates the texture specified by the texture RID with the data in image. A layer must also be specified, which should be 0 when updating a single-layer texture (Texture2D).

Note: The image must have the same width, height and format as the current texture data. Otherwise, an error will be printed and the original texture won't be modified. If you need to use different width, height or format, use texture_replace() instead.

---

RID texture_3d_create(format: Format, width: int, height: int, depth: int, mipmaps: bool, data: Array[Image]) 

Note: The equivalent resource is Texture3D.

---

Array[Image] texture_3d_get(texture: RID) const 

Returns 3D texture data as an array of Images for the specified texture RID.

---

RID texture_3d_placeholder_create() 

Creates a placeholder for a 3-dimensional texture and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all texture_3d_* RenderingServer functions, although it does nothing when used.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

Note: The equivalent resource is PlaceholderTexture3D.

---

void texture_3d_update(texture: RID, data: Array[Image]) 

Updates the texture specified by the texture RID's data with the data in data. All the texture's layers must be replaced at once.

Note: The texture must have the same width, height, depth and format as the current texture data. Otherwise, an error will be printed and the original texture won't be modified. If you need to use different width, height, depth or format, use texture_replace() instead.

---

RID texture_create_from_native_handle(type: TextureType, format: Format, native_handle: int, width: int, height: int, depth: int, layers: int = 1, layered_type: TextureLayeredType = 0) 

Creates a texture based on a native handle that was created outside of Godot's renderer.

Note: If using only the rendering device renderer, it's recommend to use RenderingDevice.texture_create_from_extension() together with texture_rd_create(), rather than this method. This way, the texture's format and usage can be controlled more effectively.

---

void texture_drawable_blit_rect(textures: Array[RID], rect: Rect2i, material: RID, modulate: Color, source_textures: Array[RID], to_mipmap: int = 0) 

Draws to rect on up to 4 given Drawable textures, using a TextureBlit Shader from material. modulate and up to 4 source_textures are uniforms for the Shader to process with. to_mipmap can specify to perform this draw to a lower mipmap level.

Note: All textures must be the same size and format.

---

RID texture_drawable_create(width: int, height: int, format: TextureDrawableFormat, color: Color = Color(1, 1, 1, 1), with_mipmaps: bool = false) 

Creates a 2-dimensional texture and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all texture_drawable* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

Note: The equivalent resource is DrawableTexture2D.

---

void texture_drawable_generate_mipmaps(texture: RID) 

Calculates new MipMaps for the given Drawable texture.

---

RID texture_drawable_get_default_material() const 

Returns a ShaderMaterial with the default texture_blit Shader.

---

Format texture_get_format(texture: RID) const 

Returns the format for the texture.

---

int texture_get_native_handle(texture: RID, srgb: bool = false) const 

Returns the internal graphics handle for this texture object. For use when communicating with third-party APIs mostly with GDExtension.

srgb should be true when the texture uses nonlinear sRGB encoding and false when the texture uses linear encoding.

Note: This function returns a uint64_t which internally maps to a GLuint (OpenGL) or VkImage (Vulkan).

---

String texture_get_path(texture: RID) const 

Returns the resource path (starting with res:// or uid://) for the specified texture RID. Returns an empty String if the resource is built-in. See also texture_set_path().

---

RID texture_get_rd_texture(texture: RID, srgb: bool = false) const 

Returns a texture RID that can be used with RenderingDevice.

srgb should be true when the texture uses nonlinear sRGB encoding and false when the texture uses linear encoding.

---

RID texture_proxy_create(base: RID) 

Deprecated: ProxyTexture was removed in Godot 4.

This method does nothing and always returns an invalid RID.

---

void texture_proxy_update(texture: RID, proxy_to: RID) 

Deprecated: ProxyTexture was removed in Godot 4.

This method does nothing.

---

RID texture_rd_create(rd_texture: RID, layer_type: TextureLayeredType = 0) 

Creates a new texture object based on a texture created directly on the RenderingDevice. If the texture contains layers, layer_type is used to define the layer type.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

Note: The RenderingServer's free_rid() won't free the underlying rd_texture, you will want to free the rd_texture using RenderingDevice.free_rid().

---

void texture_replace(texture: RID, by_texture: RID) 

Replaces texture's texture data by the texture specified by the by_texture RID, without changing texture's RID.

---

void texture_set_force_redraw_if_visible(texture: RID, enable: bool) 

Sets whether the texture RID should force redrawing when it's visible on screen when OS.low_processor_usage_mode is true. This is used by AnimatedTexture to force redrawing.

---

void texture_set_path(texture: RID, path: String) 

Sets the resource path for this texture RID. See also texture_get_path().

Note: This is purely a hint and does not cause the texture to be automatically saved when set to a res:// path.

---

void texture_set_size_override(texture: RID, width: int, height: int) 

Sets the size at which the texture should be displayed in 2D, ignoring its original size. This does not rescale the texture data itself, only how it is drawn in 2D. Set width and height to 0 to disable the size override.

---

void viewport_attach_camera(viewport: RID, camera: RID) 

Sets a viewport's camera.

---

void viewport_attach_canvas(viewport: RID, canvas: RID) 

Sets a viewport's canvas.

---

void viewport_attach_to_screen(viewport: RID, rect: Rect2 = Rect2(0, 0, 0, 0), screen: int = 0) 

Copies the viewport to a region of the screen specified by rect. If viewport_set_render_direct_to_screen() is true, then the viewport does not use a framebuffer and the contents of the viewport are rendered directly to screen. However, note that the root viewport is drawn last, therefore it will draw over the screen. Accordingly, you must set the root viewport to an area that does not cover the area that you have attached this viewport to.

For example, you can set the root viewport to not render at all with the following code:

```
func _ready():
    RenderingServer.viewport_attach_to_screen(get_viewport().get_viewport_rid(), Rect2())
    RenderingServer.viewport_attach_to_screen($Viewport.get_viewport_rid(), Rect2(0, 0, 600, 600))
```

Using this can result in significant optimization, especially on lower-end devices. However, it comes at the cost of having to manage your viewports manually. For further optimization, see viewport_set_render_direct_to_screen().

---

RID viewport_create() 

Creates an empty viewport and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all viewport_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

Note: The equivalent node is Viewport.

---

float viewport_get_measured_render_time_cpu(viewport: RID) const 

Returns the CPU time taken to render the last frame in milliseconds. This only includes time spent in rendering-related operations; scripts' _process functions and other engine subsystems are not included in this readout. To get a complete readout of CPU time spent to render the scene, sum the render times of all viewports that are drawn every frame plus get_frame_setup_time_cpu(). Unlike Engine.get_frames_per_second(), this method will accurately reflect CPU utilization even if framerate is capped via V-Sync or Engine.max_fps. See also viewport_get_measured_render_time_gpu().

Note: Requires measurements to be enabled on the specified viewport using viewport_set_measure_render_time(). Otherwise, this method returns 0.0.

---

float viewport_get_measured_render_time_gpu(viewport: RID) const 

Returns the GPU time taken to render the last frame in milliseconds. To get a complete readout of GPU time spent to render the scene, sum the render times of all viewports that are drawn every frame. Unlike Engine.get_frames_per_second(), this method accurately reflects GPU utilization even if framerate is capped via V-Sync or Engine.max_fps. See also viewport_get_measured_render_time_cpu().

Note: Requires measurements to be enabled on the specified viewport using viewport_set_measure_render_time(). Otherwise, this method returns 0.0.

Note: When GPU utilization is low enough during a certain period of time, GPUs will decrease their power state (which in turn decreases core and memory clock speeds). This can cause the reported GPU time to increase if GPU utilization is kept low enough by a framerate cap (compared to what it would be at the GPU's highest power state). Keep this in mind when benchmarking using viewport_get_measured_render_time_gpu(). This behavior can be overridden in the graphics driver settings at the cost of higher power usage.

---

int viewport_get_render_info(viewport: RID, type: ViewportRenderInfoType, info: ViewportRenderInfo) 

Returns a statistic about the rendering engine which can be used for performance profiling. This is separated into render pass types, each of them having the same infos you can query (different passes will return different values).

See also get_rendering_info(), which returns global information across all viewports.

Note: Viewport rendering information is not available until at least 2 frames have been rendered by the engine. If rendering information is not available, viewport_get_render_info() returns 0. To print rendering information in _ready() successfully, use the following:

```gdscript
func _ready():
    for _i in 2:
        await get_tree().process_frame
    print(
            RenderingServer.viewport_get_render_info(get_viewport().get_viewport_rid(),
            RenderingServer.VIEWPORT_RENDER_INFO_TYPE_VISIBLE,
            RenderingServer.VIEWPORT_RENDER_INFO_DRAW_CALLS_IN_FRAME)
    )
```

---

RID viewport_get_render_target(viewport: RID) const 

Returns the render target for the viewport.

---

RID viewport_get_texture(viewport: RID) const 

Returns the viewport's last rendered frame.

---

ViewportUpdateMode viewport_get_update_mode(viewport: RID) const 

Returns the viewport's update mode.

Warning: Calling this from any thread other than the rendering thread will be detrimental to performance.

---

void viewport_remove_canvas(viewport: RID, canvas: RID) 

Detaches a viewport from a canvas.

---

void viewport_set_active(viewport: RID, active: bool) 

If true, sets the viewport active, else sets it inactive.

---

void viewport_set_anisotropic_filtering_level(viewport: RID, anisotropic_filtering_level: ViewportAnisotropicFiltering) 

Sets the maximum number of samples to take when using anisotropic filtering on textures (as a power of two). A higher sample count will result in sharper textures at oblique angles, but is more expensive to compute. A value of 0 forcibly disables anisotropic filtering, even on materials where it is enabled.

The anisotropic filtering level also affects decals and light projectors if they are configured to use anisotropic filtering. See ProjectSettings.rendering/textures/decals/filter and ProjectSettings.rendering/textures/light_projectors/filter.

Note: In 3D, for this setting to have an effect, set BaseMaterial3D.texture_filter to BaseMaterial3D.TEXTURE_FILTER_LINEAR_WITH_MIPMAPS_ANISOTROPIC or BaseMaterial3D.TEXTURE_FILTER_NEAREST_WITH_MIPMAPS_ANISOTROPIC on materials.

Note: In 2D, for this setting to have an effect, set CanvasItem.texture_filter to CanvasItem.TEXTURE_FILTER_LINEAR_WITH_MIPMAPS_ANISOTROPIC or CanvasItem.TEXTURE_FILTER_NEAREST_WITH_MIPMAPS_ANISOTROPIC on the CanvasItem node displaying the texture (or in CanvasTexture). However, anisotropic filtering is rarely useful in 2D, so only enable it for textures in 2D if it makes a meaningful visual difference.

---

void viewport_set_canvas_cull_mask(viewport: RID, canvas_cull_mask: int) 

Sets the rendering mask associated with this Viewport. Only CanvasItem nodes with a matching rendering visibility layer will be rendered by this Viewport.

---

void viewport_set_canvas_stacking(viewport: RID, canvas: RID, layer: int, sublayer: int) 

Sets the stacking order for a viewport's canvas.

layer is the actual canvas layer, while sublayer specifies the stacking order of the canvas among those in the same layer.

Note: layer should be between CANVAS_LAYER_MIN and CANVAS_LAYER_MAX (inclusive). Any other value will wrap around.

---

void viewport_set_canvas_transform(viewport: RID, canvas: RID, offset: Transform2D) 

Sets the transformation of a viewport's canvas.

---

void viewport_set_clear_mode(viewport: RID, clear_mode: ViewportClearMode) 

Sets the clear mode of a viewport.

---

void viewport_set_debug_draw(viewport: RID, draw: ViewportDebugDraw) 

Sets the debug draw mode of a viewport.

---

void viewport_set_default_canvas_item_texture_filter(viewport: RID, filter: CanvasItemTextureFilter) 

Sets the default texture filtering mode for the specified viewport RID.

---

void viewport_set_default_canvas_item_texture_repeat(viewport: RID, repeat: CanvasItemTextureRepeat) 

Sets the default texture repeat mode for the specified viewport RID.

---

void viewport_set_disable_2d(viewport: RID, disable: bool) 

If true, the viewport's canvas (i.e. 2D and GUI elements) is not rendered.

---

void viewport_set_disable_3d(viewport: RID, disable: bool) 

If true, the viewport's 3D elements are not rendered.

---

void viewport_set_environment_mode(viewport: RID, mode: ViewportEnvironmentMode) 

Sets the viewport's environment mode which allows enabling or disabling rendering of 3D environment over 2D canvas. When disabled, 2D will not be affected by the environment. When enabled, 2D will be affected by the environment if the environment background mode is ENV_BG_CANVAS. The default behavior is to inherit the setting from the viewport's parent. If the topmost parent is also set to VIEWPORT_ENVIRONMENT_INHERIT, then the behavior will be the same as if it was set to VIEWPORT_ENVIRONMENT_ENABLED.

---

void viewport_set_fsr_sharpness(viewport: RID, sharpness: float) 

Determines how sharp the upscaled image will be when using the FSR upscaling mode. Sharpness halves with every whole number. Values go from 0.0 (sharpest) to 2.0. Values above 2.0 won't make a visible difference.

---

void viewport_set_global_canvas_transform(viewport: RID, transform: Transform2D) 

Sets the viewport's global transformation matrix.

---

void viewport_set_measure_render_time(viewport: RID, enable: bool) 

Sets the measurement for the given viewport RID (obtained using Viewport.get_viewport_rid()). Once enabled, viewport_get_measured_render_time_cpu() and viewport_get_measured_render_time_gpu() will return values greater than 0.0 when queried with the given viewport.

---

void viewport_set_msaa_2d(viewport: RID, msaa: ViewportMSAA) 

Sets the multisample antialiasing mode for 2D/Canvas on the specified viewport RID. Equivalent to ProjectSettings.rendering/anti_aliasing/quality/msaa_2d or Viewport.msaa_2d.

---

void viewport_set_msaa_3d(viewport: RID, msaa: ViewportMSAA) 

Sets the multisample antialiasing mode for 3D on the specified viewport RID. Equivalent to ProjectSettings.rendering/anti_aliasing/quality/msaa_3d or Viewport.msaa_3d.

---

void viewport_set_occlusion_culling_build_quality(quality: ViewportOcclusionCullingBuildQuality) 

Sets the ProjectSettings.rendering/occlusion_culling/bvh_build_quality to use for occlusion culling. This parameter is global and cannot be set on a per-viewport basis.

---

void viewport_set_occlusion_rays_per_thread(rays_per_thread: int) 

Sets the ProjectSettings.rendering/occlusion_culling/occlusion_rays_per_thread to use for occlusion culling. This parameter is global and cannot be set on a per-viewport basis.

---

void viewport_set_parent_viewport(viewport: RID, parent_viewport: RID) 

Sets the viewport's parent to the viewport specified by the parent_viewport RID.

---

void viewport_set_positional_shadow_atlas_quadrant_subdivision(viewport: RID, quadrant: int, subdivision: int) 

Sets the number of subdivisions to use in the specified shadow atlas quadrant for omni and spot shadows. See also Viewport.set_positional_shadow_atlas_quadrant_subdiv().

---

void viewport_set_positional_shadow_atlas_size(viewport: RID, size: int, use_16_bits: bool = false) 

Sets the size of the shadow atlas's images (used for omni and spot lights) on the viewport specified by the viewport RID. The value is rounded up to the nearest power of 2. If use_16_bits is true, use 16 bits for the omni/spot shadow depth map. Enabling this results in shadows having less precision and may result in shadow acne, but can lead to performance improvements on some devices.

Note: If this is set to 0, no positional shadows will be visible at all. This can improve performance significantly on low-end systems by reducing both the CPU and GPU load (as fewer draw calls are needed to draw the scene without shadows).

---

void viewport_set_render_direct_to_screen(viewport: RID, enabled: bool) 

If true, render the contents of the viewport directly to screen. This allows a low-level optimization where you can skip drawing a viewport to the root viewport. While this optimization can result in a significant increase in speed (especially on older devices), it comes at a cost of usability. When this is enabled, you cannot read from the viewport or from the screen_texture. You also lose the benefit of certain window settings, such as the various stretch modes. Another consequence to be aware of is that in 2D the rendering happens in window coordinates, so if you have a viewport that is double the size of the window, and you set this, then only the portion that fits within the window will be drawn, no automatic scaling is possible, even if your game scene is significantly larger than the window size.

---

void viewport_set_scaling_3d_mode(viewport: RID, scaling_3d_mode: ViewportScaling3DMode) 

Sets the 3D resolution scaling mode. Bilinear scaling renders at different resolution to either undersample or supersample the viewport. FidelityFX Super Resolution 1.0, abbreviated to FSR, is an upscaling technology that produces high quality images at fast framerates by using a spatially aware upscaling algorithm. FSR is slightly more expensive than bilinear, but it produces significantly higher image quality. FSR should be used where possible.

---

void viewport_set_scaling_3d_scale(viewport: RID, scale: float) 

Scales the 3D render buffer based on the viewport size uses an image filter specified in ViewportScaling3DMode to scale the output image to the full viewport size. Values lower than 1.0 can be used to speed up 3D rendering at the cost of quality (undersampling). Values greater than 1.0 are only valid for bilinear mode and can be used to improve 3D rendering quality at a high performance cost (supersampling). See also ViewportMSAA for multi-sample antialiasing, which is significantly cheaper but only smoothens the edges of polygons.

When using FSR upscaling, AMD recommends exposing the following values as preset options to users "Ultra Quality: 0.77", "Quality: 0.67", "Balanced: 0.59", "Performance: 0.5" instead of exposing the entire scale.

---

void viewport_set_scenario(viewport: RID, scenario: RID) 

Sets a viewport's scenario. The scenario contains information about environment information, reflection atlas, etc.

---

void viewport_set_screen_space_aa(viewport: RID, mode: ViewportScreenSpaceAA) 

Sets the viewport's screen-space antialiasing mode. Equivalent to ProjectSettings.rendering/anti_aliasing/quality/screen_space_aa or Viewport.screen_space_aa.

---

void viewport_set_sdf_oversize_and_scale(viewport: RID, oversize: ViewportSDFOversize, scale: ViewportSDFScale) 

Sets the viewport's 2D signed distance field ProjectSettings.rendering/2d/sdf/oversize and ProjectSettings.rendering/2d/sdf/scale. This is used when sampling the signed distance field in CanvasItem shaders as well as GPUParticles2D collision. This is not used by SDFGI in 3D rendering.

---

void viewport_set_size(viewport: RID, width: int, height: int, view_count: int = 1) 

Sets the viewport's width and height in pixels. Optionally the view_count can be set to increase the number of view layers for stereo rendering.

---

void viewport_set_snap_2d_transforms_to_pixel(viewport: RID, enabled: bool) 

If true, canvas item transforms (i.e. origin position) are snapped to the nearest pixel when rendering. This can lead to a crisper appearance at the cost of less smooth movement, especially when Camera2D smoothing is enabled. Equivalent to ProjectSettings.rendering/2d/snap/snap_2d_transforms_to_pixel.

---

void viewport_set_snap_2d_vertices_to_pixel(viewport: RID, enabled: bool) 

If true, canvas item vertices (i.e. polygon points) are snapped to the nearest pixel when rendering. This can lead to a crisper appearance at the cost of less smooth movement, especially when Camera2D smoothing is enabled. Equivalent to ProjectSettings.rendering/2d/snap/snap_2d_vertices_to_pixel.

---

void viewport_set_texture_mipmap_bias(viewport: RID, mipmap_bias: float) 

Affects the final texture sharpness by reading from a lower or higher mipmap (also called "texture LOD bias"). Negative values make mipmapped textures sharper but grainier when viewed at a distance, while positive values make mipmapped textures blurrier (even when up close). To get sharper textures at a distance without introducing too much graininess, set this between -0.75 and 0.0. Enabling temporal antialiasing (ProjectSettings.rendering/anti_aliasing/quality/use_taa) can help reduce the graininess visible when using negative mipmap bias.

Note: When the 3D scaling mode is set to FSR 1.0, this value is used to adjust the automatic mipmap bias which is calculated internally based on the scale factor. The formula for this is -log2(1.0 / scale) + mipmap_bias.

Note: This method is only supported in the Forward+ and Mobile renderers, not Compatibility. In Compatibility, this method is always treated as if mipmap_bias was set to 0.0.

---

void viewport_set_transparent_background(viewport: RID, enabled: bool) 

If true, the viewport renders its background as transparent.

---

void viewport_set_update_mode(viewport: RID, update_mode: ViewportUpdateMode) 

Sets when the viewport should be updated.

---

void viewport_set_use_debanding(viewport: RID, enable: bool) 

Equivalent to Viewport.use_debanding. See also ProjectSettings.rendering/anti_aliasing/quality/use_debanding.

---

void viewport_set_use_hdr_2d(viewport: RID, enabled: bool) 

If true, 2D rendering will use a high dynamic range (HDR) RGBA16 format framebuffer. Additionally, 2D rendering will be performed on linear values and will be converted using the appropriate transfer function immediately before blitting to the screen (if the Viewport is attached to the screen).

Practically speaking, this means that the end result of the Viewport will not be clamped to the 0-1 range and can be used in 3D rendering without color encoding adjustments. This allows 2D rendering to take advantage of effects requiring high dynamic range (e.g. 2D glow) as well as substantially improves the appearance of effects requiring highly detailed gradients. This setting has the same effect as Viewport.use_hdr_2d.

---

void viewport_set_use_occlusion_culling(viewport: RID, enable: bool) 

If true, enables occlusion culling on the specified viewport. Equivalent to ProjectSettings.rendering/occlusion_culling/use_occlusion_culling.

---

void viewport_set_use_taa(viewport: RID, enable: bool) 

If true, use temporal antialiasing. Equivalent to ProjectSettings.rendering/anti_aliasing/quality/use_taa or Viewport.use_taa.

---

void viewport_set_use_xr(viewport: RID, use_xr: bool) 

If true, the viewport uses augmented or virtual reality technologies. See XRInterface.

---

void viewport_set_vrs_mode(viewport: RID, mode: ViewportVRSMode) 

Sets the Variable Rate Shading (VRS) mode for the viewport. If the GPU does not support VRS, this property is ignored. Equivalent to ProjectSettings.rendering/vrs/mode.

---

void viewport_set_vrs_texture(viewport: RID, texture: RID) 

The texture to use when the VRS mode is set to VIEWPORT_VRS_TEXTURE. Equivalent to ProjectSettings.rendering/vrs/texture.

---

void viewport_set_vrs_update_mode(viewport: RID, mode: ViewportVRSUpdateMode) 

Sets the update mode for Variable Rate Shading (VRS) for the viewport. VRS requires the input texture to be converted to the format usable by the VRS method supported by the hardware. The update mode defines how often this happens. If the GPU does not support VRS, or VRS is not enabled, this property is ignored.

If set to VIEWPORT_VRS_UPDATE_ONCE, the input texture is copied once and the mode is changed to VIEWPORT_VRS_UPDATE_DISABLED.

---

RID visibility_notifier_create() 

Creates a new 3D visibility notifier object and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all visibility_notifier_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

To place in a scene, attach this notifier to an instance using instance_set_base() using the returned RID.

Note: The equivalent node is VisibleOnScreenNotifier3D.

---

void visibility_notifier_set_aabb(notifier: RID, aabb: AABB) 

Sets the AABB of the specified visibility notifier.

---

void visibility_notifier_set_callbacks(notifier: RID, enter_callable: Callable, exit_callable: Callable) 

Sets the methods to be called when the notifier enters or exits the view.

---

void voxel_gi_allocate_data(voxel_gi: RID, to_cell_xform: Transform3D, aabb: AABB, octree_size: Vector3i, octree_cells: PackedByteArray, data_cells: PackedByteArray, distance_field: PackedByteArray, level_counts: PackedInt32Array) 

Allocates and initializes the voxel GI data for the specified voxel_gi RID. octree_cells must be a multiple of 32. octree_cells must be double the size of data_cells. The allocated data can be retrieved later using the various voxel_gi_get_* methods.

---

RID voxel_gi_create() 

Creates a new voxel-based global illumination object and adds it to the RenderingServer. It can be accessed with the RID that is returned. This RID will be used in all voxel_gi_* RenderingServer functions.

Once finished with your RID, you will want to free the RID using the RenderingServer's free_rid() method.

Note: The equivalent node is VoxelGI.

---

PackedByteArray voxel_gi_get_data_cells(voxel_gi: RID) const 

Returns the data cells for the specified voxel GI data instance. See also voxel_gi_allocate_data().

---

PackedByteArray voxel_gi_get_distance_field(voxel_gi: RID) const 

Returns the distance field data for the specified voxel GI data instance. See also voxel_gi_allocate_data().

---

PackedInt32Array voxel_gi_get_level_counts(voxel_gi: RID) const 

Returns the level counts for the specified voxel GI data instance. See also voxel_gi_allocate_data().

---

PackedByteArray voxel_gi_get_octree_cells(voxel_gi: RID) const 

Returns the octree cell data for the specified voxel GI data instance. See also voxel_gi_allocate_data().

---

Vector3i voxel_gi_get_octree_size(voxel_gi: RID) const 

Returns the octree size for the specified voxel GI data instance, which corresponds to the number of subdivisions per axis. This can be viewed in the editor by hovering the Bake VoxelGI button at the top of the 3D editor viewport when a VoxelGI node is selected and looking at the Subdivisions field in the tooltip.

---

Transform3D voxel_gi_get_to_cell_xform(voxel_gi: RID) const 

Returns the transform to cell space for the specified voxel GI data instance. See also voxel_gi_allocate_data().

---

void voxel_gi_set_baked_exposure_normalization(voxel_gi: RID, baked_exposure: float) 

Used to inform the renderer what exposure normalization value was used while baking the voxel gi. This value will be used and modulated at run time to ensure that the voxel gi maintains a consistent level of exposure even if the scene-wide exposure normalization is changed at run time. For more information see camera_attributes_set_exposure().

---

void voxel_gi_set_bias(voxel_gi: RID, bias: float) 

Sets the VoxelGIData.bias value to use on the specified voxel_gi's RID.

---

void voxel_gi_set_dynamic_range(voxel_gi: RID, range: float) 

Sets the VoxelGIData.dynamic_range value to use on the specified voxel_gi's RID.

---

void voxel_gi_set_energy(voxel_gi: RID, energy: float) 

Sets the VoxelGIData.energy value to use on the specified voxel_gi's RID.

---

void voxel_gi_set_interior(voxel_gi: RID, enable: bool) 

Sets the VoxelGIData.interior value to use on the specified voxel_gi's RID.

---

void voxel_gi_set_normal_bias(voxel_gi: RID, bias: float) 

Sets the VoxelGIData.normal_bias value to use on the specified voxel_gi's RID.

---

void voxel_gi_set_propagation(voxel_gi: RID, amount: float) 

Sets the VoxelGIData.propagation value to use on the specified voxel_gi's RID.

---

void voxel_gi_set_quality(quality: VoxelGIQuality) 

Sets the ProjectSettings.rendering/global_illumination/voxel_gi/quality value to use when rendering. This parameter is global and cannot be set on a per-VoxelGI basis.

---

void voxel_gi_set_use_two_bounces(voxel_gi: RID, enable: bool) 

Sets the VoxelGIData.use_two_bounces value to use on the specified voxel_gi's RID.
# RenderSceneBuffers

Inherits: RefCounted < Object

Inherited By: RenderSceneBuffersExtension, RenderSceneBuffersRD

Abstract scene buffers object, created for each viewport for which 3D rendering is done.

## Description

Abstract scene buffers object, created for each viewport for which 3D rendering is done. It manages any additional buffers used during rendering and will discard buffers when the viewport is resized. See also RenderSceneBuffersRD.

Note: This is an internal rendering server object. Do not instantiate this class from a script.

## Methods

void | configure(config: RenderSceneBuffersConfiguration)

---

## Method Descriptions

void configure(config: RenderSceneBuffersConfiguration) 

This method is called by the rendering server when the associated viewport's configuration is changed. It will discard the old buffers and recreate the internal buffers used.
# RenderSceneBuffersConfiguration

Inherits: RefCounted < Object

Configuration object used to setup a RenderSceneBuffers object.

## Description

This configuration object is created and populated by the render engine on a viewport change and used to (re)configure a RenderSceneBuffers object.

## Properties

ViewportAnisotropicFiltering | anisotropic_filtering_level | 2
float | fsr_sharpness | 0.0
Vector2i | internal_size | Vector2i(0, 0)
ViewportMSAA | msaa_3d | 0
RID | render_target | RID()
ViewportScaling3DMode | scaling_3d_mode | 255
ViewportScreenSpaceAA | screen_space_aa | 0
Vector2i | target_size | Vector2i(0, 0)
float | texture_mipmap_bias | 0.0
int | view_count | 1

---

## Property Descriptions

ViewportAnisotropicFiltering anisotropic_filtering_level = 2 

- void set_anisotropic_filtering_level(value: ViewportAnisotropicFiltering)
- ViewportAnisotropicFiltering get_anisotropic_filtering_level()

Level of the anisotropic filter.

---

float fsr_sharpness = 0.0 

- void set_fsr_sharpness(value: float)
- float get_fsr_sharpness()

FSR Sharpness applicable if FSR upscaling is used.

---

Vector2i internal_size = Vector2i(0, 0) 

- void set_internal_size(value: Vector2i)
- Vector2i get_internal_size()

The size of the 3D render buffer used for rendering.

---

ViewportMSAA msaa_3d = 0 

- void set_msaa_3d(value: ViewportMSAA)
- ViewportMSAA get_msaa_3d()

The MSAA mode we're using for 3D rendering.

---

RID render_target = RID() 

- void set_render_target(value: RID)
- RID get_render_target()

The render target associated with these buffer.

---

ViewportScaling3DMode scaling_3d_mode = 255 

- void set_scaling_3d_mode(value: ViewportScaling3DMode)
- ViewportScaling3DMode get_scaling_3d_mode()

The requested scaling mode with which we upscale/downscale if internal_size and target_size are not equal.

---

ViewportScreenSpaceAA screen_space_aa = 0 

- void set_screen_space_aa(value: ViewportScreenSpaceAA)
- ViewportScreenSpaceAA get_screen_space_aa()

The requested screen space AA applied in post processing.

---

Vector2i target_size = Vector2i(0, 0) 

- void set_target_size(value: Vector2i)
- Vector2i get_target_size()

The target (upscale) size if scaling is used.

---

float texture_mipmap_bias = 0.0 

- void set_texture_mipmap_bias(value: float)
- float get_texture_mipmap_bias()

Bias applied to mipmaps.

Note: This property is only supported in the Forward+ and Mobile renderers, not Compatibility. In Compatibility, this property is always treated as if it was set to 0.0.

---

int view_count = 1 

- void set_view_count(value: int)
- int get_view_count()

The number of views we're rendering.
# RenderSceneBuffersExtension

Inherits: RenderSceneBuffers < RefCounted < Object

This class allows for a RenderSceneBuffer implementation to be made in GDExtension.

## Description

This class allows for a RenderSceneBuffer implementation to be made in GDExtension.

## Methods

void | _configure(config: RenderSceneBuffersConfiguration) virtual
void | _set_anisotropic_filtering_level(anisotropic_filtering_level: int) virtual
void | _set_fsr_sharpness(fsr_sharpness: float) virtual
void | _set_texture_mipmap_bias(texture_mipmap_bias: float) virtual
void | _set_use_debanding(use_debanding: bool) virtual

---

## Method Descriptions

void _configure(config: RenderSceneBuffersConfiguration) virtual 

Implement this in GDExtension to handle the (re)sizing of a viewport.

---

void _set_anisotropic_filtering_level(anisotropic_filtering_level: int) virtual 

Implement this in GDExtension to change the anisotropic filtering level.

---

void _set_fsr_sharpness(fsr_sharpness: float) virtual 

Implement this in GDExtension to record a new FSR sharpness value.

---

void _set_texture_mipmap_bias(texture_mipmap_bias: float) virtual 

Implement this in GDExtension to change the texture mipmap bias.

---

void _set_use_debanding(use_debanding: bool) virtual 

Implement this in GDExtension to react to the debanding flag changing.
# RenderSceneBuffersRD

Inherits: RenderSceneBuffers < RefCounted < Object

Render scene buffer implementation for the RenderingDevice based renderers.

## Description

This object manages all 3D rendering buffers for the rendering device based renderers. An instance of this object is created for every viewport that has 3D rendering enabled. See also RenderSceneBuffers.

All buffers are organized in contexts. The default context is called render_buffers and can contain amongst others the color buffer, depth buffer, velocity buffers, VRS density map and MSAA variants of these buffers.

Buffers are only guaranteed to exist during rendering of the viewport.

Note: This is an internal rendering server object. Do not instantiate this class from a script.

## Methods

void | clear_context(context: StringName)
RID | create_texture(context: StringName, name: StringName, data_format: DataFormat, usage_bits: int, texture_samples: TextureSamples, size: Vector2i, layers: int, mipmaps: int, unique: bool, discardable: bool)
RID | create_texture_from_format(context: StringName, name: StringName, format: RDTextureFormat, view: RDTextureView, unique: bool)
RID | create_texture_view(context: StringName, name: StringName, view_name: StringName, view: RDTextureView)
RID | get_color_layer(layer: int, msaa: bool = false)
RID | get_color_texture(msaa: bool = false)
RID | get_depth_layer(layer: int, msaa: bool = false)
RID | get_depth_texture(msaa: bool = false)
float | get_fsr_sharpness() const
Vector2i | get_internal_size() const
ViewportMSAA | get_msaa_3d() const
RID | get_render_target() const
ViewportScaling3DMode | get_scaling_3d_mode() const
ViewportScreenSpaceAA | get_screen_space_aa() const
Vector2i | get_target_size() const
RID | get_texture(context: StringName, name: StringName) const
RDTextureFormat | get_texture_format(context: StringName, name: StringName) const
TextureSamples | get_texture_samples() const
RID | get_texture_slice(context: StringName, name: StringName, layer: int, mipmap: int, layers: int, mipmaps: int)
Vector2i | get_texture_slice_size(context: StringName, name: StringName, mipmap: int)
RID | get_texture_slice_view(context: StringName, name: StringName, layer: int, mipmap: int, layers: int, mipmaps: int, view: RDTextureView)
bool | get_use_debanding() const
bool | get_use_taa() const
RID | get_velocity_layer(layer: int, msaa: bool = false)
RID | get_velocity_texture(msaa: bool = false)
int | get_view_count() const
bool | has_texture(context: StringName, name: StringName) const

---

## Method Descriptions

void clear_context(context: StringName) 

Frees all buffers related to this context.

---

RID create_texture(context: StringName, name: StringName, data_format: DataFormat, usage_bits: int, texture_samples: TextureSamples, size: Vector2i, layers: int, mipmaps: int, unique: bool, discardable: bool) 

Create a new texture with the given definition and cache this under the given name. Will return the existing texture if it already exists.

---

RID create_texture_from_format(context: StringName, name: StringName, format: RDTextureFormat, view: RDTextureView, unique: bool) 

Create a new texture using the given format and view and cache this under the given name. Will return the existing texture if it already exists.

---

RID create_texture_view(context: StringName, name: StringName, view_name: StringName, view: RDTextureView) 

Create a new texture view for an existing texture and cache this under the given view_name. Will return the existing texture view if it already exists. Will error if the source texture doesn't exist.

---

RID get_color_layer(layer: int, msaa: bool = false) 

Returns the specified layer from the color texture we are rendering 3D content to.

If msaa is true and MSAA is enabled, this returns the MSAA variant of the buffer.

---

RID get_color_texture(msaa: bool = false) 

Returns the color texture we are rendering 3D content to. If multiview is used this will be a texture array with all views.

If msaa is true and MSAA is enabled, this returns the MSAA variant of the buffer.

---

RID get_depth_layer(layer: int, msaa: bool = false) 

Returns the specified layer from the depth texture we are rendering 3D content to.

If msaa is true and MSAA is enabled, this returns the MSAA variant of the buffer.

---

RID get_depth_texture(msaa: bool = false) 

Returns the depth texture we are rendering 3D content to. If multiview is used this will be a texture array with all views.

If msaa is true and MSAA is enabled, this returns the MSAA variant of the buffer.

---

float get_fsr_sharpness() const 

Returns the FSR sharpness value used while rendering the 3D content (if get_scaling_3d_mode() is an FSR mode).

---

Vector2i get_internal_size() const 

Returns the internal size of the render buffer (size before upscaling) with which textures are created by default.

---

ViewportMSAA get_msaa_3d() const 

Returns the applied 3D MSAA mode for this viewport.

---

RID get_render_target() const 

Returns the render target associated with this buffers object.

---

ViewportScaling3DMode get_scaling_3d_mode() const 

Returns the scaling mode used for upscaling.

---

ViewportScreenSpaceAA get_screen_space_aa() const 

Returns the screen-space antialiasing method applied.

---

Vector2i get_target_size() const 

Returns the target size of the render buffer (size after upscaling).

---

RID get_texture(context: StringName, name: StringName) const 

Returns a cached texture with this name.

---

RDTextureFormat get_texture_format(context: StringName, name: StringName) const 

Returns the texture format information with which a cached texture was created.

---

TextureSamples get_texture_samples() const 

Returns the number of MSAA samples used.

---

RID get_texture_slice(context: StringName, name: StringName, layer: int, mipmap: int, layers: int, mipmaps: int) 

Returns a specific slice (layer or mipmap) for a cached texture.

---

Vector2i get_texture_slice_size(context: StringName, name: StringName, mipmap: int) 

Returns the texture size of a given slice of a cached texture.

---

RID get_texture_slice_view(context: StringName, name: StringName, layer: int, mipmap: int, layers: int, mipmaps: int, view: RDTextureView) 

Returns a specific view of a slice (layer or mipmap) for a cached texture.

---

bool get_use_debanding() const 

Returns true if debanding is enabled.

---

bool get_use_taa() const 

Returns true if TAA is enabled.

---

RID get_velocity_layer(layer: int, msaa: bool = false) 

Returns the specified layer from the velocity texture we are rendering 3D content to.

---

RID get_velocity_texture(msaa: bool = false) 

Returns the velocity texture we are rendering 3D content to. If multiview is used this will be a texture array with all views.

If msaa is true and MSAA is enabled, this returns the MSAA variant of the buffer.

---

int get_view_count() const 

Returns the view count for the associated viewport.

---

bool has_texture(context: StringName, name: StringName) const 

Returns true if a cached texture exists for this name.
# RenderSceneData

Inherits: Object

Inherited By: RenderSceneDataExtension, RenderSceneDataRD

Abstract render data object, holds scene data related to rendering a single frame of a viewport.

## Description

Abstract scene data object, exists for the duration of rendering a single viewport. See also RenderSceneDataRD, RenderData, and RenderDataRD.

Note: This is an internal rendering server object. Do not instantiate this class from a script.

## Methods

Projection | get_cam_projection() const
Transform3D | get_cam_transform() const
RID | get_uniform_buffer() const
int | get_view_count() const
Vector3 | get_view_eye_offset(view: int) const
Projection | get_view_projection(view: int) const

---

## Method Descriptions

Projection get_cam_projection() const 

Returns the camera projection used to render this frame.

Note: If more than one view is rendered, this will return a combined projection.

---

Transform3D get_cam_transform() const 

Returns the camera transform used to render this frame.

Note: If more than one view is rendered, this will return a centered transform.

---

RID get_uniform_buffer() const 

Return the RID of the uniform buffer containing the scene data as a UBO.

---

int get_view_count() const 

Returns the number of views being rendered.

---

Vector3 get_view_eye_offset(view: int) const 

Returns the eye offset per view used to render this frame. This is the offset between our camera transform and the eye transform.

---

Projection get_view_projection(view: int) const 

Returns the view projection per view used to render this frame.

Note: If a single view is rendered, this returns the camera projection. If more than one view is rendered, this will return a projection for the given view including the eye offset.
# RenderSceneDataExtension

Inherits: RenderSceneData < Object

This class allows for a RenderSceneData implementation to be made in GDExtension.

## Description

This class allows for a RenderSceneData implementation to be made in GDExtension.

## Methods

Projection | _get_cam_projection() virtual const
Transform3D | _get_cam_transform() virtual const
RID | _get_uniform_buffer() virtual const
int | _get_view_count() virtual const
Vector3 | _get_view_eye_offset(view: int) virtual const
Projection | _get_view_projection(view: int) virtual const

---

## Method Descriptions

Projection _get_cam_projection() virtual const 

Implement this in GDExtension to return the camera Projection.

---

Transform3D _get_cam_transform() virtual const 

Implement this in GDExtension to return the camera Transform3D.

---

RID _get_uniform_buffer() virtual const 

Implement this in GDExtension to return the RID of the uniform buffer containing the scene data as a UBO.

---

int _get_view_count() virtual const 

Implement this in GDExtension to return the view count.

---

Vector3 _get_view_eye_offset(view: int) virtual const 

Implement this in GDExtension to return the eye offset for the given view.

---

Projection _get_view_projection(view: int) virtual const 

Implement this in GDExtension to return the view Projection for the given view.
# RenderSceneDataRD

Inherits: RenderSceneData < Object

Render scene data implementation for the RenderingDevice based renderers.

## Description

Object holds scene data related to rendering a single frame of a viewport. See also RenderSceneData, RenderData, and RenderDataRD.

Note: This is an internal rendering server object. Do not instantiate this class from a script.
# ResourceFormatLoader

Inherits: RefCounted < Object

Loads a specific resource type from a file.

## Description

Godot loads resources in the editor or in exported games using ResourceFormatLoaders. They are queried automatically via the ResourceLoader singleton, or when a resource with internal dependencies is loaded. Each file type may load as a different resource type, so multiple ResourceFormatLoaders are registered in the engine.

Extending this class allows you to define your own loader. Be sure to respect the documented return types and values. You should give it a global class name with class_name for it to be registered. Like built-in ResourceFormatLoaders, it will be called automatically when loading resources of its handled type(s). You may also implement a ResourceFormatSaver.

Note: You can also extend EditorImportPlugin if the resource type you need exists but Godot is unable to load its format. Choosing one way over another depends on if the format is suitable or not for the final exported game. For example, it's better to import .png textures as .ctex (CompressedTexture2D) first, so they can be loaded with better efficiency on the graphics card.

## Methods

bool | _exists(path: String) virtual const
PackedStringArray | _get_classes_used(path: String) virtual const
PackedStringArray | _get_dependencies(path: String, add_types: bool) virtual const
PackedStringArray | _get_recognized_extensions() virtual const
String | _get_resource_script_class(path: String) virtual const
String | _get_resource_type(path: String) virtual const
int | _get_resource_uid(path: String) virtual const
bool | _handles_type(type: StringName) virtual const
Variant | _load(path: String, original_path: String, use_sub_threads: bool, cache_mode: int) virtual required const
bool | _recognize_path(path: String, type: StringName) virtual const
Error | _rename_dependencies(path: String, renames: Dictionary) virtual const

---

## Enumerations

enum CacheMode
CacheMode CACHE_MODE_IGNORE = 0

Neither the main resource (the one requested to be loaded) nor any of its subresources are retrieved from cache nor stored into it. Dependencies (external resources) are loaded with CACHE_MODE_REUSE.

CacheMode CACHE_MODE_REUSE = 1

The main resource (the one requested to be loaded), its subresources, and its dependencies (external resources) are retrieved from cache if present, instead of loaded. Those not cached are loaded and then stored into the cache. The same rules are propagated recursively down the tree of dependencies (external resources).

CacheMode CACHE_MODE_REPLACE = 2

Like CACHE_MODE_REUSE, but the cache is checked for the main resource (the one requested to be loaded) as well as for each of its subresources. Those already in the cache, as long as the loaded and cached types match, have their data refreshed from storage into the already existing instances. Otherwise, they are recreated as completely new objects.

CacheMode CACHE_MODE_IGNORE_DEEP = 3

Like CACHE_MODE_IGNORE, but propagated recursively down the tree of dependencies (external resources).

CacheMode CACHE_MODE_REPLACE_DEEP = 4

Like CACHE_MODE_REPLACE, but propagated recursively down the tree of dependencies (external resources).

---

## Method Descriptions

bool _exists(path: String) virtual const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

PackedStringArray _get_classes_used(path: String) virtual const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

PackedStringArray _get_dependencies(path: String, add_types: bool) virtual const 

Should return the dependencies for the resource at the given path. Each dependency is a string composed of one to three sections separated by ::, with trailing empty sections omitted:

- The first section should contain the UID if the resource has one. Otherwise, it should contain the file path.
- The second section should contain the class name of the dependency if add_types is true. Otherwise, it should be empty.
- The third section should contain the fallback path if the resource has a UID. Otherwise, it should be empty.

```gdscript
func _get_dependencies(path, add_types):
    return [
        "uid://fqgvuwrkuixh::Script::res://script.gd",
        "uid://fqgvuwrkuixh::::res://script.gd",
        "res://script.gd::Script",
        "res://script.gd",
    ]
```

Note: Custom resource types defined by scripts aren't known by the ClassDB, so "Resource" can be used for the class name.

---

PackedStringArray _get_recognized_extensions() virtual const 

Gets the list of extensions for files this loader is able to read.

---

String _get_resource_script_class(path: String) virtual const 

Returns the script class name associated with the Resource under the given path. If the resource has no script or the script isn't a named class, it should return "".

---

String _get_resource_type(path: String) virtual const 

Gets the class name of the resource associated with the given path. If the loader cannot handle it, it should return "".

Note: Custom resource types defined by scripts aren't known by the ClassDB, so you might just return "Resource" for them.

---

int _get_resource_uid(path: String) virtual const 

Should return the unique ID for the resource associated with the given path. If this method is not overridden, a .uid file is generated along with the resource file, containing the unique ID.

---

bool _handles_type(type: StringName) virtual const 

Tells which resource class this loader can load.

Note: Custom resource types defined by scripts aren't known by the ClassDB, so you might just handle "Resource" for them.

---

Variant _load(path: String, original_path: String, use_sub_threads: bool, cache_mode: int) virtual required const 

Loads a resource when the engine finds this loader to be compatible. If the loaded resource is the result of an import, original_path will target the source file. Returns a Resource object on success, or an Error constant in case of failure.

The cache_mode property defines whether and how the cache should be used or updated when loading the resource. See CacheMode for details.

---

bool _recognize_path(path: String, type: StringName) virtual const 

Tells whether or not this loader should load a resource from its resource path for a given type.

If it is not implemented, the default behavior returns whether the path's extension is within the ones provided by _get_recognized_extensions(), and if the type is within the ones provided by _get_resource_type().

---

Error _rename_dependencies(path: String, renames: Dictionary) virtual const 

If implemented, renames dependencies within the given resource and saves it. renames is a dictionary { String => String } mapping old dependency paths to new paths.

Returns @GlobalScope.OK on success, or an Error constant in case of failure.
# ResourceFormatSaver

Inherits: RefCounted < Object

Saves a specific resource type to a file.

## Description

The engine can save resources when you do it from the editor, or when you use the ResourceSaver singleton. This is accomplished thanks to multiple ResourceFormatSavers, each handling its own format and called automatically by the engine.

By default, Godot saves resources as .tres (text-based), .res (binary) or another built-in format, but you can choose to create your own format by extending this class. Be sure to respect the documented return types and values. You should give it a global class name with class_name for it to be registered. Like built-in ResourceFormatSavers, it will be called automatically when saving resources of its recognized type(s). You may also implement a ResourceFormatLoader.

## Methods

PackedStringArray | _get_recognized_extensions(resource: Resource) virtual const
bool | _recognize(resource: Resource) virtual const
bool | _recognize_path(resource: Resource, path: String) virtual const
Error | _save(resource: Resource, path: String, flags: int) virtual
Error | _set_uid(path: String, uid: int) virtual

---

## Method Descriptions

PackedStringArray _get_recognized_extensions(resource: Resource) virtual const 

Returns the list of extensions available for saving the resource object, provided it is recognized (see _recognize()).

---

bool _recognize(resource: Resource) virtual const 

Returns whether the given resource object can be saved by this saver.

---

bool _recognize_path(resource: Resource, path: String) virtual const 

Returns true if this saver handles a given save path and false otherwise.

If this method is not implemented, the default behavior returns whether the path's extension is within the ones provided by _get_recognized_extensions().

---

Error _save(resource: Resource, path: String, flags: int) virtual 

Saves the given resource object to a file at the target path. flags is a bitmask composed with SaverFlags constants.

Returns @GlobalScope.OK on success, or an Error constant in case of failure.

---

Error _set_uid(path: String, uid: int) virtual 

Sets a new UID for the resource at the given path. Returns @GlobalScope.OK on success, or an Error constant in case of failure.
# ResourceImporter

Inherits: RefCounted < Object

Inherited By: EditorImportPlugin, ResourceImporterBitMap, ResourceImporterBMFont, ResourceImporterCSVTranslation, ResourceImporterDynamicFont, ResourceImporterImage, ResourceImporterImageFont, ResourceImporterLayeredTexture, ResourceImporterMP3, ResourceImporterOBJ, ResourceImporterOggVorbis, ResourceImporterScene, ResourceImporterShaderFile, ResourceImporterSVG, ResourceImporterTexture, ResourceImporterTextureAtlas, ResourceImporterWAV

Base class for resource importers.

## Description

This is the base class for Godot's resource importers. To implement your own resource importers using editor plugins, see EditorImportPlugin.

## Tutorials

- Import plugins

## Methods

PackedStringArray | _get_build_dependencies(path: String) virtual const

---

## Enumerations

enum ImportOrder
ImportOrder IMPORT_ORDER_DEFAULT = 0

The default import order.

ImportOrder IMPORT_ORDER_SCENE = 100

The import order for scenes, which ensures scenes are imported after all other core resources such as textures. Custom importers should generally have an import order lower than 100 to avoid issues when importing scenes that rely on custom resources.

---

## Method Descriptions

PackedStringArray _get_build_dependencies(path: String) virtual const 

Called when the engine compilation profile editor wants to check what build options an imported resource needs. For example, ResourceImporterDynamicFont has a property called ResourceImporterDynamicFont.multichannel_signed_distance_field, that depends on the engine to be build with the "msdfgen" module. If that resource happened to be a custom one, it would be handled like this:

```gdscript
func _get_build_dependencies(path):
    var resource = load(path)
    var dependencies = PackedStringArray()
    if resource.multichannel_signed_distance_field:
        dependencies.push_back("module_msdfgen_enabled")
    return dependencies
```
# ResourceImporterBitMap

Inherits: ResourceImporter < RefCounted < Object

Imports a BitMap resource (2D array of boolean values).

## Description

BitMap resources are typically used as click masks in TextureButton and TouchScreenButton.

## Tutorials

- Importing images

## Properties

int | create_from | 0
float | threshold | 0.5

---

## Property Descriptions

int create_from = 0 

The data source to use for generating the bitmap.

Black & White: Pixels whose HSV value is greater than the threshold will be considered as "enabled" (bit is true). If the pixel is lower than or equal to the threshold, it will be considered as "disabled" (bit is false).

Alpha: Pixels whose alpha value is greater than the threshold will be considered as "enabled" (bit is true). If the pixel is lower than or equal to the threshold, it will be considered as "disabled" (bit is false).

---

float threshold = 0.5 

The threshold to use to determine which bits should be considered enabled or disabled. See also create_from.
# ResourceImporterBMFont

Inherits: ResourceImporter < RefCounted < Object

Imports a bitmap font in the BMFont (.fnt) format.

## Description

The BMFont format is a format created by the BMFont [https://www.angelcode.com/products/bmfont/] program. Many BMFont-compatible programs also exist, like BMGlyph [https://www.bmglyph.com/].

Compared to ResourceImporterImageFont, ResourceImporterBMFont supports bitmap fonts with varying glyph widths/heights.

See also ResourceImporterDynamicFont.

## Tutorials

- Bitmap fonts - Using fonts

## Properties

bool | compress | true
Array | fallbacks | []
int | scaling_mode | 2

---

## Property Descriptions

bool compress = true 

If true, uses lossless compression for the resulting font.

---

Array fallbacks = [] 

List of font fallbacks to use if a glyph isn't found in this bitmap font. Fonts at the beginning of the array are attempted first.

---

int scaling_mode = 2 

Font scaling mode.
# ResourceImporterCSVTranslation

Inherits: ResourceImporter < RefCounted < Object

Imports comma-separated values as Translations.

## Description

Comma-separated values are a plain text table storage format. The format's simplicity makes it easy to edit in any text editor or spreadsheet software. This makes it a common choice for game localization.

In the CSV file used for translation, the first column contains string identifiers, and the first row serves as the header. The first column's header can be any value. The remaining headers indicate the locale for that column. Columns whose headers begin with an underscore (_) will be ignored.

Example CSV file:

```
keys,en,es,ja
GREET,"Hello, friend!","Hola, amigo!",こんにちは
ASK,How are you?,Cómo está?,元気ですか
BYE,Goodbye,Adiós,さようなら
QUOTE,"""Hello"" said the man.","""Hola"" dijo el hombre.",「こんにちは」男は言いました
```

Although keys in the first column typically use uppercase string identifiers, it is not uncommon to directly use strings appearing in the game as keys. To avoid string ambiguity, you can use a special ?context column to specify the context to use with Object.tr().

```
en,?context,fr,ja,zh
Letter,Alphabet,Lettre,字母,字母
Letter,Message,Courrier,手紙,信件
```

To set the plural form of a string to use with Object.tr_n(), add a special ?plural column. After setting the plural form of the source string in this column, you can add additional rows to provide translations for more plural forms. The first column and all special columns in these plural form rows must be empty.

Godot includes built-in plural rules for some languages. You can also customize them using a special ?pluralrule row. See GNU gettext [https://www.gnu.org/software/gettext/manual/html_node/Plural-forms.html] for examples and more info.

```
en,?plural,fr,ru,zh,_Comment
?pluralrule,,nplurals=2; plural=(n >= 2);,,,Customize the plural rule for French
There is %d apple,There are %d apples,Il y a %d pomme,Есть %d яблоко,那里有%d个苹果,
,,Il y a %d pommes,Есть %d яблока,,
,,,Есть %d яблок,,
```

## Tutorials

- Importing translations

## Properties

int | compress | 1
int | delimiter | 0
bool | unescape_keys | false
bool | unescape_translations | true

---

## Property Descriptions

int compress = 1 

- Disabled: Creates a Translation.
- Auto: Creates an OptimizedTranslation when possible. This makes the resulting file smaller at the cost of a small CPU overhead. Falls back to Translation for translations with context or plural forms.

---

int delimiter = 0 

The delimiter to use in the CSV file. The default value matches the common CSV convention. Tab-separated values are sometimes called TSV files.

---

bool unescape_keys = false 

If true, message keys in the CSV file are unescaped using String.c_unescape() during the import process.

---

bool unescape_translations = true 

If true, message translations in the CSV file are unescaped using String.c_unescape() during the import process.
# ResourceImporterDynamicFont

Inherits: ResourceImporter < RefCounted < Object

Imports a TTF, TTC, OTF, OTC, WOFF or WOFF2 font file for font rendering that adapts to any size.

## Description

Unlike bitmap fonts, dynamic fonts can be resized to any size and still look crisp. Dynamic fonts also optionally support MSDF font rendering, which allows for run-time scale changes with no re-rasterization cost.

While WOFF and especially WOFF2 tend to result in smaller file sizes, there is no universally "better" font format. In most situations, it's recommended to use the font format that was shipped on the font developer's website.

See also ResourceImporterBMFont and ResourceImporterImageFont.

## Tutorials

- Dynamic fonts - Using fonts

## Properties

bool | allow_system_fallback | true
int | antialiasing | 1
bool | compress | true
bool | disable_embedded_bitmaps | true
Array | fallbacks | []
bool | force_autohinter | false
bool | generate_mipmaps | false
int | hinting | 3
bool | keep_rounding_remainders | true
Dictionary | language_support | {}
bool | modulate_color_glyphs | false
int | msdf_pixel_range | 8
int | msdf_size | 48
bool | multichannel_signed_distance_field | false
Dictionary | opentype_features | {}
float | oversampling | 0.0
Array | preload | []
Dictionary | script_support | {}
int | subpixel_positioning | 4

---

## Property Descriptions

bool allow_system_fallback = true 

If true, automatically use system fonts as a fallback if a glyph isn't found in this dynamic font. This makes supporting CJK characters or emoji more straightforward, as you don't need to include a CJK/emoji font in your project. See also fallbacks.

Note: The appearance of system fonts varies across platforms. Loading system fonts is only supported on Windows, macOS, Linux, Android and iOS.

---

int antialiasing = 1 

The font antialiasing method to use.

Disabled: Most suited for pixel art fonts, although you do not have to change the antialiasing from the default Grayscale if the font file was well-created and the font is used at an integer multiple of its intended size. If pixel art fonts have a bad appearance at their intended size, try setting subpixel_positioning to Disabled instead.

Grayscale: Use grayscale antialiasing. This is the approach used by the operating system on macOS, Android and iOS.

LCD Subpixel: Use antialiasing with subpixel patterns to make fonts sharper on LCD displays. This is the approach used by the operating system on Windows and most Linux distributions. The downside is that this can introduce "fringing" on edges, especially on display technologies that don't use standard RGB subpixels (such as OLED displays). The LCD subpixel layout is globally controlled by ProjectSettings.gui/theme/lcd_subpixel_layout, which also allows falling back to grayscale antialiasing.

---

bool compress = true 

If true, uses lossless compression for the resulting font.

---

bool disable_embedded_bitmaps = true 

If set to true, embedded font bitmap loading is disabled (bitmap-only and color fonts ignore this property).

---

Array fallbacks = [] 

List of font fallbacks to use if a glyph isn't found in this dynamic font. Fonts at the beginning of the array are attempted first, but fallback fonts that don't support the glyph's language and script are attempted last (see language_support and script_support). See also allow_system_fallback.

---

bool force_autohinter = false 

If true, forces generation of hinting data for the font using FreeType [https://freetype.org/]'s autohinter. This will make hinting effective with fonts that don't include hinting data.

---

bool generate_mipmaps = false 

If true, this font will have mipmaps generated. This prevents text from looking grainy when a Control is scaled down, or when a Label3D is viewed from a long distance (if Label3D.texture_filter is set to a mode that displays mipmaps).

Enabling generate_mipmaps increases font generation time and memory usage. Only enable this setting if you actually need it.

---

int hinting = 3 

The hinting mode to use. This controls how aggressively glyph edges should be snapped to pixels when rasterizing the font. Depending on personal preference, you may prefer using one hinting mode over the other. Hinting modes other than None are only effective if the font contains hinting data (see force_autohinter).

None: Smoothest appearance, which can make the font look blurry at small sizes.

Light: Sharp result by snapping glyph edges to pixels on the Y axis only.

Normal: Sharpest by snapping glyph edges to pixels on both X and Y axes.

Light (Except Pixel Fonts): Disabled for pixel style fonts (each glyph's contours contain only straight horizontal and vertical lines), Light for other fonts.

Normal (Except Pixel Fonts): Disabled for pixel style fonts (each glyph's contours contain only straight horizontal and vertical lines), Normal for other fonts.

---

bool keep_rounding_remainders = true 

If set to true, when aligning glyphs to the pixel boundaries rounding remainders are accumulated to ensure more uniform glyph distribution. This setting has no effect if subpixel positioning is enabled.

---

Dictionary language_support = {} 

Override the list of languages supported by this font. If left empty, this is supplied by the font metadata. There is usually no need to change this. See also script_support.

---

bool modulate_color_glyphs = false 

If set to true, color modulation is applied when drawing colored glyphs, otherwise it's applied to the monochrome glyphs only.

---

int msdf_pixel_range = 8 

The width of the range around the shape between the minimum and maximum representable signed distance. If using font outlines, msdf_pixel_range must be set to at least twice the size of the largest font outline. The default msdf_pixel_range value of 8 allows outline sizes up to 4 to look correct.

---

int msdf_size = 48 

Source font size used to generate MSDF textures. Higher values allow for more precision, but are slower to render and require more memory. Only increase this value if you notice a visible lack of precision in glyph rendering. Only effective if multichannel_signed_distance_field is true.

---

bool multichannel_signed_distance_field = false 

If set to true, the font will use multichannel signed distance field (MSDF) for crisp rendering at any size. Since this approach does not rely on rasterizing the font every time its size changes, this allows for resizing the font in real-time without any performance penalty. Text will also not look grainy for Controls that are scaled down (or for Label3Ds viewed from a long distance).

MSDF font rendering can be combined with generate_mipmaps to further improve font rendering quality when scaled down.

---

Dictionary opentype_features = {} 

The OpenType features to enable, disable or set a value for this font. This can be used to enable optional features provided by the font, such as ligatures or alternative glyphs. The list of supported OpenType features varies on a per-font basis.

---

float oversampling = 0.0 

If set to a positive value, overrides the oversampling factor of the viewport this font is used in. See Viewport.oversampling. This value doesn't override the oversampling parameter of draw_* methods.

---

Array preload = [] 

The glyph ranges to prerender. This can avoid stuttering during gameplay when new characters need to be rendered, especially if subpixel_positioning is enabled. The downside of using preloading is that initial project load times will increase, as well as memory usage.

---

Dictionary script_support = {} 

Override the list of language scripts supported by this font. If left empty, this is supplied by the font metadata. There is usually no need to change this. See also language_support.

---

int subpixel_positioning = 4 

Subpixel positioning improves font rendering appearance, especially at smaller font sizes. The downside is that it takes more time to initially render the font, which can cause stuttering during gameplay, especially if used with large font sizes. This should be set to Disabled for fonts with a pixel art appearance.

Disabled: No subpixel positioning. Lowest quality, fastest rendering.

Auto: Use subpixel positioning at small font sizes (the chosen quality varies depending on font size). Large fonts will not use subpixel positioning. This is a good tradeoff between performance and quality.

One Half of a Pixel: Always perform intermediate subpixel positioning regardless of font size. High quality, slow rendering.

One Quarter of a Pixel: Always perform precise subpixel positioning regardless of font size. Highest quality, slowest rendering.

Auto (Except Pixel Fonts): Disabled for pixel style fonts (each glyph's contours contain only straight horizontal and vertical lines), Auto for other fonts.
# ResourceImporterImage

Inherits: ResourceImporter < RefCounted < Object

Imports an image for use in scripting, with no rendering capabilities.

## Description

This importer imports Image resources, as opposed to CompressedTexture2D. If you need to render the image in 2D or 3D, use ResourceImporterTexture instead.

## Tutorials

- Importing images
# ResourceImporterImageFont

Inherits: ResourceImporter < RefCounted < Object

Imports a bitmap font where all glyphs have the same width and height.

## Description

This image-based workflow can be easier to use than ResourceImporterBMFont, but it requires all glyphs to have the same width and height, glyph advances and drawing offsets can be customized. This makes ResourceImporterImageFont most suited to fixed-width fonts.

See also ResourceImporterDynamicFont.

## Tutorials

- Bitmap fonts - Using fonts

## Properties

int | ascent | 0
Rect2i | character_margin | Rect2i(0, 0, 0, 0)
PackedStringArray | character_ranges | PackedStringArray()
int | columns | 1
bool | compress | true
int | descent | 0
Array | fallbacks | []
Rect2i | image_margin | Rect2i(0, 0, 0, 0)
PackedStringArray | kerning_pairs | PackedStringArray()
int | rows | 1
int | scaling_mode | 2

---

## Property Descriptions

int ascent = 0 

Font ascent (number of pixels above the baseline). If set to 0, half of the character height is used.

---

Rect2i character_margin = Rect2i(0, 0, 0, 0) 

Margin applied around every imported glyph. If your font image contains guides (in the form of lines between glyphs) or if spacing between characters appears incorrect, try adjusting character_margin.

---

PackedStringArray character_ranges = PackedStringArray() 

The character ranges to import from the font image. This is an array that maps each position on the image (in tile coordinates, not pixels). The font atlas is traversed from left to right and top to bottom. Characters can be specified with decimal numbers (126), hexadecimal numbers (0x007e or U+007e), or between single quotes ('~'). Ranges can be specified with a hyphen between characters.

For example, 0-127 represents the full ASCII range. It can also be written as 0x0000-0x007f (or U+0000-U+007f). As another example, ' '-'~' is equivalent to 32-126 and represents the range of printable (visible) ASCII characters.

For any range, the character advance and offset can be customized by appending three space-separated integer values (additional advance, x offset, y offset) to the end. For example 'a'-'b' 4 5 2 sets the advance to char_width + 4 and offset to Vector2(5, 2) for both a and b characters.

Note: The overall number of characters must not exceed the number of columns multiplied by rows. Otherwise, the font will fail to import.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

int columns = 1 

Number of columns in the font image. See also rows.

---

bool compress = true 

If true, uses lossless compression for the resulting font.

---

int descent = 0 

Font descent (number of pixels below the baseline). If set to 0, half of the character height is used.

---

Array fallbacks = [] 

List of font fallbacks to use if a glyph isn't found in this bitmap font. Fonts at the beginning of the array are attempted first.

---

Rect2i image_margin = Rect2i(0, 0, 0, 0) 

Margin to cut on the sides of the entire image. This can be used to cut parts of the image that contain attribution information or similar.

---

PackedStringArray kerning_pairs = PackedStringArray() 

Kerning pairs for the font. Kerning pair adjust the spacing between two characters.

Each string consist of three space separated values: "from" string, "to" string and integer offset. Each combination form the two string for a kerning pair, e.g, ab cd -3 will create kerning pairs ac, ad, bc, and bd with offset -3. \uXXXX escape sequences can be used to add Unicode characters.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedStringArray for more details.

---

int rows = 1 

Number of rows in the font image. See also columns.

---

int scaling_mode = 2 

Font scaling mode.
# ResourceImporterLayeredTexture

Inherits: ResourceImporter < RefCounted < Object

Imports a 3-dimensional texture (Texture3D), a Texture2DArray, a Cubemap or a CubemapArray.

## Description

This imports a 3-dimensional texture, which can then be used in custom shaders, as a FogMaterial density map or as a GPUParticlesAttractorVectorField3D. See also ResourceImporterTexture and ResourceImporterTextureAtlas.

## Tutorials

- Importing images

## Properties

int | compress/channel_pack | 0
int | compress/hdr_compression | 1
bool | compress/high_quality | false
float | compress/lossy_quality | 0.7
int | compress/mode | 1
float | compress/rdo_quality_loss | 0.0
int | compress/uastc_level | 0
bool | mipmaps/generate | true
int | mipmaps/limit | -1
int | slices/arrangement | 1

---

## Property Descriptions

int compress/channel_pack = 0 

Controls how color channels should be used in the imported texture.

sRGB Friendly:, prevents the R and RG color formats from being used, as they do not support nonlinear sRGB encoding.

Optimized:, allows the RG color format to be used if the texture does not use the blue channel. This reduces memory usage if the texture's blue channel can be discarded (all pixels must have a blue value of 0).

Normal Map (RG Channels): This forces all layers from the texture to be imported with the RG color format, with only the red and green channels preserved. RGTC (Red-Green Texture Compression) compression is able to preserve its detail much better, while using the same amount of memory as a standard RGBA VRAM-compressed texture. This only has an effect on textures with the VRAM Compressed or Basis Universal compression modes. This mode is only available in layered textures (Cubemap, CubemapArray, Texture2DArray and Texture3D).

---

int compress/hdr_compression = 1 

Controls how VRAM compression should be performed for HDR images.

Disabled: Never use VRAM compression for HDR textures, regardless of whether they're opaque or transparent. Instead, the texture is converted to RGBE9995 (9-bits per channel + 5-bit exponent = 32 bits per pixel) to reduce memory usage compared to a half-float or single-precision float image format.

Opaque Only: Only uses VRAM compression for opaque HDR textures. This is due to a limitation of HDR formats, as there is no VRAM-compressed HDR format that supports transparency at the same time.

Always: Force VRAM compression even for HDR textures with an alpha channel. To perform this, the alpha channel is discarded on import.

Note: Only effective on Radiance HDR (.hdr) and OpenEXR (.exr) images.

---

bool compress/high_quality = false 

If true, uses BPTC compression on desktop platforms and ASTC compression on mobile platforms. When using BPTC, BC7 is used for SDR textures and BC6H is used for HDR textures.

If false, uses the faster but lower-quality S3TC compression on desktop platforms and ETC2 on mobile/web platforms. When using S3TC, DXT1 (BC1) is used for opaque textures and DXT5 (BC3) is used for transparent or normal map (RGTC) textures.

BPTC and ASTC support VRAM compression for HDR textures, but S3TC and ETC2 do not (see compress/hdr_compression).

---

float compress/lossy_quality = 0.7 

The quality to use when using the Lossy compression mode. Higher values result in better quality, at the cost of larger file sizes. Lossy quality does not affect memory usage of the imported texture, only its file size on disk.

---

int compress/mode = 1 

The compression mode to use. Each compression mode provides a different tradeoff:

Lossless: Original quality, high memory usage, high size on disk, fast import.

Lossy: Reduced quality, high memory usage, low size on disk, fast import.

VRAM Compressed: Reduced quality, low memory usage, low size on disk, slowest import. Only use for textures in 3D scenes, not for 2D elements.

VRAM Uncompressed: Original quality, high memory usage, highest size on disk, fastest import.

Basis Universal: Reduced quality, low memory usage, lowest size on disk, slow import. Only use for textures in 3D scenes, not for 2D elements.

See Compress mode in the manual for more details.

---

float compress/rdo_quality_loss = 0.0 

If greater than or equal to 0.01, enables Rate-Distortion Optimization (RDO) to reduce file size. Higher values result in smaller file sizes but lower quality.

Note: Enabling RDO makes encoding times significantly longer, especially when the image is large.

See also ProjectSettings.rendering/textures/basis_universal/rdo_dict_size and ProjectSettings.rendering/textures/basis_universal/zstd_supercompression_level if you want to reduce the file size further.

---

int compress/uastc_level = 0 

The UASTC encoding level. Higher values result in better quality but make encoding times longer.

---

bool mipmaps/generate = true 

If true, smaller versions of the texture are generated on import. For example, a 64×64 texture will generate 6 mipmaps (32×32, 16×16, 8×8, 4×4, 2×2, 1×1). This has several benefits:

- Textures will not become grainy in the distance (in 3D), or if scaled down due to Camera2D zoom or CanvasItem scale (in 2D).
- Performance will improve if the texture is displayed in the distance, since sampling smaller versions of the original texture is faster and requires less memory bandwidth.

The downside of mipmaps is that they increase memory usage by roughly 33% (for Texture2DArray, Cubemap and CubemapArray) or 14% (for Texture3D).

It's recommended to enable mipmaps in 3D. However, in 2D, this should only be enabled if your project visibly benefits from having mipmaps enabled. If the camera never zooms out significantly, there won't be a benefit to enabling mipmaps but memory usage will increase.

---

int mipmaps/limit = -1 

Unimplemented. This currently has no effect when changed.

---

int slices/arrangement = 1 

Controls how the cubemap's texture is internally laid out. When using high-resolution cubemaps, 2×3 and 3×2 are less prone to exceeding hardware texture size limits compared to 1×6 and 6×1.
# ResourceImporterMP3

Inherits: ResourceImporter < RefCounted < Object

Imports an MP3 audio file for playback.

## Description

MP3 is a lossy audio format, with worse audio quality compared to ResourceImporterOggVorbis at a given bitrate.

In most cases, it's recommended to use Ogg Vorbis over MP3. However, if you're using an MP3 sound source with no higher quality source available, then it's recommended to use the MP3 file directly to avoid double lossy compression.

MP3 requires more CPU to decode than ResourceImporterWAV. If you need to play a lot of simultaneous sounds, it's recommended to use WAV for those sounds instead, especially if targeting low-end devices.

## Tutorials

- Importing audio samples

## Properties

int | bar_beats | 4
int | beat_count | 0
float | bpm | 0
bool | loop | false
float | loop_offset | 0

---

## Property Descriptions

int bar_beats = 4 

The number of beats within a single bar in the audio track. This is only relevant for music that wishes to make use of interactive music functionality, not sound effects.

A more convenient editor for bar_beats is provided in the Advanced Import Settings dialog, as it lets you preview your changes without having to reimport the audio.

---

int beat_count = 0 

The length of the audio track, in beats. The actual duration of the audio file might be longer than what is indicated by this property. This is only relevant for music that wishes to make use of interactive music functionality, not sound effects.

A more convenient editor for beat_count is provided in the Advanced Import Settings dialog, as it lets you preview your changes without having to reimport the audio.

---

float bpm = 0 

The tempo of the audio track, measured in beats per minute. This should match the BPM measure that was used to compose the track. This is only relevant for music that wishes to make use of interactive music functionality, not sound effects.

A more convenient editor for bpm is provided in the Advanced Import Settings dialog, as it lets you preview your changes without having to reimport the audio.

---

bool loop = false 

If enabled, the audio will begin playing either from the beginning or from loop_offset, after playback ends by either reaching the end of the audio or reaching the end of the last beat according to the amount specified in beat_count.

Note: In AudioStreamPlayer, the AudioStreamPlayer.finished signal won't be emitted for looping audio when it reaches the end of the audio file, as the audio will keep playing indefinitely.

---

float loop_offset = 0 

Determines where audio will start to loop after playback reaches the end of the audio. This can be used to only loop a part of the audio file, which is useful for some ambient sounds or music. The value is determined in seconds relative to the beginning of the audio. A value of 0.0 will loop the entire audio file.

Only has an effect if loop is true.

A more convenient editor for loop_offset is provided in the Advanced Import Settings dialog, as it lets you preview your changes without having to reimport the audio.
# ResourceImporterOBJ

Inherits: ResourceImporter < RefCounted < Object

Imports an OBJ 3D model as an independent Mesh or scene.

## Description

Unlike ResourceImporterScene, ResourceImporterOBJ will import a single Mesh resource by default instead of importing a PackedScene. This makes it easier to use the Mesh resource in nodes that expect direct Mesh resources, such as GridMap, GPUParticles3D or CPUParticles3D. Note that it is still possible to save mesh resources from 3D scenes using the Advanced Import Settings dialog, regardless of the source format.

See also ResourceImporterScene, which is used for more advanced 3D formats such as glTF.

## Tutorials

- Importing 3D scenes

## Properties

bool | force_disable_mesh_compression | false
bool | generate_lightmap_uv2 | false
float | generate_lightmap_uv2_texel_size | 0.2
bool | generate_lods | true
bool | generate_shadow_mesh | true
bool | generate_tangents | true
Vector3 | offset_mesh | Vector3(0, 0, 0)
Vector3 | scale_mesh | Vector3(1, 1, 1)

---

## Property Descriptions

bool force_disable_mesh_compression = false 

If true, mesh compression will not be used. Consider enabling if you notice blocky artifacts in your mesh normals or UVs, or if you have meshes that are larger than a few thousand meters in each direction.

---

bool generate_lightmap_uv2 = false 

If true, generates UV2 on import for LightmapGI baking.

---

float generate_lightmap_uv2_texel_size = 0.2 

Controls the size of each texel on the baked lightmap. A smaller value results in more precise lightmaps, at the cost of larger lightmap sizes and longer bake times.

Note: Only effective if generate_lightmap_uv2 is true.

---

bool generate_lods = true 

If true, generates lower detail variants of the mesh which will be displayed in the distance to improve rendering performance. Not all meshes benefit from LOD, especially if they are never rendered from far away. Disabling this can reduce output file size and speed up importing. See Mesh level of detail (LOD) for more information.

---

bool generate_shadow_mesh = true 

If true, enables the generation of shadow meshes on import. This optimizes shadow rendering without reducing quality by welding vertices together when possible. This in turn reduces the memory bandwidth required to render shadows. Shadow mesh generation currently doesn't support using a lower detail level than the source mesh (but shadow rendering will make use of LODs when relevant).

---

bool generate_tangents = true 

If true, generate vertex tangents using Mikktspace [http://www.mikktspace.com/] if the source mesh doesn't have tangent data. When possible, it's recommended to let the 3D modeling software generate tangents on export instead of relying on this option. Tangents are required for correct display of normal and height maps, along with any material/shader features that require tangents.

If you don't need material features that require tangents, disabling this can reduce output file size and speed up importing if the source 3D file doesn't contain tangents.

---

Vector3 offset_mesh = Vector3(0, 0, 0) 

Offsets the mesh's data by the specified value. This can be used to work around misaligned meshes without having to modify the source file.

---

Vector3 scale_mesh = Vector3(1, 1, 1) 

Scales the mesh's data by the specified value. This can be used to work around misscaled meshes without having to modify the source file.
# ResourceImporterOggVorbis

Inherits: ResourceImporter < RefCounted < Object

Imports an Ogg Vorbis audio file for playback.

## Description

Ogg Vorbis is a lossy audio format, with better audio quality compared to ResourceImporterMP3 at a given bitrate.

In most cases, it's recommended to use Ogg Vorbis over MP3. However, if you're using an MP3 sound source with no higher quality source available, then it's recommended to use the MP3 file directly to avoid double lossy compression.

Ogg Vorbis requires more CPU to decode than ResourceImporterWAV. If you need to play a lot of simultaneous sounds, it's recommended to use WAV for those sounds instead, especially if targeting low-end devices.

## Tutorials

- Importing audio samples

## Properties

int | bar_beats | 4
int | beat_count | 0
float | bpm | 0
bool | loop | false
float | loop_offset | 0

## Methods

AudioStreamOggVorbis | load_from_buffer(stream_data: PackedByteArray) static
AudioStreamOggVorbis | load_from_file(path: String) static

---

## Property Descriptions

int bar_beats = 4 

The number of beats within a single bar in the audio track. This is only relevant for music that wishes to make use of interactive music functionality, not sound effects.

A more convenient editor for bar_beats is provided in the Advanced Import Settings dialog, as it lets you preview your changes without having to reimport the audio.

---

int beat_count = 0 

The length of the audio track, in beats. The actual duration of the audio file might be longer than what is indicated by this property. This is only relevant for music that wishes to make use of interactive music functionality, not sound effects.

A more convenient editor for beat_count is provided in the Advanced Import Settings dialog, as it lets you preview your changes without having to reimport the audio.

---

float bpm = 0 

The tempo of the audio track, measured in beats per minute. This should match the BPM measure that was used to compose the track. This is only relevant for music that wishes to make use of interactive music functionality, not sound effects.

A more convenient editor for bpm is provided in the Advanced Import Settings dialog, as it lets you preview your changes without having to reimport the audio.

---

bool loop = false 

If enabled, the audio will begin playing either from the beginning or from loop_offset, after playback ends by either reaching the end of the audio or reaching the end of the last beat according to the amount specified in beat_count.

Note: In AudioStreamPlayer, the AudioStreamPlayer.finished signal won't be emitted for looping audio when it reaches the end of the audio file, as the audio will keep playing indefinitely.

---

float loop_offset = 0 

Determines where audio will start to loop after playback reaches the end of the audio. This can be used to only loop a part of the audio file, which is useful for some ambient sounds or music. The value is determined in seconds relative to the beginning of the audio. A value of 0.0 will loop the entire audio file.

Only has an effect if loop is true.

A more convenient editor for loop_offset is provided in the Advanced Import Settings dialog, as it lets you preview your changes without having to reimport the audio.

---

## Method Descriptions

AudioStreamOggVorbis load_from_buffer(stream_data: PackedByteArray) static 

Deprecated: Use AudioStreamOggVorbis.load_from_buffer() instead.

Creates a new AudioStreamOggVorbis instance from the given buffer. The buffer must contain Ogg Vorbis data.

---

AudioStreamOggVorbis load_from_file(path: String) static 

Deprecated: Use AudioStreamOggVorbis.load_from_file() instead.

Creates a new AudioStreamOggVorbis instance from the given file path. The file must be in Ogg Vorbis format.
# ResourceImporterScene

Inherits: ResourceImporter < RefCounted < Object

Imports a glTF, FBX, COLLADA, or Blender 3D scene.

## Description

See also ResourceImporterOBJ, which is used for OBJ models that can be imported as an independent Mesh or a scene.

Additional options (such as extracting individual meshes or materials to files) are available in the Advanced Import Settings dialog. This dialog can be accessed by double-clicking a 3D scene in the FileSystem dock or by selecting a 3D scene in the FileSystem dock, going to the Import dock and choosing Advanced.

Note: ResourceImporterScene is not used for PackedScenes, such as .tscn and .scn files.

## Tutorials

- Importing 3D scenes

## Properties

Dictionary | _subresources | {}
float | animation/fps | 30
bool | animation/import | true
bool | animation/import_rest_as_RESET | false
bool | animation/remove_immutable_tracks | true
bool | animation/trimming | false
bool | array_mesh/deduplicate_surfaces | true
String | import_script/path | ""
int | materials/extract | 0
int | materials/extract_format | 0
String | materials/extract_path | ""
bool | mesh_library/use_node_names_as_mesh_names | false
bool | meshes/create_shadow_meshes | true
bool | meshes/ensure_tangents | true
bool | meshes/force_disable_compression | false
bool | meshes/generate_lods | true
int | meshes/light_baking | 1
float | meshes/lightmap_texel_size | 0.2
bool | nodes/apply_root_scale | true
bool | nodes/import_as_skeleton_bones | false
String | nodes/root_name | ""
float | nodes/root_scale | 1.0
Script | nodes/root_script | null
String | nodes/root_type | ""
bool | nodes/use_name_suffixes | true
bool | nodes/use_node_type_suffixes | true
bool | skins/use_named_skins | true

---

## Property Descriptions

Dictionary _subresources = {} 

Contains properties for the scene's subresources. This is an internal option which is not visible in the Import dock.

---

float animation/fps = 30 

The number of frames per second to use for baking animation curves to a series of points with linear interpolation. It's recommended to configure this value to match the value you're using as a baseline in your 3D modeling software. Higher values result in more precise animation with fast movement changes, at the cost of higher file sizes and memory usage. Thanks to interpolation, there is usually not much benefit in going above 30 FPS (as the animation will still appear smooth at higher rendering framerates).

---

bool animation/import = true 

If true, import animations from the 3D scene.

---

bool animation/import_rest_as_RESET = false 

If true, adds an Animation named RESET, containing the Skeleton3D.get_bone_rest() from Skeleton3D nodes. This can be useful to extract an animation in the reference pose.

---

bool animation/remove_immutable_tracks = true 

If true, remove animation tracks that only contain default values. This can reduce output file size and memory usage with certain 3D scenes, depending on the contents of their animation tracks.

---

bool animation/trimming = false 

If true, trim the beginning and end of animations if there are no keyframe changes. This can reduce output file size and memory usage with certain 3D scenes, depending on the contents of their animation tracks.

---

bool array_mesh/deduplicate_surfaces = true 

If the 3D model file contains only one mesh, this option has no effect. If true and the 3D model file contains multiple meshes with the same surface names and formats, the surfaces will be merged together when the meshes are merged. This is useful for reducing the number of surfaces in the resulting mesh, and avoids duplicating materials. If false and the 3D model file contains multiple meshes, the surfaces will always be kept separate.

---

String import_script/path = "" 

Path to an import script, which can run code after the import process has completed for custom processing. See Using import scripts for automation for more information.

---

int materials/extract = 0 

Material extraction mode.

- 0 (Keep Internal), materials are not extracted.
- 1 (Extract Once), materials are extracted once and reused on subsequent import.
- 2 (Extract and Overwrite), materials are extracted and overwritten on every import.

---

int materials/extract_format = 0 

Extracted material file format.

- 0 (Text), text file format (*.tres).
- 1 (Binary), binary file format (*.res).
- 2 (Material), binary file format (*.material).

---

String materials/extract_path = "" 

Path extracted materials are saved to. If empty, source scene path is used.

---

bool mesh_library/use_node_names_as_mesh_names = false 

If true, the mesh names will be set to the names of the nodes in the 3D model file. If false, the mesh names will be set to the names of the meshes in the 3D model file. Enabling this is a common work-around when the author of the 3D model file did not properly set the mesh names in Blender or other 3D modeling apps. For example, a file may have a node named "Turret" with a mesh named "Cube.002", so enabling this option will set the mesh name to "Turret" instead of "Cube_002".

---

bool meshes/create_shadow_meshes = true 

If true, enables the generation of shadow meshes on import. This optimizes shadow rendering without reducing quality by welding vertices together when possible. This in turn reduces the memory bandwidth required to render shadows. Shadow mesh generation currently doesn't support using a lower detail level than the source mesh (but shadow rendering will make use of LODs when relevant).

---

bool meshes/ensure_tangents = true 

If true, generate vertex tangents using Mikktspace [http://www.mikktspace.com/] if the input meshes don't have tangent data. When possible, it's recommended to let the 3D modeling software generate tangents on export instead of relying on this option. Tangents are required for correct display of normal and height maps, along with any material/shader features that require tangents.

If you don't need material features that require tangents, disabling this can reduce output file size and speed up importing if the source 3D file doesn't contain tangents.

---

bool meshes/force_disable_compression = false 

If true, mesh compression will not be used. Consider enabling if you notice blocky artifacts in your mesh normals or UVs, or if you have meshes that are larger than a few thousand meters in each direction.

---

bool meshes/generate_lods = true 

If true, generates lower detail variants of the mesh which will be displayed in the distance to improve rendering performance. Not all meshes benefit from LOD, especially if they are never rendered from far away. Disabling this can reduce output file size and speed up importing. See Mesh level of detail (LOD) for more information.

---

int meshes/light_baking = 1 

Configures the meshes' GeometryInstance3D.gi_mode in the 3D scene. If set to Static Lightmaps, sets the meshes' GI mode to Static and generates UV2 on import for LightmapGI baking.

---

float meshes/lightmap_texel_size = 0.2 

Controls the size of each texel on the baked lightmap. A smaller value results in more precise lightmaps, at the cost of larger lightmap sizes and longer bake times.

Note: Only effective if meshes/light_baking is set to Static Lightmaps.

---

bool nodes/apply_root_scale = true 

If true, nodes/root_scale will be applied to the descendant nodes, meshes, animations, bones, etc. This means that if you add a child node later on within the imported scene, it won't be scaled. If false, nodes/root_scale will multiply the scale of the root node instead.

---

bool nodes/import_as_skeleton_bones = false 

Treat all nodes in the imported scene as if they are bones within a single Skeleton3D. Can be used to guarantee that imported animations target skeleton bones rather than nodes. May also be used to assign the "Root" bone in a BoneMap. See Retargeting 3D Skeletons for more information.

---

String nodes/root_name = "" 

Override for the root node name. If empty, the root node will use what the scene specifies, or the file name if the scene does not specify a root name.

---

float nodes/root_scale = 1.0 

The uniform scale to use for the scene root. The default value of 1.0 will not perform any rescaling. See nodes/apply_root_scale for details of how this scale is applied.

---

Script nodes/root_script = null 

If set to a valid script, attaches the script to the root node of the imported scene. If the type of the root node is not compatible with the script, the root node will be replaced with a type that is compatible with the script. This setting can also be used on other non-mesh nodes in the scene to attach scripts to them.

---

String nodes/root_type = "" 

Override for the root node type. If empty, the root node will use what the scene specifies, or Node3D if the scene does not specify a root type. Using a node type that inherits from Node3D is recommended. Otherwise, you'll lose the ability to position the node directly in the 3D editor.

---

bool nodes/use_name_suffixes = true 

If true, will use suffixes in the names of imported objects such as nodes and resources to determine types and properties, such as -noimp to skip import of a node or animation, -alpha to enable alpha transparency on a material, and -vcol to enable vertex colors on a material. Disabling this makes editor-imported files more similar to the original files, and more similar to files imported at runtime. See Node type customization using name suffixes for more information.

---

bool nodes/use_node_type_suffixes = true 

If true, will use suffixes in the node names to determine the node type, such as -col for collision shapes. This is only used when nodes/use_name_suffixes is true. Disabling this makes editor-imported files more similar to the original files, and more similar to files imported at runtime. See Node type customization using name suffixes for more information.

---

bool skins/use_named_skins = true 

If checked, use named Skins for animation. The MeshInstance3D node contains 3 properties of relevance here: a skeleton NodePath pointing to the Skeleton3D node (usually ..), a mesh, and a skin:

- The Skeleton3D node contains a list of bones with names, their pose and rest, a name, and a parent bone.
- The mesh is all of the raw vertex data needed to display a mesh. In terms of the mesh, it knows how vertices are weight-painted and uses some internal numbering often imported from 3D modeling software.
- The skin contains the information necessary to bind this mesh onto this Skeleton3D. For each of the internal bone IDs chosen by the 3D modeling software, it contains two things. Firstly, a matrix known as the Bind Pose Matrix, Inverse Bind Matrix, or IBM for short. Secondly, the Skin contains each bone's name (if skins/use_named_skins is true), or the bone's index within the Skeleton3D list (if skins/use_named_skins is false).

Together, this information is enough to tell Godot how to use the bone poses in the Skeleton3D node to render the mesh from each MeshInstance3D. Note that each MeshInstance3D may share binds, as is common in models exported from Blender, or each MeshInstance3D may use a separate Skin object, as is common in models exported from other tools such as Maya.
# ResourceImporterShaderFile

Inherits: ResourceImporter < RefCounted < Object

Imports native GLSL shaders (not Godot shaders) as an RDShaderFile.

## Description

This imports native GLSL shaders as RDShaderFile resources, for use with low-level RenderingDevice operations. This importer does not handle .gdshader files.
# ResourceImporterSVG

Inherits: ResourceImporter < RefCounted < Object

Imports an SVG file as an automatically scalable texture for use in UI elements and 2D rendering.

## Description

This importer imports DPITexture resources. See also ResourceImporterTexture and ResourceImporterImage.

## Properties

float | base_scale | 1.0
Dictionary | color_map | {}
bool | compress | true
bool | fix_alpha_border | false
bool | premult_alpha | false
float | saturation | 1.0

---

## Property Descriptions

float base_scale = 1.0 

Texture scale. 1.0 is the original SVG size. Higher values result in a larger image.

---

Dictionary color_map = {} 

If set, remaps texture colors according to Color-Color map.

---

bool compress = true 

If true, uses lossless compression for the SVG source.

---

bool fix_alpha_border = false 

If true, puts pixels of the same surrounding color in transition from transparent to opaque areas. For textures displayed with bilinear filtering, this helps to reduce the outline effect when exporting images from an image editor.

---

bool premult_alpha = false 

An alternative to fixing darkened borders with fix_alpha_border is to use premultiplied alpha. By enabling this option, the texture will be converted to this format. A premultiplied alpha texture requires specific materials to be displayed correctly:

- In 2D, a CanvasItemMaterial will need to be created and configured to use the CanvasItemMaterial.BLEND_MODE_PREMULT_ALPHA blend mode on CanvasItems that use this texture. In custom canvas_item shaders, render_mode blend_premul_alpha; should be used.
- In 3D, a BaseMaterial3D will need to be created and configured to use the BaseMaterial3D.BLEND_MODE_PREMULT_ALPHA blend mode on materials that use this texture. In custom spatial shaders, render_mode blend_premul_alpha; should be used.

---

float saturation = 1.0 

Overrides texture saturation.
# ResourceImporterTexture

Inherits: ResourceImporter < RefCounted < Object

Imports an image for use in 2D or 3D rendering.

## Description

This importer imports CompressedTexture2D resources. If you need to process the image in scripts in a more convenient way, use ResourceImporterImage instead. See also ResourceImporterLayeredTexture.

## Tutorials

- Importing images

## Properties

int | compress/channel_pack | 0
int | compress/hdr_compression | 1
bool | compress/high_quality | false
float | compress/lossy_quality | 0.7
int | compress/mode | 0
int | compress/normal_map | 0
float | compress/rdo_quality_loss | 0.0
int | compress/uastc_level | 0
int | detect_3d/compress_to | 1
bool | editor/convert_colors_with_editor_theme | false
bool | editor/scale_with_editor_scale | false
bool | mipmaps/generate | false
int | mipmaps/limit | -1
int | process/channel_remap/alpha | 3
int | process/channel_remap/blue | 2
int | process/channel_remap/green | 1
int | process/channel_remap/red | 0
bool | process/fix_alpha_border | true
bool | process/hdr_as_srgb | false
bool | process/hdr_clamp_exposure | false
bool | process/normal_map_invert_y | false
bool | process/premult_alpha | false
int | process/size_limit | 0
int | roughness/mode | 0
String | roughness/src_normal | ""
float | svg/scale | 1.0

---

## Property Descriptions

int compress/channel_pack = 0 

Controls how color channels should be used in the imported texture.

sRGB Friendly: Prevents the R and RG color formats from being used, as they do not support nonlinear sRGB encoding.

Optimized: Allows the RG color format to be used if the texture does not use the blue channel. This reduces memory usage if the texture's blue channel can be discarded (all pixels must have a blue value of 0).

---

int compress/hdr_compression = 1 

Controls how VRAM compression should be performed for HDR images.

Disabled: Never use VRAM compression for HDR textures, regardless of whether they're opaque or transparent. Instead, the texture is converted to RGBE9995 (9-bits per channel + 5-bit exponent = 32 bits per pixel) to reduce memory usage compared to a half-float or single-precision float image format.

Opaque Only: Only uses VRAM compression for opaque HDR textures. This is due to a limitation of HDR formats, as there is no VRAM-compressed HDR format that supports transparency at the same time.

Always: Force VRAM compression even for HDR textures with an alpha channel. To perform this, the alpha channel is discarded on import.

Note: Only effective on Radiance HDR (.hdr) and OpenEXR (.exr) images.

---

bool compress/high_quality = false 

If true, uses BPTC compression on desktop platforms and ASTC compression on mobile platforms. When using BPTC, BC7 is used for SDR textures and BC6H is used for HDR textures.

If false, uses the faster but lower-quality S3TC compression on desktop platforms and ETC2 on mobile/web platforms. When using S3TC, DXT1 (BC1) is used for opaque textures and DXT5 (BC3) is used for transparent or normal map (RGTC) textures.

BPTC and ASTC support VRAM compression for HDR textures, but S3TC and ETC2 do not (see compress/hdr_compression).

---

float compress/lossy_quality = 0.7 

The quality to use when using the Lossy compression mode. Higher values result in better quality, at the cost of larger file sizes. Lossy quality does not affect memory usage of the imported texture, only its file size on disk.

---

int compress/mode = 0 

The compression mode to use. Each compression mode provides a different tradeoff:

Lossless: Original quality, high memory usage, high size on disk, fast import.

Lossy: Reduced quality, high memory usage, low size on disk, fast import.

VRAM Compressed: Reduced quality, low memory usage, low size on disk, slowest import. Only use for textures in 3D scenes, not for 2D elements.

VRAM Uncompressed: Original quality, high memory usage, highest size on disk, fastest import.

Basis Universal: Reduced quality, low memory usage, lowest size on disk, slow import. Only use for textures in 3D scenes, not for 2D elements.

See Compress mode in the manual for more details.

---

int compress/normal_map = 0 

When using a texture as normal map, only the red and green channels are required. Given regular texture compression algorithms produce artifacts that don't look that nice in normal maps, the RGTC compression format is the best fit for this data. Forcing this option to Enable will make Godot import the image as RGTC compressed. By default, it's set to Detect. This means that if the texture is ever detected to be used as a normal map, it will be changed to Enable and reimported automatically.

Note that RGTC compression affects the resulting normal map image. You will have to adjust custom shaders that use the normal map's blue channel to take this into account. Built-in material shaders already ignore the blue channel in a normal map (regardless of the actual normal map's contents).

---

float compress/rdo_quality_loss = 0.0 

If greater than or equal to 0.01, enables Rate-Distortion Optimization (RDO) to reduce file size. Higher values result in smaller file sizes but lower quality.

Note: Enabling RDO makes encoding times significantly longer, especially when the image is large.

See also ProjectSettings.rendering/textures/basis_universal/rdo_dict_size and ProjectSettings.rendering/textures/basis_universal/zstd_supercompression_level if you want to reduce the file size further.

---

int compress/uastc_level = 0 

The UASTC encoding level. Higher values result in better quality but make encoding times longer.

---

int detect_3d/compress_to = 1 

This changes the compress/mode option that is used when a texture is detected as being used in 3D.

Changing this import option only has an effect if a texture is detected as being used in 3D. Changing this to Disabled then reimporting will not change the existing compress mode on a texture (if it's detected to be used in 3D), but choosing VRAM Compressed or Basis Universal will.

---

bool editor/convert_colors_with_editor_theme = false 

If true, converts the imported image's colors to match EditorSettings.interface/theme/icon_and_font_color. This assumes the image uses the exact same colors as Godot's own color palette for editor icons, with the source file designed for a dark editor theme. This should be enabled for editor plugin icons and custom class icons, but should be left disabled otherwise.

Note: Only available for SVG images.

---

bool editor/scale_with_editor_scale = false 

If true, scales the imported image to match EditorSettings.interface/editor/appearance/custom_display_scale. This should be enabled for editor plugin icons and custom class icons, but should be left disabled otherwise.

Note: Only available for SVG images.

---

bool mipmaps/generate = false 

If true, smaller versions of the texture are generated on import. For example, a 64×64 texture will generate 6 mipmaps (32×32, 16×16, 8×8, 4×4, 2×2, 1×1). This has several benefits:

- Textures will not become grainy in the distance (in 3D), or if scaled down due to Camera2D zoom or CanvasItem scale (in 2D).
- Performance will improve if the texture is displayed in the distance, since sampling smaller versions of the original texture is faster and requires less memory bandwidth.

The downside of mipmaps is that they increase memory usage by roughly 33%.

It's recommended to enable mipmaps in 3D. However, in 2D, this should only be enabled if your project visibly benefits from having mipmaps enabled. If the camera never zooms out significantly, there won't be a benefit to enabling mipmaps but memory usage will increase.

---

int mipmaps/limit = -1 

Unimplemented. This currently has no effect when changed.

---

int process/channel_remap/alpha = 3 

Specifies the data source of the output image's alpha channel.

Red: Use the values from the source image's red channel.

Green: Use the values from the source image's green channel.

Blue: Use the values from the source image's blue channel.

Alpha: Use the values from the source image's alpha channel.

Red Inverted: Use inverted values from the source image's red channel (1.0 - R).

Green Inverted: Use inverted values from the source image's green channel (1.0 - G).

Blue Inverted: Use inverted values from the source image's blue channel (1.0 - B).

Alpha Inverted: Use inverted values from the source image's alpha channel (1.0 - A).

Unused: Set the color channel's value to the default (1.0 for alpha, 0.0 for red, green or blue).

Zero: Set the color channel's value to 0.0.

One: Set the color channel's value to 1.0.

---

int process/channel_remap/blue = 2 

Specifies the data source of the output image's blue channel.

Red: Use the values from the source image's red channel.

Green: Use the values from the source image's green channel.

Blue: Use the values from the source image's blue channel.

Alpha: Use the values from the source image's alpha channel.

Red Inverted: Use inverted values from the source image's red channel (1.0 - R).

Green Inverted: Use inverted values from the source image's green channel (1.0 - G).

Blue Inverted: Use inverted values from the source image's blue channel (1.0 - B).

Alpha Inverted: Use inverted values from the source image's alpha channel (1.0 - A).

Unused: Set the color channel's value to the default (1.0 for alpha, 0.0 for red, green or blue).

Zero: Set the color channel's value to 0.0.

One: Set the color channel's value to 1.0.

---

int process/channel_remap/green = 1 

Specifies the data source of the output image's green channel.

Red: Use the values from the source image's red channel.

Green: Use the values from the source image's green channel.

Blue: Use the values from the source image's blue channel.

Alpha: Use the values from the source image's alpha channel.

Red Inverted: Use inverted values from the source image's red channel (1.0 - R).

Green Inverted: Use inverted values from the source image's green channel (1.0 - G).

Blue Inverted: Use inverted values from the source image's blue channel (1.0 - B).

Alpha Inverted: Use inverted values from the source image's alpha channel (1.0 - A).

Unused: Set the color channel's value to the default (1.0 for alpha, 0.0 for red, green or blue).

Zero: Set the color channel's value to 0.0.

One: Set the color channel's value to 1.0.

---

int process/channel_remap/red = 0 

Specifies the data source of the output image's red channel.

Red: Use the values from the source image's red channel.

Green: Use the values from the source image's green channel.

Blue: Use the values from the source image's blue channel.

Alpha: Use the values from the source image's alpha channel.

Red Inverted: Use inverted values from the source image's red channel (1.0 - R).

Green Inverted: Use inverted values from the source image's green channel (1.0 - G).

Blue Inverted: Use inverted values from the source image's blue channel (1.0 - B).

Alpha Inverted: Use inverted values from the source image's alpha channel (1.0 - A).

Unused: Set the color channel's value to the default (1.0 for alpha, 0.0 for red, green or blue).

Zero: Set the color channel's value to 0.0.

One: Set the color channel's value to 1.0.

---

bool process/fix_alpha_border = true 

If true, puts pixels of the same surrounding color in transition from transparent to opaque areas. For textures displayed with bilinear filtering, this helps to reduce the outline effect when exporting images from an image editor.

It's recommended to leave this enabled (as it is by default), unless this causes issues for a particular image.

---

bool process/hdr_as_srgb = false 

Some HDR images you can find online may be broken and contain data that is encoded using the nonlinear sRGB transfer function (instead of using linear encoding). It is advised not to use those files. If you absolutely have to, enabling process/hdr_as_srgb will make them look correct.

Warning: Enabling process/hdr_as_srgb on well-formatted HDR images will cause the resulting image to look too dark, so leave this on false if unsure.

---

bool process/hdr_clamp_exposure = false 

If true, clamps exposure in the imported high dynamic range images using a smart clamping formula (without introducing visible clipping).

Some HDR panorama images you can find online may contain extremely bright pixels, due to being taken from real life sources without any clipping.

While these HDR panorama images are accurate to real life, this can cause the radiance map generated by Godot to contain sparkles when used as a background sky. This can be seen in material reflections (even on rough materials in extreme cases). Enabling process/hdr_clamp_exposure can resolve this.

---

bool process/normal_map_invert_y = false 

Deprecated: The same result can be achieved by setting process/channel_remap/green to Green Inverted.

If true, convert the normal map from Y- (DirectX-style) to Y+ (OpenGL-style) by inverting its green color channel. This is the normal map convention expected by Godot.

More information about normal maps (including a coordinate order table for popular engines) can be found here [http://wiki.polycount.com/wiki/Normal_Map_Technical_Details].

---

bool process/premult_alpha = false 

An alternative to fixing darkened borders with process/fix_alpha_border is to use premultiplied alpha. By enabling this option, the texture will be converted to this format. A premultiplied alpha texture requires specific materials to be displayed correctly:

- In 2D, a CanvasItemMaterial will need to be created and configured to use the CanvasItemMaterial.BLEND_MODE_PREMULT_ALPHA blend mode on CanvasItems that use this texture. In custom canvas_item shaders, render_mode blend_premul_alpha; should be used.
- In 3D, a BaseMaterial3D will need to be created and configured to use the BaseMaterial3D.BLEND_MODE_PREMULT_ALPHA blend mode on materials that use this texture. In custom spatial shaders, render_mode blend_premul_alpha; should be used.

---

int process/size_limit = 0 

If set to a value greater than 0, the size of the texture is limited on import to a value smaller than or equal to the value specified here. For non-square textures, the size limit affects the longer dimension, with the shorter dimension scaled to preserve aspect ratio. Resizing is performed using cubic interpolation.

This can be used to reduce memory usage without affecting the source images, or avoid issues with textures not displaying on mobile/web platforms (as these usually can't display textures larger than 4096×4096).

Note: Even if this is set to 0, import size is limited to the following dimensions for technical reasons. Depending on compress/mode, textures will be downsampled on import if necessary:

- Lossy: 16383 pixels width or height, whichever is larger;
- Basis Universal: 16384 pixels width or height, whichever is larger;
- All other modes: 32768 pixels width or height, whichever is larger.

---

int roughness/mode = 0 

The color channel to consider as a roughness map in this texture. Only effective if roughness/src_normal is not empty.

---

String roughness/src_normal = "" 

The path to the texture to consider as a normal map for roughness filtering on import. Specifying this can help decrease specular aliasing slightly in 3D.

Roughness filtering on import is only used in 3D rendering, not 2D.

---

float svg/scale = 1.0 

The scale the SVG should be rendered at, with 1.0 being the original design size. Higher values result in a larger image. Note that unlike font oversampling, this affects the size the SVG is rendered at in 2D. See also editor/scale_with_editor_scale.

Note: Only available for SVG images.
# ResourceImporterTextureAtlas

Inherits: ResourceImporter < RefCounted < Object

Imports a collection of textures from a PNG image into an optimized AtlasTexture for 2D rendering.

## Description

This imports a collection of textures from a PNG image into an AtlasTexture or 2D ArrayMesh. This can be used to save memory when importing 2D animations from spritesheets. Texture atlases are only supported in 2D rendering, not 3D. See also ResourceImporterTexture and ResourceImporterLayeredTexture.

Note: ResourceImporterTextureAtlas does not handle importing TileSetAtlasSource, which is created using the TileSet editor instead.

## Properties

String | atlas_file | ""
bool | crop_to_region | false
int | import_mode | 0
bool | trim_alpha_border_from_region | true

---

## Property Descriptions

String atlas_file = "" 

Path to the atlas spritesheet. This must be set to valid path to a PNG image. Otherwise, the atlas will fail to import.

---

bool crop_to_region = false 

If true, discards empty areas from the atlas. This only affects final sprite positioning, not storage. See also trim_alpha_border_from_region.

Note: Only effective if import_mode is Region.

---

int import_mode = 0 

Region: Imports the atlas in an AtlasTexture resource, which is rendered as a rectangle. This is fast to render, but transparent areas still have to be rendered if they can't be trimmed effectively by trim_alpha_border_from_region. This can reduce performance when rendering large sprites on screen.

Mesh: Imports the atlas as an ArrayMesh resource, keeping the original bitmap visible (but rendered as a polygon). This can be used to reduce fill rate when rendering large transparent sprites, at the cost of slower rendering if there are little to no transparent areas in the sprite.

---

bool trim_alpha_border_from_region = true 

If true, trims the region to exclude fully transparent pixels using a clipping rectangle (which is never rotated). This can be used to save memory. See also crop_to_region.

Note: Only effective if import_mode is Region.
# ResourceImporterWAV

Inherits: ResourceImporter < RefCounted < Object

Imports a WAV audio file for playback.

## Description

WAV is an uncompressed format, which can provide higher quality compared to Ogg Vorbis and MP3. It also has the lowest CPU cost to decode. This means high numbers of WAV sounds can be played at the same time, even on low-end devices.

By default, Godot imports WAV files using the lossy Quite OK Audio compression. You may change this by setting the compress/mode property.

## Tutorials

- Importing audio samples

## Properties

int | compress/mode | 2
int | edit/loop_begin | 0
int | edit/loop_end | -1
int | edit/loop_mode | 0
bool | edit/normalize | false
bool | edit/trim | false
bool | force/8_bit | false
bool | force/max_rate | false
float | force/max_rate_hz | 44100
bool | force/mono | false

---

## Property Descriptions

int compress/mode = 2 

The compression mode to use on import.

- PCM (Uncompressed): Imports audio data without any form of compression, preserving the highest possible quality. It has the lowest CPU cost, but the highest memory usage.
- IMA ADPCM: Applies fast, lossy compression during import, noticeably decreasing the quality, but with low CPU cost and memory usage. Does not support seeking and only Forward loop mode is supported.
- `Quite OK Audio `__: Also applies lossy compression on import, having a slightly higher CPU cost compared to IMA ADPCM, but much higher quality and the lowest memory usage.

---

int edit/loop_begin = 0 

The begin loop point to use when edit/loop_mode is Forward, Ping-Pong, or Backward. This is set in samples after the beginning of the audio file.

---

int edit/loop_end = -1 

The end loop point to use when edit/loop_mode is Forward, Ping-Pong, or Backward. This is set in samples after the beginning of the audio file. A value of -1 uses the end of the audio file as the end loop point.

---

int edit/loop_mode = 0 

Controls how audio should loop.

- Detect From WAV: Uses loop information from the WAV metadata.
- Disabled: Don't loop audio, even if the metadata indicates the file playback should loop.
- Forward: Standard audio looping. Plays the audio forward from the beginning to edit/loop_end, then returns to edit/loop_begin and repeats.
- Ping-Pong: Plays the audio forward until edit/loop_end, then backwards to edit/loop_begin, repeating this cycle.
- Backward: Plays the audio backwards from edit/loop_end to edit/loop_begin, then repeats.

Note: In AudioStreamPlayer, the AudioStreamPlayer.finished signal won't be emitted for looping audio when it reaches the end of the audio file, as the audio will keep playing indefinitely.

---

bool edit/normalize = false 

If true, normalize the audio volume so that its peak volume is equal to 0 dB. When enabled, normalization will make audio sound louder depending on its original peak volume.

---

bool edit/trim = false 

If true, automatically trim the beginning and end of the audio if it's lower than -50 dB after normalization (see edit/normalize). This prevents having files with silence at the beginning or end, which increases their size unnecessarily and adds latency to the moment they are played back. A fade-in/fade-out period of 500 samples is also used during trimming to avoid audible pops.

---

bool force/8_bit = false 

If true, forces the imported audio to use 8-bit quantization if the source file is 16-bit or higher.

Enabling this is generally not recommended, as 8-bit quantization decreases audio quality significantly. If you need smaller file sizes, consider using Ogg Vorbis or MP3 audio instead.

---

bool force/max_rate = false 

If set to a value greater than 0, forces the audio's sample rate to be reduced to a value lower than or equal to the value specified in force/max_rate_hz.

This can decrease file size noticeably on certain sounds, without impacting quality depending on the actual sound's contents. See Best practices for more information.

---

float force/max_rate_hz = 44100 

The frequency to limit the imported audio sample to (in Hz). Only effective if force/max_rate is true.

---

bool force/mono = false 

If true, forces the imported audio to be mono if the source file is stereo. This decreases the file size by 50% by merging the two channels into one.
# ResourceLoader

Inherits: Object

A singleton for loading resource files.

## Description

A singleton used to load resource files from the filesystem.

It uses the many ResourceFormatLoader classes registered in the engine (either built-in or from a plugin) to load files into memory and convert them to a format that can be used by the engine.

Note: You have to import the files into the engine first to load them using load(). If you want to load Images at run-time, you may use Image.load(). If you want to import audio files, you can use the snippet described in AudioStreamMP3.data.

Note: Non-resource files such as plain text files cannot be read using ResourceLoader. Use FileAccess for those files instead, and be aware that non-resource files are not exported by default (see notes in the FileAccess class description for instructions on exporting them).

## Tutorials

- Threaded Loading Demo [https://godotengine.org/asset-library/asset/2778]
- Operating System Testing Demo [https://godotengine.org/asset-library/asset/2789]

## Methods

void | add_resource_format_loader(format_loader: ResourceFormatLoader, at_front: bool = false)
bool | exists(path: String, type_hint: String = "")
Resource | get_cached_ref(path: String)
PackedStringArray | get_dependencies(path: String)
PackedStringArray | get_recognized_extensions_for_type(type: String)
int | get_resource_uid(path: String)
bool | has_cached(path: String)
PackedStringArray | list_directory(directory_path: String)
Resource | load(path: String, type_hint: String = "", cache_mode: CacheMode = 1)
Resource | load_threaded_get(path: String)
ThreadLoadStatus | load_threaded_get_status(path: String, progress: Array = [])
Error | load_threaded_request(path: String, type_hint: String = "", use_sub_threads: bool = false, cache_mode: CacheMode = 1)
void | remove_resource_format_loader(format_loader: ResourceFormatLoader)
void | set_abort_on_missing_resources(abort: bool)

---

## Enumerations

enum ThreadLoadStatus
ThreadLoadStatus THREAD_LOAD_INVALID_RESOURCE = 0

The resource is invalid, or has not been loaded with load_threaded_request().

ThreadLoadStatus THREAD_LOAD_IN_PROGRESS = 1

The resource is still being loaded.

ThreadLoadStatus THREAD_LOAD_FAILED = 2

Some error occurred during loading and it failed.

ThreadLoadStatus THREAD_LOAD_LOADED = 3

The resource was loaded successfully and can be accessed via load_threaded_get().

---

enum CacheMode
CacheMode CACHE_MODE_IGNORE = 0

Neither the main resource (the one requested to be loaded) nor any of its subresources are retrieved from cache nor stored into it. Dependencies (external resources) are loaded with CACHE_MODE_REUSE.

CacheMode CACHE_MODE_REUSE = 1

The main resource (the one requested to be loaded), its subresources, and its dependencies (external resources) are retrieved from cache if present, instead of loaded. Those not cached are loaded and then stored into the cache. The same rules are propagated recursively down the tree of dependencies (external resources).

CacheMode CACHE_MODE_REPLACE = 2

Like CACHE_MODE_REUSE, but the cache is checked for the main resource (the one requested to be loaded) as well as for each of its subresources. Those already in the cache, as long as the loaded and cached types match, have their data refreshed from storage into the already existing instances. Otherwise, they are recreated as completely new objects.

CacheMode CACHE_MODE_IGNORE_DEEP = 3

Like CACHE_MODE_IGNORE, but propagated recursively down the tree of dependencies (external resources).

CacheMode CACHE_MODE_REPLACE_DEEP = 4

Like CACHE_MODE_REPLACE, but propagated recursively down the tree of dependencies (external resources).

---

## Method Descriptions

void add_resource_format_loader(format_loader: ResourceFormatLoader, at_front: bool = false) 

Registers a new ResourceFormatLoader. The ResourceLoader will use the ResourceFormatLoader as described in load().

This method is performed implicitly for ResourceFormatLoaders written in GDScript (see ResourceFormatLoader for more information).

---

bool exists(path: String, type_hint: String = "") 

Returns whether a recognized resource exists for the given path.

An optional type_hint can be used to further specify the Resource type that should be handled by the ResourceFormatLoader. Anything that inherits from Resource can be used as a type hint, for example Image.

Note: If you use Resource.take_over_path(), this method will return true for the taken path even if the resource wasn't saved (i.e. exists only in resource cache).

---

Resource get_cached_ref(path: String) 

Returns the cached resource reference for the given path.

Note: If the resource is not cached, the returned Resource will be invalid.

---

PackedStringArray get_dependencies(path: String) 

Returns the dependencies for the resource at the given path.

Each dependency is a string that can be divided into sections by ::. There can be either one section or three sections, with the second section always being empty. When there is one section, it contains the file path. When there are three sections, the first section contains the UID and the third section contains the fallback path.

```gdscript
for dependency in ResourceLoader.get_dependencies(path):
    if dependency.contains("::"):
        print(dependency.get_slice("::", 0)) # Prints the UID.
        print(dependency.get_slice("::", 2)) # Prints the fallback path.
    else:
        print(dependency) # Prints the path.
```

---

PackedStringArray get_recognized_extensions_for_type(type: String) 

Returns the list of recognized extensions for a resource type.

---

int get_resource_uid(path: String) 

Returns the ID associated with a given resource path, or -1 when no such ID exists.

---

bool has_cached(path: String) 

Returns whether a cached resource is available for the given path.

Once a resource has been loaded by the engine, it is cached in memory for faster access, and future calls to the load() method will use the cached version. The cached resource can be overridden by using Resource.take_over_path() on a new resource for that same path.

---

PackedStringArray list_directory(directory_path: String) 

Lists a directory, returning all resources and subdirectories contained within. The resource files have the original file names as visible in the editor before exporting. The directories have "/" appended.

```gdscript
# Prints ["extra_data/", "model.gltf", "model.tscn", "model_slime.png"]
print(ResourceLoader.list_directory("res://assets/enemies/slime"))
```

Note: The order of files and directories returned by this method is not deterministic, and can vary between operating systems.

Note: To normally traverse the filesystem, see DirAccess.

---

Resource load(path: String, type_hint: String = "", cache_mode: CacheMode = 1) 

Loads a resource at the given path, caching the result for further access.

The registered ResourceFormatLoaders are queried sequentially to find the first one which can handle the file's extension, and then attempt loading. If loading fails, the remaining ResourceFormatLoaders are also attempted.

An optional type_hint can be used to further specify the Resource type that should be handled by the ResourceFormatLoader. Anything that inherits from Resource can be used as a type hint, for example Image.

The cache_mode property defines whether and how the cache should be used or updated when loading the resource.

Returns an empty resource if no ResourceFormatLoader could handle the file, and prints an error if no file is found at the specified path.

GDScript has a simplified @GDScript.load() built-in method which can be used in most situations, leaving the use of ResourceLoader for more advanced scenarios.

Note: If ProjectSettings.editor/export/convert_text_resources_to_binary is true, @GDScript.load() will not be able to read converted files in an exported project. If you rely on run-time loading of files present within the PCK, set ProjectSettings.editor/export/convert_text_resources_to_binary to false.

Note: Relative paths will be prefixed with "res://" before loading, to avoid unexpected results make sure your paths are absolute.

---

Resource load_threaded_get(path: String) 

Returns the resource loaded by load_threaded_request().

If this is called before the loading thread is done (i.e. load_threaded_get_status() is not THREAD_LOAD_LOADED), the calling thread will be blocked until the resource has finished loading. However, it's recommended to use load_threaded_get_status() to known when the load has actually completed.

---

ThreadLoadStatus load_threaded_get_status(path: String, progress: Array = []) 

Returns the status of a threaded loading operation started with load_threaded_request() for the resource at path.

An array variable can optionally be passed via progress, and will return a one-element array containing the ratio of completion of the threaded loading (between 0.0 and 1.0).

Note: The recommended way of using this method is to call it during different frames (e.g., in Node._process(), instead of a loop).

---

Error load_threaded_request(path: String, type_hint: String = "", use_sub_threads: bool = false, cache_mode: CacheMode = 1) 

Loads the resource using threads. If use_sub_threads is true, multiple threads will be used to load the resource, which makes loading faster, but may affect the main thread (and thus cause game slowdowns).

The cache_mode parameter defines whether and how the cache should be used or updated when loading the resource.

---

void remove_resource_format_loader(format_loader: ResourceFormatLoader) 

Unregisters the given ResourceFormatLoader.

---

void set_abort_on_missing_resources(abort: bool) 

Changes the behavior on missing sub-resources. The default behavior is to abort loading.
# ResourceSaver

Inherits: Object

A singleton for saving Resources to the filesystem.

## Description

A singleton for saving resource types to the filesystem.

It uses the many ResourceFormatSaver classes registered in the engine (either built-in or from a plugin) to save resource data to text-based (e.g. .tres or .tscn) or binary files (e.g. .res or .scn).

## Methods

void | add_resource_format_saver(format_saver: ResourceFormatSaver, at_front: bool = false)
PackedStringArray | get_recognized_extensions(type: Resource)
int | get_resource_id_for_path(path: String, generate: bool = false)
void | remove_resource_format_saver(format_saver: ResourceFormatSaver)
Error | save(resource: Resource, path: String = "", flags: BitField[SaverFlags] = 0)
Error | set_uid(resource: String, uid: int)

---

## Enumerations

flags SaverFlags: 

SaverFlags FLAG_NONE = 0

No resource saving option.

SaverFlags FLAG_RELATIVE_PATHS = 1

Save the resource with a path relative to the scene which uses it.

SaverFlags FLAG_BUNDLE_RESOURCES = 2

Bundles external resources.

SaverFlags FLAG_CHANGE_PATH = 4

Changes the Resource.resource_path of the saved resource to match its new location.

SaverFlags FLAG_OMIT_EDITOR_PROPERTIES = 8

Do not save editor-specific metadata (identified by their __editor prefix).

SaverFlags FLAG_SAVE_BIG_ENDIAN = 16

Save as big endian (see FileAccess.big_endian).

SaverFlags FLAG_COMPRESS = 32

Compress the resource on save using FileAccess.COMPRESSION_ZSTD. Only available for binary resource types.

SaverFlags FLAG_REPLACE_SUBRESOURCE_PATHS = 64

Take over the paths of the saved subresources (see Resource.take_over_path()).

---

## Method Descriptions

void add_resource_format_saver(format_saver: ResourceFormatSaver, at_front: bool = false) 

Registers a new ResourceFormatSaver. The ResourceSaver will use the ResourceFormatSaver as described in save().

This method is performed implicitly for ResourceFormatSavers written in GDScript (see ResourceFormatSaver for more information).

---

PackedStringArray get_recognized_extensions(type: Resource) 

Returns the list of extensions available for saving a resource of a given type.

---

int get_resource_id_for_path(path: String, generate: bool = false) 

Returns the resource ID for the given path. If generate is true, a new resource ID will be generated if one for the path is not found. If generate is false and the path is not found, ResourceUID.INVALID_ID is returned.

---

void remove_resource_format_saver(format_saver: ResourceFormatSaver) 

Unregisters the given ResourceFormatSaver.

---

Error save(resource: Resource, path: String = "", flags: BitField[SaverFlags] = 0) 

Saves a resource to disk to the given path, using a ResourceFormatSaver that recognizes the resource object. If path is empty, ResourceSaver will try to use Resource.resource_path.

The flags bitmask can be specified to customize the save behavior.

Returns @GlobalScope.OK on success.

Note: When the project is running, any generated UID associated with the resource will not be saved as the required code is only executed in editor mode.

---

Error set_uid(resource: String, uid: int) 

Sets the UID of the given resource path to uid. You can generate a new UID using ResourceUID.create_id().

Since resources will normally get a UID automatically, this method is only useful in very specific cases.
# ResourceUID

Inherits: Object

A singleton that manages the unique identifiers of all resources within a project.

## Description

Resource UIDs (Unique IDentifiers) allow the engine to keep references between resources intact, even if files are renamed or moved. They can be accessed with uid://.

ResourceUID keeps track of all registered resource UIDs in a project, generates new UIDs, and converts between their string and integer representations.

## Methods

void | add_id(id: int, path: String)
int | create_id()
int | create_id_for_path(path: String)
String | ensure_path(path_or_uid: String) static
String | get_id_path(id: int) const
bool | has_id(id: int) const
String | id_to_text(id: int) const
String | path_to_uid(path: String) static
void | remove_id(id: int)
void | set_id(id: int, path: String)
int | text_to_id(text_id: String) const
String | uid_to_path(uid: String) static

---

## Constants

INVALID_ID = -1 

The value to use for an invalid UID, for example if the resource could not be loaded.

Its text representation is uid://.

---

## Method Descriptions

void add_id(id: int, path: String) 

Adds a new UID value which is mapped to the given resource path.

Fails with an error if the UID already exists, so be sure to check has_id() beforehand, or use set_id() instead.

---

int create_id() 

Generates a random resource UID which is guaranteed to be unique within the list of currently loaded UIDs.

In order for this UID to be registered, you must call add_id() or set_id().

---

int create_id_for_path(path: String) 

Like create_id(), but the UID is seeded with the provided path and project name. UIDs generated for that path will be always the same within the current project.

---

String ensure_path(path_or_uid: String) static 

Returns a path, converting path_or_uid if necessary. Fails and returns an empty string if an invalid UID is provided.

---

String get_id_path(id: int) const 

Returns the path that the given UID value refers to.

Fails with an error if the UID does not exist, so be sure to check has_id() beforehand.

---

bool has_id(id: int) const 

Returns whether the given UID value is known to the cache.

---

String id_to_text(id: int) const 

Converts the given UID to a uid:// string value.

---

String path_to_uid(path: String) static 

Converts the provided resource path to a UID. Returns the unchanged path if it has no associated UID.

---

void remove_id(id: int) 

Removes a loaded UID value from the cache.

Fails with an error if the UID does not exist, so be sure to check has_id() beforehand.

---

void set_id(id: int, path: String) 

Updates the resource path of an existing UID.

Fails with an error if the UID does not exist, so be sure to check has_id() beforehand, or use add_id() instead.

---

int text_to_id(text_id: String) const 

Extracts the UID value from the given uid:// string.

---

String uid_to_path(uid: String) static 

Converts the provided uid to a path. Prints an error if the UID is invalid.
# SceneMultiplayer

Inherits: MultiplayerAPI < RefCounted < Object

High-level multiplayer API implementation.

## Description

This class is the default implementation of MultiplayerAPI, used to provide multiplayer functionalities in Godot Engine.

This implementation supports RPCs via Node.rpc() and Node.rpc_id() and requires MultiplayerAPI.rpc() to be passed a Node (it will fail for other object types).

This implementation additionally provide SceneTree replication via the MultiplayerSpawner and MultiplayerSynchronizer nodes, and the SceneReplicationConfig resource.

Note: The high-level multiplayer API protocol is an implementation detail and isn't meant to be used by non-Godot servers. It may change without notice.

Note: When exporting to Android, make sure to enable the INTERNET permission in the Android export preset before exporting the project or using one-click deploy. Otherwise, network communication of any kind will be blocked by Android.

## Properties

bool | allow_object_decoding | false
Callable | auth_callback | Callable()
float | auth_timeout | 3.0
int | max_delta_packet_size | 65535
int | max_sync_packet_size | 1350
bool | refuse_new_connections | false
NodePath | root_path | NodePath("")
bool | server_relay | true

## Methods

void | clear()
Error | complete_auth(id: int)
void | disconnect_peer(id: int)
PackedInt32Array | get_authenticating_peers()
Error | send_auth(id: int, data: PackedByteArray)
Error | send_bytes(bytes: PackedByteArray, id: int = 0, mode: TransferMode = 2, channel: int = 0)

---

## Signals

peer_authenticating(id: int) 

Emitted when this MultiplayerAPI's MultiplayerAPI.multiplayer_peer connects to a new peer and a valid auth_callback is set. In this case, the MultiplayerAPI.peer_connected will not be emitted until complete_auth() is called with given peer id. While in this state, the peer will not be included in the list returned by MultiplayerAPI.get_peers() (but in the one returned by get_authenticating_peers()), and only authentication data will be sent or received. See send_auth() for sending authentication data.

---

peer_authentication_failed(id: int) 

Emitted when this MultiplayerAPI's MultiplayerAPI.multiplayer_peer disconnects from a peer for which authentication had not yet completed. See peer_authenticating.

---

peer_packet(id: int, packet: PackedByteArray) 

Emitted when this MultiplayerAPI's MultiplayerAPI.multiplayer_peer receives a packet with custom data (see send_bytes()). ID is the peer ID of the peer that sent the packet.

---

## Property Descriptions

bool allow_object_decoding = false 

- void set_allow_object_decoding(value: bool)
- bool is_object_decoding_allowed()

If true, the MultiplayerAPI will allow encoding and decoding of object during RPCs.

Warning: Deserialized objects can contain code which gets executed. Do not use this option if the serialized object comes from untrusted sources to avoid potential security threat such as remote code execution.

---

Callable auth_callback = Callable() 

- void set_auth_callback(value: Callable)
- Callable get_auth_callback()

The callback to execute when receiving authentication data sent via send_auth(). If the Callable is empty (default), peers will be automatically accepted as soon as they connect.

---

float auth_timeout = 3.0 

- void set_auth_timeout(value: float)
- float get_auth_timeout()

If set to a value greater than 0.0, the maximum duration in seconds peers can stay in the authenticating state, after which the authentication will automatically fail. See the peer_authenticating and peer_authentication_failed signals.

---

int max_delta_packet_size = 65535 

- void set_max_delta_packet_size(value: int)
- int get_max_delta_packet_size()

Maximum size of each delta packet. Higher values increase the chance of receiving full updates in a single frame, but also the chance of causing networking congestion (higher latency, disconnections). See MultiplayerSynchronizer.

---

int max_sync_packet_size = 1350 

- void set_max_sync_packet_size(value: int)
- int get_max_sync_packet_size()

Maximum size of each synchronization packet. Higher values increase the chance of receiving full updates in a single frame, but also the chance of packet loss. See MultiplayerSynchronizer.

---

bool refuse_new_connections = false 

- void set_refuse_new_connections(value: bool)
- bool is_refusing_new_connections()

If true, the MultiplayerAPI's MultiplayerAPI.multiplayer_peer refuses new incoming connections.

---

NodePath root_path = NodePath("") 

- void set_root_path(value: NodePath)
- NodePath get_root_path()

The root path to use for RPCs and replication. Instead of an absolute path, a relative path will be used to find the node upon which the RPC should be executed.

This effectively allows to have different branches of the scene tree to be managed by different MultiplayerAPI, allowing for example to run both client and server in the same scene.

---

bool server_relay = true 

- void set_server_relay_enabled(value: bool)
- bool is_server_relay_enabled()

Enable or disable the server feature that notifies clients of other peers' connection/disconnection, and relays messages between them. When this option is false, clients won't be automatically notified of other peers and won't be able to send them packets through the server.

Note: Changing this option while other peers are connected may lead to unexpected behaviors.

Note: Support for this feature may depend on the current MultiplayerPeer configuration. See MultiplayerPeer.is_server_relay_supported().

---

## Method Descriptions

void clear() 

Clears the current SceneMultiplayer network state (you shouldn't call this unless you know what you are doing).

---

Error complete_auth(id: int) 

Mark the authentication step as completed for the remote peer identified by id. The MultiplayerAPI.peer_connected signal will be emitted for this peer once the remote side also completes the authentication. No further authentication messages are expected to be received from this peer.

If a peer disconnects before completing authentication, either due to a network issue, the auth_timeout expiring, or manually calling disconnect_peer(), the peer_authentication_failed signal will be emitted instead of MultiplayerAPI.peer_disconnected.

---

void disconnect_peer(id: int) 

Disconnects the peer identified by id, removing it from the list of connected peers, and closing the underlying connection with it.

---

PackedInt32Array get_authenticating_peers() 

Returns the IDs of the peers currently trying to authenticate with this MultiplayerAPI.

---

Error send_auth(id: int, data: PackedByteArray) 

Sends the specified data to the remote peer identified by id as part of an authentication message. This can be used to authenticate peers, and control when MultiplayerAPI.peer_connected is emitted (and the remote peer accepted as one of the connected peers).

---

Error send_bytes(bytes: PackedByteArray, id: int = 0, mode: TransferMode = 2, channel: int = 0) 

Sends the given raw bytes to a specific peer identified by id (see MultiplayerPeer.set_target_peer()). Default ID is 0, i.e. broadcast to all peers.
# SceneState

Inherits: RefCounted < Object

Provides access to a scene file's information.

## Description

Maintains a list of resources, nodes, exported and overridden properties, and built-in scripts associated with a scene. They cannot be modified from a SceneState, only accessed. Useful for peeking into what a PackedScene contains without instantiating it.

This class cannot be instantiated directly, it is retrieved for a given scene as the result of PackedScene.get_state().

## Methods

SceneState | get_base_scene_state() const
Array | get_connection_binds(idx: int) const
int | get_connection_count() const
int | get_connection_flags(idx: int) const
StringName | get_connection_method(idx: int) const
StringName | get_connection_signal(idx: int) const
NodePath | get_connection_source(idx: int) const
NodePath | get_connection_target(idx: int) const
int | get_connection_unbinds(idx: int) const
int | get_node_count() const
PackedStringArray | get_node_groups(idx: int) const
int | get_node_index(idx: int) const
PackedScene | get_node_instance(idx: int) const
String | get_node_instance_placeholder(idx: int) const
StringName | get_node_name(idx: int) const
NodePath | get_node_owner_path(idx: int) const
NodePath | get_node_path(idx: int, for_parent: bool = false) const
int | get_node_property_count(idx: int) const
StringName | get_node_property_name(idx: int, prop_idx: int) const
Variant | get_node_property_value(idx: int, prop_idx: int) const
StringName | get_node_type(idx: int) const
String | get_path() const
bool | is_node_instance_placeholder(idx: int) const

---

## Enumerations

enum GenEditState
GenEditState GEN_EDIT_STATE_DISABLED = 0

If passed to PackedScene.instantiate(), blocks edits to the scene state.

GenEditState GEN_EDIT_STATE_INSTANCE = 1

If passed to PackedScene.instantiate(), provides inherited scene resources to the local scene.

Note: Only available in editor builds.

GenEditState GEN_EDIT_STATE_MAIN = 2

If passed to PackedScene.instantiate(), provides local scene resources to the local scene. Only the main scene should receive the main edit state.

Note: Only available in editor builds.

GenEditState GEN_EDIT_STATE_MAIN_INHERITED = 3

If passed to PackedScene.instantiate(), it's similar to GEN_EDIT_STATE_MAIN, but for the case where the scene is being instantiated to be the base of another one.

Note: Only available in editor builds.

---

## Method Descriptions

SceneState get_base_scene_state() const 

Returns the SceneState of the scene that this scene inherits from, or null if it doesn't inherit from any scene.

---

Array get_connection_binds(idx: int) const 

Returns the list of bound parameters for the signal at idx.

---

int get_connection_count() const 

Returns the number of signal connections in the scene.

The idx argument used to query connection metadata in other get_connection_* methods in the interval [0, get_connection_count() - 1].

---

int get_connection_flags(idx: int) const 

Returns the connection flags for the signal at idx. See ConnectFlags constants.

---

StringName get_connection_method(idx: int) const 

Returns the method connected to the signal at idx.

---

StringName get_connection_signal(idx: int) const 

Returns the name of the signal at idx.

---

NodePath get_connection_source(idx: int) const 

Returns the path to the node that owns the signal at idx, relative to the root node.

---

NodePath get_connection_target(idx: int) const 

Returns the path to the node that owns the method connected to the signal at idx, relative to the root node.

---

int get_connection_unbinds(idx: int) const 

Returns the number of unbound parameters for the signal at idx.

---

int get_node_count() const 

Returns the number of nodes in the scene.

The idx argument used to query node data in other get_node_* methods in the interval [0, get_node_count() - 1].

---

PackedStringArray get_node_groups(idx: int) const 

Returns the list of group names associated with the node at idx.

---

int get_node_index(idx: int) const 

Returns the node's index, which is its position relative to its siblings. This is only relevant and saved in scenes for cases where new nodes are added to an instantiated or inherited scene among siblings from the base scene. Despite the name, this index is not related to the idx argument used here and in other methods.

---

PackedScene get_node_instance(idx: int) const 

Returns a PackedScene for the node at idx (i.e. the whole branch starting at this node, with its child nodes and resources), or null if the node is not an instance.

---

String get_node_instance_placeholder(idx: int) const 

Returns the path to the represented scene file if the node at idx is an InstancePlaceholder.

---

StringName get_node_name(idx: int) const 

Returns the name of the node at idx.

---

NodePath get_node_owner_path(idx: int) const 

Returns the path to the owner of the node at idx, relative to the root node.

---

NodePath get_node_path(idx: int, for_parent: bool = false) const 

Returns the path to the node at idx.

If for_parent is true, returns the path of the idx node's parent instead.

---

int get_node_property_count(idx: int) const 

Returns the number of exported or overridden properties for the node at idx.

The prop_idx argument used to query node property data in other get_node_property_* methods in the interval [0, get_node_property_count() - 1].

---

StringName get_node_property_name(idx: int, prop_idx: int) const 

Returns the name of the property at prop_idx for the node at idx.

---

Variant get_node_property_value(idx: int, prop_idx: int) const 

Returns the value of the property at prop_idx for the node at idx.

---

StringName get_node_type(idx: int) const 

Returns the type of the node at idx.

---

String get_path() const 

Returns the resource path to the represented PackedScene.

---

bool is_node_instance_placeholder(idx: int) const 

Returns true if the node at idx is an InstancePlaceholder.
# SceneTree

Inherits: MainLoop < Object

Manages the game loop via a hierarchy of nodes.

## Description

As one of the most important classes, the SceneTree manages the hierarchy of nodes in a scene, as well as scenes themselves. Nodes can be added, fetched and removed. The whole scene tree (and thus the current scene) can be paused. Scenes can be loaded, switched and reloaded.

You can also use the SceneTree to organize your nodes into groups: every node can be added to as many groups as you want to create, e.g. an "enemy" group. You can then iterate these groups or even call methods and set properties on all the nodes belonging to any given group.

SceneTree is the default MainLoop implementation used by the engine, and is thus in charge of the game loop.

## Tutorials

- SceneTree
- Multiple resolutions

## Properties

bool | auto_accept_quit | true
Node | current_scene |
bool | debug_collisions_hint | false
bool | debug_navigation_hint | false
bool | debug_paths_hint | false
Node | edited_scene_root |
bool | multiplayer_poll | true
bool | paused | false
bool | physics_interpolation | false
bool | quit_on_go_back | true
Window | root |

## Methods

void | call_group(group: StringName, method: StringName, ...) vararg
void | call_group_flags(flags: int, group: StringName, method: StringName, ...) vararg
Error | change_scene_to_file(path: String)
Error | change_scene_to_node(node: Node)
Error | change_scene_to_packed(packed_scene: PackedScene)
SceneTreeTimer | create_timer(time_sec: float, process_always: bool = true, process_in_physics: bool = false, ignore_time_scale: bool = false)
Tween | create_tween()
Node | get_first_node_in_group(group: StringName)
int | get_frame() const
MultiplayerAPI | get_multiplayer(for_path: NodePath = NodePath("")) const
int | get_node_count() const
int | get_node_count_in_group(group: StringName) const
Array[Node] | get_nodes_in_group(group: StringName)
Array[Tween] | get_processed_tweens()
bool | has_group(name: StringName) const
bool | is_accessibility_enabled() const
bool | is_accessibility_supported() const
void | notify_group(group: StringName, notification: int)
void | notify_group_flags(call_flags: int, group: StringName, notification: int)
void | queue_delete(obj: Object)
void | quit(exit_code: int = 0)
Error | reload_current_scene()
void | set_group(group: StringName, property: String, value: Variant)
void | set_group_flags(call_flags: int, group: StringName, property: String, value: Variant)
void | set_multiplayer(multiplayer: MultiplayerAPI, root_path: NodePath = NodePath(""))
void | unload_current_scene()

---

## Signals

node_added(node: Node) 

Emitted when the node enters this tree.

---

node_configuration_warning_changed(node: Node) 

Emitted when the node's Node.update_configuration_warnings() is called. Only emitted in the editor.

---

node_removed(node: Node) 

Emitted when the node exits this tree.

---

node_renamed(node: Node) 

Emitted when the node's Node.name is changed.

---

physics_frame() 

Emitted immediately before Node._physics_process() is called on every node in this tree.

---

process_frame() 

Emitted immediately before Node._process() is called on every node in this tree.

---

scene_changed() 

Emitted after the new scene is added to scene tree and initialized. Can be used to reliably access current_scene when changing scenes.

```gdscript
# This code should be inside an autoload.
get_tree().change_scene_to_file(other_scene_path)
await get_tree().scene_changed
print(get_tree().current_scene) # Prints the new scene.
```

---

tree_changed() 

Emitted any time the tree's hierarchy changes (nodes being moved, renamed, etc.).

---

tree_process_mode_changed() 

Emitted when the Node.process_mode of any node inside the tree is changed. Only emitted in the editor, to update the visibility of disabled nodes.

---

## Enumerations

enum GroupCallFlags
GroupCallFlags GROUP_CALL_DEFAULT = 0

Call nodes within a group with no special behavior (default).

GroupCallFlags GROUP_CALL_REVERSE = 1

Call nodes within a group in reverse tree hierarchy order (all nested children are called before their respective parent nodes).

GroupCallFlags GROUP_CALL_DEFERRED = 2

Call nodes within a group at the end of the current frame (can be either process or physics frame), similar to Object.call_deferred().

GroupCallFlags GROUP_CALL_UNIQUE = 4

Call nodes within a group only once, even if the call is executed many times in the same frame. Must be combined with GROUP_CALL_DEFERRED to work.

Note: Different arguments are not taken into account. Therefore, when the same call is executed with different arguments, only the first call will be performed.

---

## Property Descriptions

bool auto_accept_quit = true 

- void set_auto_accept_quit(value: bool)
- bool is_auto_accept_quit()

If true, the application automatically accepts quitting requests.

For mobile platforms, see quit_on_go_back.

---

Node current_scene 

- void set_current_scene(value: Node)
- Node get_current_scene()

The root node of the currently loaded main scene, usually as a direct child of root. See also change_scene_to_file(), change_scene_to_packed(), and reload_current_scene().

Warning: Setting this property directly may not work as expected, as it does not add or remove any nodes from this tree.

---

bool debug_collisions_hint = false 

- void set_debug_collisions_hint(value: bool)
- bool is_debugging_collisions_hint()

If true, collision shapes will be visible when running the game from the editor for debugging purposes.

Note: This property is not designed to be changed at run-time. Changing the value of debug_collisions_hint while the project is running will not have the desired effect.

---

bool debug_navigation_hint = false 

- void set_debug_navigation_hint(value: bool)
- bool is_debugging_navigation_hint()

If true, navigation polygons will be visible when running the game from the editor for debugging purposes.

Note: This property is not designed to be changed at run-time. Changing the value of debug_navigation_hint while the project is running will not have the desired effect.

---

bool debug_paths_hint = false 

- void set_debug_paths_hint(value: bool)
- bool is_debugging_paths_hint()

If true, curves from Path2D and Path3D nodes will be visible when running the game from the editor for debugging purposes.

Note: This property is not designed to be changed at run-time. Changing the value of debug_paths_hint while the project is running will not have the desired effect.

---

Node edited_scene_root 

- void set_edited_scene_root(value: Node)
- Node get_edited_scene_root()

The root of the scene currently being edited in the editor. This is usually a direct child of root.

Note: This property does nothing in release builds.

---

bool multiplayer_poll = true 

- void set_multiplayer_poll_enabled(value: bool)
- bool is_multiplayer_poll_enabled()

If true (default value), enables automatic polling of the MultiplayerAPI for this SceneTree during process_frame.

If false, you need to manually call MultiplayerAPI.poll() to process network packets and deliver RPCs. This allows running RPCs in a different loop (e.g. physics, thread, specific time step) and for manual Mutex protection when accessing the MultiplayerAPI from threads.

---

bool paused = false 

- void set_pause(value: bool)
- bool is_paused()

If true, the scene tree is considered paused. This causes the following behavior:

- 2D and 3D physics will be stopped, as well as collision detection and related signals.
- Depending on each node's Node.process_mode, their Node._process(), Node._physics_process() and Node._input() callback methods may not called anymore.

---

bool physics_interpolation = false 

- void set_physics_interpolation_enabled(value: bool)
- bool is_physics_interpolation_enabled()

If true, the renderer will interpolate the transforms of objects (both physics and non-physics) between the last two transforms, so that smooth motion is seen even when physics ticks do not coincide with rendered frames.

The default value of this property is controlled by ProjectSettings.physics/common/physics_interpolation.

Note: Although this is a global setting, finer control of individual branches of the SceneTree is possible using Node.physics_interpolation_mode.

---

bool quit_on_go_back = true 

- void set_quit_on_go_back(value: bool)
- bool is_quit_on_go_back()

If true, the application quits automatically when navigating back (e.g. using the system "Back" button on Android).

To handle 'Go Back' button when this option is disabled, use DisplayServer.WINDOW_EVENT_GO_BACK_REQUEST.

---

Window root 

- Window get_root()

The tree's root Window. This is top-most Node of the scene tree, and is always present. An absolute NodePath always starts from this node. Children of the root node may include the loaded current_scene, as well as any AutoLoad configured in the Project Settings.

Warning: Do not delete this node. This will result in unstable behavior, followed by a crash.

---

## Method Descriptions

void call_group(group: StringName, method: StringName, ...) vararg 

Calls method on each node inside this tree added to the given group. You can pass arguments to method by specifying them at the end of this method call. Nodes that cannot call method (either because the method doesn't exist or the arguments do not match) are ignored. See also set_group() and notify_group().

Note: This method acts immediately on all selected nodes at once, which may cause stuttering in some performance-intensive situations.

Note: In C#, method must be in snake_case when referring to built-in Godot methods. Prefer using the names exposed in the MethodName class to avoid allocating a new StringName on each call.

---

void call_group_flags(flags: int, group: StringName, method: StringName, ...) vararg 

Calls the given method on each node inside this tree added to the given group. Use flags to customize this method's behavior (see GroupCallFlags). Additional arguments for method can be passed at the end of this method. Nodes that cannot call method (either because the method doesn't exist or the arguments do not match) are ignored.

```gdscript
# Calls "hide" to all nodes of the "enemies" group, at the end of the frame and in reverse tree order.
get_tree().call_group_flags(
        SceneTree.GROUP_CALL_DEFERRED | SceneTree.GROUP_CALL_REVERSE,
        "enemies", "hide")
```

Note: In C#, method must be in snake_case when referring to built-in Godot methods. Prefer using the names exposed in the MethodName class to avoid allocating a new StringName on each call.

---

Error change_scene_to_file(path: String) 

Changes the running scene to the one at the given path, after loading it into a PackedScene and creating a new instance.

Returns @GlobalScope.OK on success, @GlobalScope.ERR_CANT_OPEN if the path cannot be loaded into a PackedScene, or @GlobalScope.ERR_CANT_CREATE if that scene cannot be instantiated.

Note: See change_scene_to_node() for details on the order of operations.

---

Error change_scene_to_node(node: Node) 

Changes the running scene to the provided Node. Useful when you want to set up the new scene before changing.

Returns @GlobalScope.OK on success, @GlobalScope.ERR_INVALID_PARAMETER if the node is null, or @GlobalScope.ERR_UNCONFIGURED if the node is already inside the scene tree.

Note: Operations happen in the following order when change_scene_to_node() is called:

1. The current scene node is immediately removed from the tree. From that point, Node.get_tree() called on the current (outgoing) scene will return null. current_scene will be null too, because the new scene is not available yet.
2. At the end of the frame, the formerly current scene, already removed from the tree, will be deleted (freed from memory) and then the new scene node will be added to the tree. Node.get_tree() and current_scene will be back to working as usual.

This ensures that both scenes aren't running at the same time, while still freeing the previous scene in a safe way similar to Node.queue_free().

If you want to reliably access the new scene, await the scene_changed signal.

Warning: After using this method, the SceneTree will take ownership of the node and will free it automatically when changing scene again. Any references you had to that node will become invalid.

---

Error change_scene_to_packed(packed_scene: PackedScene) 

Changes the running scene to a new instance of the given PackedScene (which must be valid).

Returns @GlobalScope.OK on success, @GlobalScope.ERR_CANT_CREATE if the scene cannot be instantiated, or @GlobalScope.ERR_INVALID_PARAMETER if the scene is invalid.

Note: See change_scene_to_node() for details on the order of operations.

---

SceneTreeTimer create_timer(time_sec: float, process_always: bool = true, process_in_physics: bool = false, ignore_time_scale: bool = false) 

Returns a new SceneTreeTimer. After time_sec in seconds have passed, the timer will emit SceneTreeTimer.timeout and will be automatically freed.

If process_always is false, the timer will be paused when setting paused to true.

If process_in_physics is true, the timer will update at the end of the physics frame, instead of the process frame.

If ignore_time_scale is true, the timer will ignore Engine.time_scale and update with the real, elapsed time.

This method is commonly used to create a one-shot delay timer, as in the following example:

```
func some_function():
    print("start")
    await get_tree().create_timer(1.0).timeout
    print("end")
```

```
public async Task SomeFunction()
{
    GD.Print("start");
    await ToSignal(GetTree().CreateTimer(1.0f), SceneTreeTimer.SignalName.Timeout);
    GD.Print("end");
}
```

Note: The timer is always updated after all of the nodes in the tree. A node's Node._process() method would be called before the timer updates (or Node._physics_process() if process_in_physics is set to true).

---

Tween create_tween() 

Creates and returns a new Tween processed in this tree. The Tween will start automatically on the next process frame or physics frame (depending on its TweenProcessMode).

Note: A Tween created using this method is not bound to any Node. It may keep working until there is nothing left to animate. If you want the Tween to be automatically killed when the Node is freed, use Node.create_tween() or Tween.bind_node().

---

Node get_first_node_in_group(group: StringName) 

Returns the first Node found inside the tree, that has been added to the given group, in scene hierarchy order. Returns null if no match is found. See also get_nodes_in_group().

---

int get_frame() const 

Returns how many physics process steps have been processed, since the application started. This is not a measurement of elapsed time. See also physics_frame. For the number of frames rendered, see Engine.get_process_frames().

---

MultiplayerAPI get_multiplayer(for_path: NodePath = NodePath("")) const 

Searches for the MultiplayerAPI configured for the given path, if one does not exist it searches the parent paths until one is found. If the path is empty, or none is found, the default one is returned. See set_multiplayer().

---

int get_node_count() const 

Returns the number of nodes inside this tree.

---

int get_node_count_in_group(group: StringName) const 

Returns the number of nodes assigned to the given group.

---

Array[Node] get_nodes_in_group(group: StringName) 

Returns an Array containing all nodes inside this tree, that have been added to the given group, in scene hierarchy order.

---

Array[Tween] get_processed_tweens() 

Returns an Array of currently existing Tweens in the tree, including paused tweens.

---

bool has_group(name: StringName) const 

Returns true if a node added to the given group name exists in the tree.

---

bool is_accessibility_enabled() const 

Returns true if accessibility features are enabled, and accessibility information updates are actively processed.

---

bool is_accessibility_supported() const 

Returns true if accessibility features are supported by the OS and enabled in project settings.

---

void notify_group(group: StringName, notification: int) 

Calls Object.notification() with the given notification to all nodes inside this tree added to the group. See also Godot notifications and call_group() and set_group().

Note: This method acts immediately on all selected nodes at once, which may cause stuttering in some performance-intensive situations.

---

void notify_group_flags(call_flags: int, group: StringName, notification: int) 

Calls Object.notification() with the given notification to all nodes inside this tree added to the group. Use call_flags to customize this method's behavior (see GroupCallFlags).

---

void queue_delete(obj: Object) 

Queues the given obj to be deleted, calling its Object.free() at the end of the current frame. This method is similar to Node.queue_free().

---

void quit(exit_code: int = 0) 

Quits the application at the end of the current iteration, with the given exit_code.

By convention, an exit code of 0 indicates success, whereas any other exit code indicates an error. For portability reasons, it should be between 0 and 125 (inclusive).

Note: On iOS this method doesn't work. Instead, as recommended by the iOS Human Interface Guidelines [https://developer.apple.com/library/archive/qa/qa1561/_index.html], the user is expected to close apps via the Home button.

---

Error reload_current_scene() 

Reloads the currently active scene, replacing current_scene with a new instance of its original PackedScene.

Returns @GlobalScope.OK on success, @GlobalScope.ERR_UNCONFIGURED if no current_scene is defined, @GlobalScope.ERR_CANT_OPEN if current_scene cannot be loaded into a PackedScene, or @GlobalScope.ERR_CANT_CREATE if the scene cannot be instantiated.

---

void set_group(group: StringName, property: String, value: Variant) 

Sets the given property to value on all nodes inside this tree added to the given group. Nodes that do not have the property are ignored. See also call_group() and notify_group().

Note: This method acts immediately on all selected nodes at once, which may cause stuttering in some performance-intensive situations.

Note: In C#, property must be in snake_case when referring to built-in Godot properties. Prefer using the names exposed in the PropertyName class to avoid allocating a new StringName on each call.

---

void set_group_flags(call_flags: int, group: StringName, property: String, value: Variant) 

Sets the given property to value on all nodes inside this tree added to the given group. Nodes that do not have the property are ignored. Use call_flags to customize this method's behavior (see GroupCallFlags).

Note: In C#, property must be in snake_case when referring to built-in Godot properties. Prefer using the names exposed in the PropertyName class to avoid allocating a new StringName on each call.

---

void set_multiplayer(multiplayer: MultiplayerAPI, root_path: NodePath = NodePath("")) 

Sets a custom MultiplayerAPI with the given root_path (controlling also the relative subpaths), or override the default one if root_path is empty.

Note: No MultiplayerAPI must be configured for the subpath containing root_path, nested custom multiplayers are not allowed. I.e. if one is configured for "/root/Foo" setting one for "/root/Foo/Bar" will cause an error.

Note: set_multiplayer() should be called before the child nodes are ready at the given root_path. If multiplayer nodes like MultiplayerSpawner or MultiplayerSynchronizer are added to the tree before the custom multiplayer API is set, they will not work.

---

void unload_current_scene() 

If a current scene is loaded, calling this method will unload it.
# SceneTreeTimer

Inherits: RefCounted < Object

One-shot timer.

## Description

A one-shot timer managed by the scene tree, which emits timeout on completion. See also SceneTree.create_timer().

As opposed to Timer, it does not require the instantiation of a node. Commonly used to create a one-shot delay timer as in the following example:

```
func some_function():
    print("Timer started.")
    await get_tree().create_timer(1.0).timeout
    print("Timer ended.")
```

```
public async Task SomeFunction()
{
    GD.Print("Timer started.");
    await ToSignal(GetTree().CreateTimer(1.0f), SceneTreeTimer.SignalName.Timeout);
    GD.Print("Timer ended.");
}
```

The timer will be dereferenced after its time elapses. To preserve the timer, you can keep a reference to it. See RefCounted.

Note: The timer is processed after all of the nodes in the current frame, i.e. node's Node._process() method would be called before the timer (or Node._physics_process() if process_in_physics in SceneTree.create_timer() has been set to true).

## Properties

float | time_left

---

## Signals

timeout() 

Emitted when the timer reaches 0.

---

## Property Descriptions

float time_left 

- void set_time_left(value: float)
- float get_time_left()

The time remaining (in seconds).
# ScriptBacktrace

Inherits: RefCounted < Object

A captured backtrace of a specific script language.

## Description

ScriptBacktrace holds an already captured backtrace of a specific script language, such as GDScript or C#, which are captured using Engine.capture_script_backtraces().

See ProjectSettings.debug/settings/gdscript/always_track_call_stacks and ProjectSettings.debug/settings/gdscript/always_track_local_variables for ways of controlling the contents of this class.

## Methods

String | format(indent_all: int = 0, indent_frames: int = 4) const
int | get_frame_count() const
String | get_frame_file(index: int) const
String | get_frame_function(index: int) const
int | get_frame_line(index: int) const
int | get_global_variable_count() const
String | get_global_variable_name(variable_index: int) const
Variant | get_global_variable_value(variable_index: int) const
String | get_language_name() const
int | get_local_variable_count(frame_index: int) const
String | get_local_variable_name(frame_index: int, variable_index: int) const
Variant | get_local_variable_value(frame_index: int, variable_index: int) const
int | get_member_variable_count(frame_index: int) const
String | get_member_variable_name(frame_index: int, variable_index: int) const
Variant | get_member_variable_value(frame_index: int, variable_index: int) const
bool | is_empty() const

---

## Method Descriptions

String format(indent_all: int = 0, indent_frames: int = 4) const 

Converts the backtrace to a String, where the entire string will be indented by indent_all number of spaces, and the individual stack frames will be additionally indented by indent_frames number of spaces.

Note: Calling Object.to_string() on a ScriptBacktrace will produce the same output as calling format() with all parameters left at their default values.

---

int get_frame_count() const 

Returns the number of stack frames in the backtrace.

---

String get_frame_file(index: int) const 

Returns the file name of the call site represented by the stack frame at the specified index.

---

String get_frame_function(index: int) const 

Returns the name of the function called at the stack frame at the specified index.

---

int get_frame_line(index: int) const 

Returns the line number of the call site represented by the stack frame at the specified index.

---

int get_global_variable_count() const 

Returns the number of global variables (e.g. autoload singletons) in the backtrace.

Note: This will be non-zero only if the include_variables parameter was true when capturing the backtrace with Engine.capture_script_backtraces().

---

String get_global_variable_name(variable_index: int) const 

Returns the name of the global variable at the specified index.

---

Variant get_global_variable_value(variable_index: int) const 

Returns the value of the global variable at the specified index.

Warning: With GDScript backtraces, the returned Variant will be the variable's actual value, including any object references. This means that storing the returned Variant will prevent any such object from being deallocated, so it's generally recommended not to do so.

---

String get_language_name() const 

Returns the name of the script language that this backtrace was captured from.

---

int get_local_variable_count(frame_index: int) const 

Returns the number of local variables in the stack frame at the specified index.

Note: This will be non-zero only if the include_variables parameter was true when capturing the backtrace with Engine.capture_script_backtraces().

---

String get_local_variable_name(frame_index: int, variable_index: int) const 

Returns the name of the local variable at the specified variable_index in the stack frame at the specified frame_index.

---

Variant get_local_variable_value(frame_index: int, variable_index: int) const 

Returns the value of the local variable at the specified variable_index in the stack frame at the specified frame_index.

Warning: With GDScript backtraces, the returned Variant will be the variable's actual value, including any object references. This means that storing the returned Variant will prevent any such object from being deallocated, so it's generally recommended not to do so.

---

int get_member_variable_count(frame_index: int) const 

Returns the number of member variables in the stack frame at the specified index.

Note: This will be non-zero only if the include_variables parameter was true when capturing the backtrace with Engine.capture_script_backtraces().

---

String get_member_variable_name(frame_index: int, variable_index: int) const 

Returns the name of the member variable at the specified variable_index in the stack frame at the specified frame_index.

---

Variant get_member_variable_value(frame_index: int, variable_index: int) const 

Returns the value of the member variable at the specified variable_index in the stack frame at the specified frame_index.

Warning: With GDScript backtraces, the returned Variant will be the variable's actual value, including any object references. This means that storing the returned Variant will prevent any such object from being deallocated, so it's generally recommended not to do so.

---

bool is_empty() const 

Returns true if the backtrace has no stack frames.
# ScriptLanguage

Inherits: Object

Inherited By: ScriptLanguageExtension

There is currently no description for this class. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

## Enumerations

enum ScriptNameCasing
ScriptNameCasing SCRIPT_NAME_CASING_AUTO = 0

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

ScriptNameCasing SCRIPT_NAME_CASING_PASCAL_CASE = 1

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

ScriptNameCasing SCRIPT_NAME_CASING_SNAKE_CASE = 2

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

ScriptNameCasing SCRIPT_NAME_CASING_KEBAB_CASE = 3

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

ScriptNameCasing SCRIPT_NAME_CASING_CAMEL_CASE = 4

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!
# ScriptLanguageExtension

Inherits: ScriptLanguage < Object

There is currently no description for this class. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

## Methods

void | _add_global_constant(name: StringName, value: Variant) virtual required
void | _add_named_global_constant(name: StringName, value: Variant) virtual required
String | _auto_indent_code(code: String, from_line: int, to_line: int) virtual required const
bool | _can_inherit_from_file() virtual required const
bool | _can_make_function() virtual required const
Dictionary | _complete_code(code: String, path: String, owner: Object) virtual required const
Object | _create_script() virtual const
Array[Dictionary] | _debug_get_current_stack_info() virtual required
String | _debug_get_error() virtual required const
Dictionary | _debug_get_globals(max_subitems: int, max_depth: int) virtual required
int | _debug_get_stack_level_count() virtual required const
String | _debug_get_stack_level_function(level: int) virtual required const
void* | _debug_get_stack_level_instance(level: int) virtual required
int | _debug_get_stack_level_line(level: int) virtual required const
Dictionary | _debug_get_stack_level_locals(level: int, max_subitems: int, max_depth: int) virtual required
Dictionary | _debug_get_stack_level_members(level: int, max_subitems: int, max_depth: int) virtual required
String | _debug_get_stack_level_source(level: int) virtual required const
String | _debug_parse_stack_level_expression(level: int, expression: String, max_subitems: int, max_depth: int) virtual required
int | _find_function(function: String, code: String) virtual required const
void | _finish() virtual required
void | _frame() virtual required
Array[Dictionary] | _get_built_in_templates(object: StringName) virtual required const
PackedStringArray | _get_comment_delimiters() virtual required const
PackedStringArray | _get_doc_comment_delimiters() virtual const
String | _get_extension() virtual required const
Dictionary | _get_global_class_name(path: String) virtual required const
String | _get_name() virtual required const
Array[Dictionary] | _get_public_annotations() virtual required const
Dictionary | _get_public_constants() virtual required const
Array[Dictionary] | _get_public_functions() virtual required const
PackedStringArray | _get_recognized_extensions() virtual required const
PackedStringArray | _get_reserved_words() virtual required const
PackedStringArray | _get_string_delimiters() virtual required const
String | _get_type() virtual required const
bool | _handles_global_class_type(type: String) virtual required const
bool | _has_named_classes() virtual const
void | _init() virtual required
bool | _is_control_flow_keyword(keyword: String) virtual required const
bool | _is_using_templates() virtual required
Dictionary | _lookup_code(code: String, symbol: String, path: String, owner: Object) virtual required const
String | _make_function(class_name: String, function_name: String, function_args: PackedStringArray) virtual required const
Script | _make_template(template: String, class_name: String, base_class_name: String) virtual required const
Error | _open_in_external_editor(script: Script, line: int, column: int) virtual required
bool | _overrides_external_editor() virtual required
ScriptNameCasing | _preferred_file_name_casing() virtual const
int | _profiling_get_accumulated_data(info_array: ScriptLanguageExtensionProfilingInfo*, info_max: int) virtual required
int | _profiling_get_frame_data(info_array: ScriptLanguageExtensionProfilingInfo*, info_max: int) virtual required
void | _profiling_set_save_native_calls(enable: bool) virtual required
void | _profiling_start() virtual required
void | _profiling_stop() virtual required
void | _reload_all_scripts() virtual required
void | _reload_scripts(scripts: Array, soft_reload: bool) virtual required
void | _reload_tool_script(script: Script, soft_reload: bool) virtual required
void | _remove_named_global_constant(name: StringName) virtual required
bool | _supports_builtin_mode() virtual required const
bool | _supports_documentation() virtual required const
void | _thread_enter() virtual required
void | _thread_exit() virtual required
Dictionary | _validate(script: String, path: String, validate_functions: bool, validate_errors: bool, validate_warnings: bool, validate_safe_lines: bool) virtual required const
String | _validate_path(path: String) virtual required const

---

## Enumerations

enum LookupResultType
LookupResultType LOOKUP_RESULT_SCRIPT_LOCATION = 0

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

LookupResultType LOOKUP_RESULT_CLASS = 1

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

LookupResultType LOOKUP_RESULT_CLASS_CONSTANT = 2

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

LookupResultType LOOKUP_RESULT_CLASS_PROPERTY = 3

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

LookupResultType LOOKUP_RESULT_CLASS_METHOD = 4

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

LookupResultType LOOKUP_RESULT_CLASS_SIGNAL = 5

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

LookupResultType LOOKUP_RESULT_CLASS_ENUM = 6

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

LookupResultType LOOKUP_RESULT_CLASS_TBD_GLOBALSCOPE = 7

Deprecated: This constant may be changed or removed in future versions.

LookupResultType LOOKUP_RESULT_CLASS_ANNOTATION = 8

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

LookupResultType LOOKUP_RESULT_LOCAL_CONSTANT = 9

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

LookupResultType LOOKUP_RESULT_LOCAL_VARIABLE = 10

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

LookupResultType LOOKUP_RESULT_MAX = 11

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

enum CodeCompletionLocation
CodeCompletionLocation LOCATION_LOCAL = 0

The option is local to the location of the code completion query - e.g. a local variable. Subsequent value of location represent options from the outer class, the exact value represent how far they are (in terms of inner classes).

CodeCompletionLocation LOCATION_PARENT_MASK = 256

The option is from the containing class or a parent class, relative to the location of the code completion query. Perform a bitwise OR with the class depth (e.g. 0 for the local class, 1 for the parent, 2 for the grandparent, etc.) to store the depth of an option in the class or a parent class.

CodeCompletionLocation LOCATION_OTHER_USER_CODE = 512

The option is from user code which is not local and not in a derived class (e.g. Autoload Singletons).

CodeCompletionLocation LOCATION_OTHER = 1024

The option is from other engine code, not covered by the other enum constants - e.g. built-in classes.

---

enum CodeCompletionKind
CodeCompletionKind CODE_COMPLETION_KIND_CLASS = 0

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

CodeCompletionKind CODE_COMPLETION_KIND_FUNCTION = 1

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

CodeCompletionKind CODE_COMPLETION_KIND_SIGNAL = 2

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

CodeCompletionKind CODE_COMPLETION_KIND_VARIABLE = 3

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

CodeCompletionKind CODE_COMPLETION_KIND_MEMBER = 4

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

CodeCompletionKind CODE_COMPLETION_KIND_ENUM = 5

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

CodeCompletionKind CODE_COMPLETION_KIND_CONSTANT = 6

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

CodeCompletionKind CODE_COMPLETION_KIND_NODE_PATH = 7

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

CodeCompletionKind CODE_COMPLETION_KIND_FILE_PATH = 8

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

CodeCompletionKind CODE_COMPLETION_KIND_PLAIN_TEXT = 9

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

CodeCompletionKind CODE_COMPLETION_KIND_KEYWORD = 10

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

CodeCompletionKind CODE_COMPLETION_KIND_MAX = 11

There is currently no description for this enum. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

## Method Descriptions

void _add_global_constant(name: StringName, value: Variant) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _add_named_global_constant(name: StringName, value: Variant) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

String _auto_indent_code(code: String, from_line: int, to_line: int) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _can_inherit_from_file() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _can_make_function() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Dictionary _complete_code(code: String, path: String, owner: Object) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Object _create_script() virtual const 

Deprecated: This method is not called by the engine.

---

Array[Dictionary] _debug_get_current_stack_info() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

String _debug_get_error() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Dictionary _debug_get_globals(max_subitems: int, max_depth: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _debug_get_stack_level_count() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

String _debug_get_stack_level_function(level: int) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void* _debug_get_stack_level_instance(level: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _debug_get_stack_level_line(level: int) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Dictionary _debug_get_stack_level_locals(level: int, max_subitems: int, max_depth: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Dictionary _debug_get_stack_level_members(level: int, max_subitems: int, max_depth: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

String _debug_get_stack_level_source(level: int) virtual required const 

Returns the source associated with a given debug stack position.

---

String _debug_parse_stack_level_expression(level: int, expression: String, max_subitems: int, max_depth: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _find_function(function: String, code: String) virtual required const 

Returns the line where the function is defined in the code, or -1 if the function is not present.

---

void _finish() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _frame() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Array[Dictionary] _get_built_in_templates(object: StringName) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

PackedStringArray _get_comment_delimiters() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

PackedStringArray _get_doc_comment_delimiters() virtual const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

String _get_extension() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Dictionary _get_global_class_name(path: String) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

String _get_name() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Array[Dictionary] _get_public_annotations() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Dictionary _get_public_constants() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Array[Dictionary] _get_public_functions() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

PackedStringArray _get_recognized_extensions() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

PackedStringArray _get_reserved_words() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

PackedStringArray _get_string_delimiters() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

String _get_type() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _handles_global_class_type(type: String) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _has_named_classes() virtual const 

Deprecated: This method is not called by the engine.

---

void _init() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _is_control_flow_keyword(keyword: String) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _is_using_templates() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Dictionary _lookup_code(code: String, symbol: String, path: String, owner: Object) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

String _make_function(class_name: String, function_name: String, function_args: PackedStringArray) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Script _make_template(template: String, class_name: String, base_class_name: String) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Error _open_in_external_editor(script: Script, line: int, column: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _overrides_external_editor() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

ScriptNameCasing _preferred_file_name_casing() virtual const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _profiling_get_accumulated_data(info_array: ScriptLanguageExtensionProfilingInfo*, info_max: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

int _profiling_get_frame_data(info_array: ScriptLanguageExtensionProfilingInfo*, info_max: int) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _profiling_set_save_native_calls(enable: bool) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _profiling_start() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _profiling_stop() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _reload_all_scripts() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _reload_scripts(scripts: Array, soft_reload: bool) virtual required 

Reloads all scripts from disk and the specifics of how that happens is ScriptLanguageExtension specific.

---

void _reload_tool_script(script: Script, soft_reload: bool) virtual required 

Reloads the given script from disk and the specifics of how that happens is ScriptLanguageExtension specific.

---

void _remove_named_global_constant(name: StringName) virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _supports_builtin_mode() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _supports_documentation() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _thread_enter() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

void _thread_exit() virtual required 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Dictionary _validate(script: String, path: String, validate_functions: bool, validate_errors: bool, validate_warnings: bool, validate_safe_lines: bool) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

String _validate_path(path: String) virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!
# Semaphore

Inherits: RefCounted < Object

A synchronization mechanism used to control access to a shared resource by Threads.

## Description

A synchronization semaphore that can be used to synchronize multiple Threads. Initialized to zero on creation. For a binary version, see Mutex.

Warning: Semaphores must be used carefully to avoid deadlocks.

Warning: To guarantee that the operating system is able to perform proper cleanup (no crashes, no deadlocks), these conditions must be met:

- When a Semaphore's reference count reaches zero and it is therefore destroyed, no threads must be waiting on it.
- When a Thread's reference count reaches zero and it is therefore destroyed, it must not be waiting on any semaphore.

## Tutorials

- Using multiple threads
- Thread-safe APIs

## Methods

void | post(count: int = 1)
bool | try_wait()
void | wait()

---

## Method Descriptions

void post(count: int = 1) 

Lowers the Semaphore, allowing one thread in, or more if count is specified.

---

bool try_wait() 

Like wait(), but won't block, so if the value is zero, fails immediately and returns false. If non-zero, it returns true to report success.

---

void wait() 

Waits for the Semaphore, if its value is zero, blocks until non-zero.
# ShaderIncludeDB

Inherits: Object

Internal database of built in shader include files.

## Description

This object contains shader fragments from Godot's internal shaders. These can be used when access to internal uniform buffers and/or internal functions is required for instance when composing compositor effects or compute shaders. Only fragments for the current rendering device are loaded.

## Methods

String | get_built_in_include_file(filename: String) static
bool | has_built_in_include_file(filename: String) static
PackedStringArray | list_built_in_include_files() static

---

## Method Descriptions

String get_built_in_include_file(filename: String) static 

Returns the code for the built-in shader fragment. You can also access this in your shader code through #include "filename".

---

bool has_built_in_include_file(filename: String) static 

Returns true if an include file with this name exists.

---

PackedStringArray list_built_in_include_files() static 

Returns a list of built-in include files that are currently registered.
# SkinReference

Inherits: RefCounted < Object

A reference-counted holder object for a skeleton RID used in the RenderingServer.

## Description

An internal object containing a mapping from a Skin used within the context of a particular MeshInstance3D to refer to the skeleton's RID in the RenderingServer.

See also MeshInstance3D.get_skin_reference() and RenderingServer.instance_attach_skeleton().

Note that despite the similar naming, the skeleton RID used in the RenderingServer does not have a direct one-to-one correspondence to a Skeleton3D node.

In particular, a Skeleton3D node with no MeshInstance3D children may be unknown to the RenderingServer.

On the other hand, a Skeleton3D with multiple MeshInstance3D nodes which each have different MeshInstance3D.skin objects may have multiple SkinReference instances (and hence, multiple skeleton RIDs).

## Methods

RID | get_skeleton() const
Skin | get_skin() const

---

## Method Descriptions

RID get_skeleton() const 

Returns the RID owned by this SkinReference, as returned by RenderingServer.skeleton_create().

---

Skin get_skin() const 

Returns the Skin connected to this SkinReference. In the case of MeshInstance3D with no MeshInstance3D.skin assigned, this will reference an internal default Skin owned by that MeshInstance3D.

Note that a single Skin may have more than one SkinReference in the case that it is shared by meshes across multiple Skeleton3D nodes.
# SocketServer

Inherits: RefCounted < Object

Inherited By: TCPServer, UDSServer

An abstract class for servers based on sockets.

## Description

A socket server.

## Methods

bool | is_connection_available() const
bool | is_listening() const
void | stop()
StreamPeerSocket | take_socket_connection()

---

## Method Descriptions

bool is_connection_available() const 

Returns true if a connection is available for taking.

---

bool is_listening() const 

Returns true if the server is currently listening for connections.

---

void stop() 

Stops listening.

---

StreamPeerSocket take_socket_connection() 

If a connection is available, returns a StreamPeerSocket with the connection.
# StreamPeer

Inherits: RefCounted < Object

Inherited By: StreamPeerBuffer, StreamPeerExtension, StreamPeerGZIP, StreamPeerSocket, StreamPeerTLS

Abstract base class for interacting with streams.

## Description

StreamPeer is an abstract base class mostly used for stream-based protocols (such as TCP). It provides an API for sending and receiving data through streams as raw data or strings.

Note: When exporting to Android, make sure to enable the INTERNET permission in the Android export preset before exporting the project or using one-click deploy. Otherwise, network communication of any kind will be blocked by Android.

## Properties

bool | big_endian | false

## Methods

int | get_8()
int | get_16()
int | get_32()
int | get_64()
int | get_available_bytes() const
Array | get_data(bytes: int)
float | get_double()
float | get_float()
float | get_half()
Array | get_partial_data(bytes: int)
String | get_string(bytes: int = -1)
int | get_u8()
int | get_u16()
int | get_u32()
int | get_u64()
String | get_utf8_string(bytes: int = -1)
Variant | get_var(allow_objects: bool = false)
void | put_8(value: int)
void | put_16(value: int)
void | put_32(value: int)
void | put_64(value: int)
Error | put_data(data: PackedByteArray)
void | put_double(value: float)
void | put_float(value: float)
void | put_half(value: float)
Array | put_partial_data(data: PackedByteArray)
void | put_string(value: String)
void | put_u8(value: int)
void | put_u16(value: int)
void | put_u32(value: int)
void | put_u64(value: int)
void | put_utf8_string(value: String)
void | put_var(value: Variant, full_objects: bool = false)

---

## Property Descriptions

bool big_endian = false 

- void set_big_endian(value: bool)
- bool is_big_endian_enabled()

If true, this StreamPeer will using big-endian format for encoding and decoding.

---

## Method Descriptions

int get_8() 

Gets a signed byte from the stream.

---

int get_16() 

Gets a signed 16-bit value from the stream.

---

int get_32() 

Gets a signed 32-bit value from the stream.

---

int get_64() 

Gets a signed 64-bit value from the stream.

---

int get_available_bytes() const 

Returns the number of bytes this StreamPeer has available.

---

Array get_data(bytes: int) 

Returns a chunk data with the received bytes, as an Array containing two elements: an Error constant and a PackedByteArray. bytes is the number of bytes to be received. If not enough bytes are available, the function will block until the desired amount is received.

---

float get_double() 

Gets a double-precision float from the stream.

---

float get_float() 

Gets a single-precision float from the stream.

---

float get_half() 

Gets a half-precision float from the stream.

---

Array get_partial_data(bytes: int) 

Returns a chunk data with the received bytes, as an Array containing two elements: an Error constant and a PackedByteArray. bytes is the number of bytes to be received. If not enough bytes are available, the function will return how many were actually received.

---

String get_string(bytes: int = -1) 

Gets an ASCII string with byte-length bytes from the stream. If bytes is negative (default) the length will be read from the stream using the reverse process of put_string().

---

int get_u8() 

Gets an unsigned byte from the stream.

---

int get_u16() 

Gets an unsigned 16-bit value from the stream.

---

int get_u32() 

Gets an unsigned 32-bit value from the stream.

---

int get_u64() 

Gets an unsigned 64-bit value from the stream.

---

String get_utf8_string(bytes: int = -1) 

Gets a UTF-8 string with byte-length bytes from the stream (this decodes the string sent as UTF-8). If bytes is negative (default) the length will be read from the stream using the reverse process of put_utf8_string().

---

Variant get_var(allow_objects: bool = false) 

Gets a Variant from the stream. If allow_objects is true, decoding objects is allowed.

Internally, this uses the same decoding mechanism as the @GlobalScope.bytes_to_var() method.

Warning: Deserialized objects can contain code which gets executed. Do not use this option if the serialized object comes from untrusted sources to avoid potential security threats such as remote code execution.

---

void put_8(value: int) 

Puts a signed byte into the stream.

---

void put_16(value: int) 

Puts a signed 16-bit value into the stream.

---

void put_32(value: int) 

Puts a signed 32-bit value into the stream.

---

void put_64(value: int) 

Puts a signed 64-bit value into the stream.

---

Error put_data(data: PackedByteArray) 

Sends a chunk of data through the connection, blocking if necessary until the data is done sending. This function returns an Error code.

---

void put_double(value: float) 

Puts a double-precision float into the stream.

---

void put_float(value: float) 

Puts a single-precision float into the stream.

---

void put_half(value: float) 

Puts a half-precision float into the stream.

---

Array put_partial_data(data: PackedByteArray) 

Sends a chunk of data through the connection. If all the data could not be sent at once, only part of it will. This function returns two values, an Error code and an integer, describing how much data was actually sent.

---

void put_string(value: String) 

Puts a zero-terminated ASCII string into the stream prepended by a 32-bit unsigned integer representing its size.

Note: To put an ASCII string without prepending its size, you can use put_data():

```
put_data("Hello world".to_ascii_buffer())
```

```
PutData("Hello World".ToAsciiBuffer());
```

---

void put_u8(value: int) 

Puts an unsigned byte into the stream.

---

void put_u16(value: int) 

Puts an unsigned 16-bit value into the stream.

---

void put_u32(value: int) 

Puts an unsigned 32-bit value into the stream.

---

void put_u64(value: int) 

Puts an unsigned 64-bit value into the stream.

---

void put_utf8_string(value: String) 

Puts a zero-terminated UTF-8 string into the stream prepended by a 32 bits unsigned integer representing its size.

Note: To put a UTF-8 string without prepending its size, you can use put_data():

```
put_data("Hello world".to_utf8_buffer())
```

```
PutData("Hello World".ToUtf8Buffer());
```

---

void put_var(value: Variant, full_objects: bool = false) 

Puts a Variant into the stream. If full_objects is true encoding objects is allowed (and can potentially include code).

Internally, this uses the same encoding mechanism as the @GlobalScope.var_to_bytes() method.
# StreamPeerBuffer

Inherits: StreamPeer < RefCounted < Object

A stream peer used to handle binary data streams.

## Description

A data buffer stream peer that uses a byte array as the stream. This object can be used to handle binary data from network sessions. To handle binary data stored in files, FileAccess can be used directly.

A StreamPeerBuffer object keeps an internal cursor which is the offset in bytes to the start of the buffer. Get and put operations are performed at the cursor position and will move the cursor accordingly.

## Properties

PackedByteArray | data_array | PackedByteArray()

## Methods

void | clear()
StreamPeerBuffer | duplicate() const
int | get_position() const
int | get_size() const
void | resize(size: int)
void | seek(position: int)

---

## Property Descriptions

PackedByteArray data_array = PackedByteArray() 

- void set_data_array(value: PackedByteArray)
- PackedByteArray get_data_array()

The underlying data buffer. Setting this value resets the cursor.

Note: The returned array is copied and any changes to it will not update the original property value. See PackedByteArray for more details.

---

## Method Descriptions

void clear() 

Clears the data_array and resets the cursor.

---

StreamPeerBuffer duplicate() const 

Returns a new StreamPeerBuffer with the same data_array content.

---

int get_position() const 

Returns the current cursor position.

---

int get_size() const 

Returns the size of data_array.

---

void resize(size: int) 

Resizes the data_array. This doesn't update the cursor.

---

void seek(position: int) 

Moves the cursor to the specified position. position must be a valid index of data_array.
# StreamPeerExtension

Inherits: StreamPeer < RefCounted < Object

There is currently no description for this class. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

## Methods

int | _get_available_bytes() virtual required const
Error | _get_data(r_buffer: uint8_t*, r_bytes: int, r_received: int32_t*) virtual
Error | _get_partial_data(r_buffer: uint8_t*, r_bytes: int, r_received: int32_t*) virtual
Error | _put_data(data: const uint8_t*, bytes: int, r_sent: int32_t*) virtual
Error | _put_partial_data(data: const uint8_t*, bytes: int, r_sent: int32_t*) virtual

---

## Method Descriptions

int _get_available_bytes() virtual required const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Error _get_data(r_buffer: uint8_t*, r_bytes: int, r_received: int32_t*) virtual 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Error _get_partial_data(r_buffer: uint8_t*, r_bytes: int, r_received: int32_t*) virtual 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Error _put_data(data: const uint8_t*, bytes: int, r_sent: int32_t*) virtual 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

Error _put_partial_data(data: const uint8_t*, bytes: int, r_sent: int32_t*) virtual 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!
# StreamPeerGZIP

Experimental: This class may be changed or removed in future versions.

Inherits: StreamPeer < RefCounted < Object

A stream peer that handles GZIP and deflate compression/decompression.

## Description

This class allows to compress or decompress data using GZIP/deflate in a streaming fashion. This is particularly useful when compressing or decompressing files that have to be sent through the network without needing to allocate them all in memory.

After starting the stream via start_compression() (or start_decompression()), calling StreamPeer.put_partial_data() on this stream will compress (or decompress) the data, writing it to the internal buffer. Calling StreamPeer.get_available_bytes() will return the pending bytes in the internal buffer, and StreamPeer.get_partial_data() will retrieve the compressed (or decompressed) bytes from it. When the stream is over, you must call finish() to ensure the internal buffer is properly flushed (make sure to call StreamPeer.get_available_bytes() on last time to check if more data needs to be read after that).

## Methods

void | clear()
Error | finish()
Error | start_compression(use_deflate: bool = false, buffer_size: int = 65535)
Error | start_decompression(use_deflate: bool = false, buffer_size: int = 65535)

---

## Method Descriptions

void clear() 

Clears this stream, resetting the internal state.

---

Error finish() 

Finalizes the stream, compressing any buffered chunk left.

You must call it only when you are compressing.

---

Error start_compression(use_deflate: bool = false, buffer_size: int = 65535) 

Start the stream in compression mode with the given buffer_size, if use_deflate is true uses deflate instead of GZIP.

---

Error start_decompression(use_deflate: bool = false, buffer_size: int = 65535) 

Start the stream in decompression mode with the given buffer_size, if use_deflate is true uses deflate instead of GZIP.
# StreamPeerSocket

Inherits: StreamPeer < RefCounted < Object

Inherited By: StreamPeerTCP, StreamPeerUDS

Abstract base class for interacting with socket streams.

## Description

StreamPeerSocket is an abstract base class that defines common behavior for socket-based streams.

## Methods

void | disconnect_from_host()
Status | get_status() const
Error | poll()

---

## Enumerations

enum Status
Status STATUS_NONE = 0

The initial status of the StreamPeerSocket. This is also the status after disconnecting.

Status STATUS_CONNECTING = 1

A status representing a StreamPeerSocket that is connecting to a host.

Status STATUS_CONNECTED = 2

A status representing a StreamPeerSocket that is connected to a host.

Status STATUS_ERROR = 3

A status representing a StreamPeerSocket in error state.

---

## Method Descriptions

void disconnect_from_host() 

Disconnects from host.

---

Status get_status() const 

Returns the status of the connection.

---

Error poll() 

Polls the socket, updating its state. See get_status().
# StreamPeerTCP

Inherits: StreamPeerSocket < StreamPeer < RefCounted < Object

A stream peer that handles TCP connections.

## Description

A stream peer that handles TCP connections. This object can be used to connect to TCP servers, or also is returned by a TCP server.

Note: When exporting to Android, make sure to enable the INTERNET permission in the Android export preset before exporting the project or using one-click deploy. Otherwise, network communication of any kind will be blocked by Android.

## Methods

Error | bind(port: int, host: String = "*")
Error | connect_to_host(host: String, port: int)
String | get_connected_host() const
int | get_connected_port() const
int | get_local_port() const
void | set_no_delay(enabled: bool)

---

## Method Descriptions

Error bind(port: int, host: String = "*") 

Opens the TCP socket, and binds it to the specified local address.

This method is generally not needed, and only used to force the subsequent call to connect_to_host() to use the specified host and port as source address. This can be desired in some NAT punchthrough techniques, or when forcing the source network interface.

---

Error connect_to_host(host: String, port: int) 

Connects to the specified host:port pair. A hostname will be resolved if valid. Returns @GlobalScope.OK on success.

---

String get_connected_host() const 

Returns the IP of this peer.

---

int get_connected_port() const 

Returns the port of this peer.

---

int get_local_port() const 

Returns the local port to which this peer is bound.

---

void set_no_delay(enabled: bool) 

If enabled is true, packets will be sent immediately. If enabled is false (the default), packet transfers will be delayed and combined using Nagle's algorithm [https://en.wikipedia.org/wiki/Nagle%27s_algorithm].

Note: It's recommended to leave this disabled for applications that send large packets or need to transfer a lot of data, as enabling this can decrease the total available bandwidth.
# StreamPeerTLS

Inherits: StreamPeer < RefCounted < Object

A stream peer that handles TLS connections.

## Description

A stream peer that handles TLS connections. This object can be used to connect to a TLS server or accept a single TLS client connection.

Note: When exporting to Android, make sure to enable the INTERNET permission in the Android export preset before exporting the project or using one-click deploy. Otherwise, network communication of any kind will be blocked by Android.

## Tutorials

- TLS certificates

## Methods

Error | accept_stream(stream: StreamPeer, server_options: TLSOptions)
Error | connect_to_stream(stream: StreamPeer, common_name: String, client_options: TLSOptions = null)
void | disconnect_from_stream()
Status | get_status() const
StreamPeer | get_stream() const
void | poll()

---

## Enumerations

enum Status
Status STATUS_DISCONNECTED = 0

A status representing a StreamPeerTLS that is disconnected.

Status STATUS_HANDSHAKING = 1

A status representing a StreamPeerTLS during handshaking.

Status STATUS_CONNECTED = 2

A status representing a StreamPeerTLS that is connected to a host.

Status STATUS_ERROR = 3

A status representing a StreamPeerTLS in error state.

Status STATUS_ERROR_HOSTNAME_MISMATCH = 4

An error status that shows a mismatch in the TLS certificate domain presented by the host and the domain requested for validation.

---

## Method Descriptions

Error accept_stream(stream: StreamPeer, server_options: TLSOptions) 

Accepts a peer connection as a server using the given server_options. See TLSOptions.server().

---

Error connect_to_stream(stream: StreamPeer, common_name: String, client_options: TLSOptions = null) 

Connects to a peer using an underlying StreamPeer stream and verifying the remote certificate is correctly signed for the given common_name. You can pass the optional client_options parameter to customize the trusted certification authorities, or disable the common name verification. See TLSOptions.client() and TLSOptions.client_unsafe().

---

void disconnect_from_stream() 

Disconnects from host.

---

Status get_status() const 

Returns the status of the connection.

---

StreamPeer get_stream() const 

Returns the underlying StreamPeer connection, used in accept_stream() or connect_to_stream().

---

void poll() 

Poll the connection to check for incoming bytes. Call this right before StreamPeer.get_available_bytes() for it to work properly.
# StreamPeerUDS

Inherits: StreamPeerSocket < StreamPeer < RefCounted < Object

A stream peer that handles UNIX Domain Socket (UDS) connections.

## Description

A stream peer that handles UNIX Domain Socket (UDS) connections. This object can be used to connect to UDS servers, or also is returned by a UDS server. Unix Domain Sockets provide inter-process communication on the same machine using the filesystem namespace.

Note: UNIX Domain Sockets are only available on UNIX-like systems (Linux, macOS, etc.) and are not supported on Windows.

## Methods

Error | bind(path: String)
Error | connect_to_host(path: String)
String | get_connected_path() const

---

## Method Descriptions

Error bind(path: String) 

Opens the UDS socket, and binds it to the specified socket path.

This method is generally not needed, and only used to force the subsequent call to connect_to_host() to use the specified path as the source address.

---

Error connect_to_host(path: String) 

Connects to the specified UNIX Domain Socket path. Returns @GlobalScope.OK on success.

---

String get_connected_path() const 

Returns the socket path of this peer.
# SubtweenTweener

Inherits: Tweener < RefCounted < Object

Runs a Tween nested within another Tween.

## Description

SubtweenTweener is used to execute a Tween as one step in a sequence defined by another Tween. See Tween.tween_subtween() for more usage information.

Note: Tween.tween_subtween() is the only correct way to create SubtweenTweener. Any SubtweenTweener created manually will not function correctly.

## Methods

SubtweenTweener | set_delay(delay: float)

---

## Method Descriptions

SubtweenTweener set_delay(delay: float) 

Sets the time in seconds after which the SubtweenTweener will start running the subtween. By default there's no delay.
# SurfaceTool

Inherits: RefCounted < Object

Helper tool to create geometry.

## Description

The SurfaceTool is used to construct a Mesh by specifying vertex attributes individually. It can be used to construct a Mesh from a script. All properties except indices need to be added before calling add_vertex(). For example, to add vertex colors and UVs:

```
var st = SurfaceTool.new()
st.begin(Mesh.PRIMITIVE_TRIANGLES)
st.set_color(Color(1, 0, 0))
st.set_uv(Vector2(0, 0))
st.add_vertex(Vector3(0, 0, 0))
```

```
var st = new SurfaceTool();
st.Begin(Mesh.PrimitiveType.Triangles);
st.SetColor(new Color(1, 0, 0));
st.SetUV(new Vector2(0, 0));
st.AddVertex(new Vector3(0, 0, 0));
```

The above SurfaceTool now contains one vertex of a triangle which has a UV coordinate and a specified Color. If another vertex were added without calling set_uv() or set_color(), then the last values would be used.

Vertex attributes must be passed before calling add_vertex(). Failure to do so will result in an error when committing the vertex information to a mesh.

Additionally, the attributes used before the first vertex is added determine the format of the mesh. For example, if you only add UVs to the first vertex, you cannot add color to any of the subsequent vertices.

See also ArrayMesh, ImmediateMesh and MeshDataTool for procedural geometry generation.

Note: Godot uses clockwise winding order [https://learnopengl.com/Advanced-OpenGL/Face-culling] for front faces of triangle primitive modes.

## Tutorials

- Using the SurfaceTool
- 3D Voxel Demo [https://godotengine.org/asset-library/asset/2755]

## Methods

void | add_index(index: int)
void | add_triangle_fan(vertices: PackedVector3Array, uvs: PackedVector2Array = PackedVector2Array(), colors: PackedColorArray = PackedColorArray(), uv2s: PackedVector2Array = PackedVector2Array(), normals: PackedVector3Array = PackedVector3Array(), tangents: Array[Plane] = [])
void | add_vertex(vertex: Vector3)
void | append_from(existing: Mesh, surface: int, transform: Transform3D)
void | begin(primitive: PrimitiveType)
void | clear()
ArrayMesh | commit(existing: ArrayMesh = null, flags: int = 0)
Array | commit_to_arrays()
void | create_from(existing: Mesh, surface: int)
void | create_from_arrays(arrays: Array, primitive_type: PrimitiveType = 3)
void | create_from_blend_shape(existing: Mesh, surface: int, blend_shape: String)
void | deindex()
PackedInt32Array | generate_lod(nd_threshold: float, target_index_count: int = 3)
void | generate_normals(flip: bool = false)
void | generate_tangents()
AABB | get_aabb() const
CustomFormat | get_custom_format(channel_index: int) const
PrimitiveType | get_primitive_type() const
SkinWeightCount | get_skin_weight_count() const
void | index()
void | optimize_indices_for_cache()
void | set_bones(bones: PackedInt32Array)
void | set_color(color: Color)
void | set_custom(channel_index: int, custom_color: Color)
void | set_custom_format(channel_index: int, format: CustomFormat)
void | set_material(material: Material)
void | set_normal(normal: Vector3)
void | set_skin_weight_count(count: SkinWeightCount)
void | set_smooth_group(index: int)
void | set_tangent(tangent: Plane)
void | set_uv(uv: Vector2)
void | set_uv2(uv2: Vector2)
void | set_weights(weights: PackedFloat32Array)

---

## Enumerations

enum CustomFormat
CustomFormat CUSTOM_RGBA8_UNORM = 0

Limits range of data passed to set_custom() to unsigned normalized 0 to 1 stored in 8 bits per channel. See Mesh.ARRAY_CUSTOM_RGBA8_UNORM.

CustomFormat CUSTOM_RGBA8_SNORM = 1

Limits range of data passed to set_custom() to signed normalized -1 to 1 stored in 8 bits per channel. See Mesh.ARRAY_CUSTOM_RGBA8_SNORM.

CustomFormat CUSTOM_RG_HALF = 2

Stores data passed to set_custom() as half precision floats, and uses only red and green color channels. See Mesh.ARRAY_CUSTOM_RG_HALF.

CustomFormat CUSTOM_RGBA_HALF = 3

Stores data passed to set_custom() as half precision floats and uses all color channels. See Mesh.ARRAY_CUSTOM_RGBA_HALF.

CustomFormat CUSTOM_R_FLOAT = 4

Stores data passed to set_custom() as full precision floats, and uses only red color channel. See Mesh.ARRAY_CUSTOM_R_FLOAT.

CustomFormat CUSTOM_RG_FLOAT = 5

Stores data passed to set_custom() as full precision floats, and uses only red and green color channels. See Mesh.ARRAY_CUSTOM_RG_FLOAT.

CustomFormat CUSTOM_RGB_FLOAT = 6

Stores data passed to set_custom() as full precision floats, and uses only red, green and blue color channels. See Mesh.ARRAY_CUSTOM_RGB_FLOAT.

CustomFormat CUSTOM_RGBA_FLOAT = 7

Stores data passed to set_custom() as full precision floats, and uses all color channels. See Mesh.ARRAY_CUSTOM_RGBA_FLOAT.

CustomFormat CUSTOM_MAX = 8

Used to indicate a disabled custom channel.

---

enum SkinWeightCount
SkinWeightCount SKIN_4_WEIGHTS = 0

Each individual vertex can be influenced by only 4 bone weights.

SkinWeightCount SKIN_8_WEIGHTS = 1

Each individual vertex can be influenced by up to 8 bone weights.

---

## Method Descriptions

void add_index(index: int) 

Adds a vertex to index array if you are using indexed vertices. Does not need to be called before adding vertices.

---

void add_triangle_fan(vertices: PackedVector3Array, uvs: PackedVector2Array = PackedVector2Array(), colors: PackedColorArray = PackedColorArray(), uv2s: PackedVector2Array = PackedVector2Array(), normals: PackedVector3Array = PackedVector3Array(), tangents: Array[Plane] = []) 

Inserts a triangle fan made of array data into Mesh being constructed.

Requires the primitive type be set to Mesh.PRIMITIVE_TRIANGLES.

---

void add_vertex(vertex: Vector3) 

Specifies the position of current vertex. Should be called after specifying other vertex properties (e.g. Color, UV).

---

void append_from(existing: Mesh, surface: int, transform: Transform3D) 

Append vertices from a given Mesh surface onto the current vertex array with specified Transform3D.

---

void begin(primitive: PrimitiveType) 

Called before adding any vertices. Takes the primitive type as an argument (e.g. Mesh.PRIMITIVE_TRIANGLES).

---

void clear() 

Clear all information passed into the surface tool so far.

---

ArrayMesh commit(existing: ArrayMesh = null, flags: int = 0) 

Returns a constructed ArrayMesh from current information passed in. If an existing ArrayMesh is passed in as an argument, will add an extra surface to the existing ArrayMesh.

The flags argument can be the bitwise OR of Mesh.ARRAY_FLAG_USE_DYNAMIC_UPDATE, Mesh.ARRAY_FLAG_USE_8_BONE_WEIGHTS, or Mesh.ARRAY_FLAG_USES_EMPTY_VERTEX_ARRAY.

---

Array commit_to_arrays() 

Commits the data to the same format used by ArrayMesh.add_surface_from_arrays(), ImporterMesh.add_surface(), and create_from_arrays(). This way you can further process the mesh data using the ArrayMesh or ImporterMesh APIs.

---

void create_from(existing: Mesh, surface: int) 

Creates a vertex array from an existing Mesh.

---

void create_from_arrays(arrays: Array, primitive_type: PrimitiveType = 3) 

Creates this SurfaceTool from existing vertex arrays such as returned by commit_to_arrays(), Mesh.surface_get_arrays(), Mesh.surface_get_blend_shape_arrays(), ImporterMesh.get_surface_arrays(), and ImporterMesh.get_surface_blend_shape_arrays(). primitive_type controls the type of mesh data, defaulting to Mesh.PRIMITIVE_TRIANGLES.

---

void create_from_blend_shape(existing: Mesh, surface: int, blend_shape: String) 

Creates a vertex array from the specified blend shape of an existing Mesh. This can be used to extract a specific pose from a blend shape.

---

void deindex() 

Removes the index array by expanding the vertex array.

---

PackedInt32Array generate_lod(nd_threshold: float, target_index_count: int = 3) 

Deprecated: This method is unused internally, as it does not preserve normals or UVs. Consider using ImporterMesh.generate_lods() instead.

Generates an LOD for a given nd_threshold in linear units (square root of quadric error metric), using at most target_index_count indices.

---

void generate_normals(flip: bool = false) 

Generates normals from vertices so you do not have to do it manually. If flip is true, the resulting normals will be inverted. generate_normals() should be called after generating geometry and before committing the mesh using commit() or commit_to_arrays(). For correct display of normal-mapped surfaces, you will also have to generate tangents using generate_tangents().

Note: generate_normals() only works if the primitive type is set to Mesh.PRIMITIVE_TRIANGLES.

Note: generate_normals() takes smooth groups into account. To generate smooth normals, set the smooth group to a value greater than or equal to 0 using set_smooth_group() or leave the smooth group at the default of 0. To generate flat normals, set the smooth group to -1 using set_smooth_group() prior to adding vertices.

---

void generate_tangents() 

Generates a tangent vector for each vertex. Requires that each vertex already has UVs and normals set (see generate_normals()).

---

AABB get_aabb() const 

Returns the axis-aligned bounding box of the vertex positions.

---

CustomFormat get_custom_format(channel_index: int) const 

Returns the format for custom channel_index (currently up to 4). Returns CUSTOM_MAX if this custom channel is unused.

---

PrimitiveType get_primitive_type() const 

Returns the type of mesh geometry, such as Mesh.PRIMITIVE_TRIANGLES.

---

SkinWeightCount get_skin_weight_count() const 

By default, returns SKIN_4_WEIGHTS to indicate only 4 bone influences per vertex are used.

Returns SKIN_8_WEIGHTS if up to 8 influences are used.

Note: This function returns an enum, not the exact number of weights.

---

void index() 

Shrinks the vertex array by creating an index array. This can improve performance by avoiding vertex reuse.

---

void optimize_indices_for_cache() 

Optimizes triangle sorting for performance. Requires that get_primitive_type() is Mesh.PRIMITIVE_TRIANGLES.

---

void set_bones(bones: PackedInt32Array) 

Specifies an array of bones to use for the next vertex. bones must contain 4 integers.

---

void set_color(color: Color) 

Specifies a Color to use for the next vertex. If every vertex needs to have this information set and you fail to submit it for the first vertex, this information may not be used at all.

Note: The material must have BaseMaterial3D.vertex_color_use_as_albedo enabled for the vertex color to be visible.

---

void set_custom(channel_index: int, custom_color: Color) 

Sets the custom value on this vertex for channel_index.

set_custom_format() must be called first for this channel_index. Formats which are not RGBA will ignore other color channels.

---

void set_custom_format(channel_index: int, format: CustomFormat) 

Sets the color format for this custom channel_index. Use CUSTOM_MAX to disable.

Must be invoked after begin() and should be set before commit() or commit_to_arrays().

---

void set_material(material: Material) 

Sets Material to be used by the Mesh you are constructing.

---

void set_normal(normal: Vector3) 

Specifies a normal to use for the next vertex. If every vertex needs to have this information set and you fail to submit it for the first vertex, this information may not be used at all.

---

void set_skin_weight_count(count: SkinWeightCount) 

Set to SKIN_8_WEIGHTS to indicate that up to 8 bone influences per vertex may be used.

By default, only 4 bone influences are used (SKIN_4_WEIGHTS).

Note: This function takes an enum, not the exact number of weights.

---

void set_smooth_group(index: int) 

Specifies the smooth group to use for the next vertex. If this is never called, all vertices will have the default smooth group of 0 and will be smoothed with adjacent vertices of the same group. To produce a mesh with flat normals, set the smooth group to -1.

Note: This function actually takes a uint32_t, so C# users should use uint32.MaxValue instead of -1 to produce a mesh with flat normals.

---

void set_tangent(tangent: Plane) 

Specifies a tangent to use for the next vertex. If every vertex needs to have this information set and you fail to submit it for the first vertex, this information may not be used at all.

Note: Even though tangent is a Plane, it does not directly represent the tangent plane. Its Plane.x, Plane.y, and Plane.z represent the tangent vector and Plane.d should be either -1 or 1. See also Mesh.ARRAY_TANGENT.

---

void set_uv(uv: Vector2) 

Specifies a set of UV coordinates to use for the next vertex. If every vertex needs to have this information set and you fail to submit it for the first vertex, this information may not be used at all.

---

void set_uv2(uv2: Vector2) 

Specifies an optional second set of UV coordinates to use for the next vertex. If every vertex needs to have this information set and you fail to submit it for the first vertex, this information may not be used at all.

---

void set_weights(weights: PackedFloat32Array) 

Specifies weight values to use for the next vertex. weights must contain 4 values. If every vertex needs to have this information set and you fail to submit it for the first vertex, this information may not be used at all.
# TCPServer

Inherits: SocketServer < RefCounted < Object

A TCP server.

## Description

A TCP server. Listens to connections on a port and returns a StreamPeerTCP when it gets an incoming connection.

Note: When exporting to Android, make sure to enable the INTERNET permission in the Android export preset before exporting the project or using one-click deploy. Otherwise, network communication of any kind will be blocked by Android.

## Methods

int | get_local_port() const
Error | listen(port: int, bind_address: String = "*")
StreamPeerTCP | take_connection()

---

## Method Descriptions

int get_local_port() const 

Returns the local port this server is listening to.

---

Error listen(port: int, bind_address: String = "*") 

Listen on the port binding to bind_address.

If bind_address is set as "*" (default), the server will listen on all available addresses (both IPv4 and IPv6).

If bind_address is set as "0.0.0.0" (for IPv4) or "::" (for IPv6), the server will listen on all available addresses matching that IP type.

If bind_address is set to any valid address (e.g. "192.168.1.101", "::1", etc.), the server will only listen on the interface with that address (or fail if no interface with the given address exists).

---

StreamPeerTCP take_connection() 

If a connection is available, returns a StreamPeerTCP with the connection.
# TextLine

Inherits: RefCounted < Object

Holds a line of text.

## Description

Abstraction over TextServer for handling a single line of text.

## Properties

HorizontalAlignment | alignment | 0
Direction | direction | 0
String | ellipsis_char | "…"
BitField[JustificationFlag] | flags | 3
Orientation | orientation | 0
bool | preserve_control | false
bool | preserve_invalid | true
OverrunBehavior | text_overrun_behavior | 3
float | width | -1.0

## Methods

bool | add_object(key: Variant, size: Vector2, inline_align: InlineAlignment = 5, length: int = 1, baseline: float = 0.0)
bool | add_string(text: String, font: Font, font_size: int, language: String = "", meta: Variant = null)
void | clear()
void | draw(canvas: RID, pos: Vector2, color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const
void | draw_outline(canvas: RID, pos: Vector2, outline_size: int = 1, color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const
TextLine | duplicate() const
Direction | get_inferred_direction() const
float | get_line_ascent() const
float | get_line_descent() const
float | get_line_underline_position() const
float | get_line_underline_thickness() const
float | get_line_width() const
Rect2 | get_object_rect(key: Variant) const
Array | get_objects() const
RID | get_rid() const
Vector2 | get_size() const
bool | has_object(key: Variant) const
int | hit_test(coords: float) const
bool | resize_object(key: Variant, size: Vector2, inline_align: InlineAlignment = 5, baseline: float = 0.0)
void | set_bidi_override(override: Array)
void | tab_align(tab_stops: PackedFloat32Array)

---

## Property Descriptions

HorizontalAlignment alignment = 0 

- void set_horizontal_alignment(value: HorizontalAlignment)
- HorizontalAlignment get_horizontal_alignment()

Sets text alignment within the line as if the line was horizontal.

---

Direction direction = 0 

- void set_direction(value: Direction)
- Direction get_direction()

Text writing direction.

---

String ellipsis_char = "…" 

- void set_ellipsis_char(value: String)
- String get_ellipsis_char()

Ellipsis character used for text clipping.

---

BitField[JustificationFlag] flags = 3 

- void set_flags(value: BitField[JustificationFlag])
- BitField[JustificationFlag] get_flags()

Line alignment rules. For more info see TextServer.

---

Orientation orientation = 0 

- void set_orientation(value: Orientation)
- Orientation get_orientation()

Text orientation.

---

bool preserve_control = false 

- void set_preserve_control(value: bool)
- bool get_preserve_control()

If set to true text will display control characters.

---

bool preserve_invalid = true 

- void set_preserve_invalid(value: bool)
- bool get_preserve_invalid()

If set to true text will display invalid characters.

---

OverrunBehavior text_overrun_behavior = 3 

- void set_text_overrun_behavior(value: OverrunBehavior)
- OverrunBehavior get_text_overrun_behavior()

The clipping behavior when the text exceeds the text line's set width.

---

float width = -1.0 

- void set_width(value: float)
- float get_width()

Text line width.

---

## Method Descriptions

bool add_object(key: Variant, size: Vector2, inline_align: InlineAlignment = 5, length: int = 1, baseline: float = 0.0) 

Adds inline object to the text buffer, key must be unique. In the text, object is represented as length object replacement characters.

---

bool add_string(text: String, font: Font, font_size: int, language: String = "", meta: Variant = null) 

Adds text span and font to draw it.

---

void clear() 

Clears text line (removes text and inline objects).

---

void draw(canvas: RID, pos: Vector2, color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const 

Draw text into a canvas item at a given position, with color. pos specifies the top left corner of the bounding box. If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

---

void draw_outline(canvas: RID, pos: Vector2, outline_size: int = 1, color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const 

Draw text into a canvas item at a given position, with color. pos specifies the top left corner of the bounding box. If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

---

TextLine duplicate() const 

Duplicates this TextLine.

---

Direction get_inferred_direction() const 

Returns the text writing direction inferred by the BiDi algorithm.

---

float get_line_ascent() const 

Returns the text ascent (number of pixels above the baseline for horizontal layout or to the left of baseline for vertical).

---

float get_line_descent() const 

Returns the text descent (number of pixels below the baseline for horizontal layout or to the right of baseline for vertical).

---

float get_line_underline_position() const 

Returns pixel offset of the underline below the baseline.

---

float get_line_underline_thickness() const 

Returns thickness of the underline.

---

float get_line_width() const 

Returns width (for horizontal layout) or height (for vertical) of the text.

---

Rect2 get_object_rect(key: Variant) const 

Returns bounding rectangle of the inline object.

---

Array get_objects() const 

Returns array of inline objects.

---

RID get_rid() const 

Returns TextServer buffer RID.

---

Vector2 get_size() const 

Returns size of the bounding box of the text.

---

bool has_object(key: Variant) const 

Returns true if an object with key is embedded in this line.

---

int hit_test(coords: float) const 

Returns caret character offset at the specified pixel offset at the baseline. This function always returns a valid position.

---

bool resize_object(key: Variant, size: Vector2, inline_align: InlineAlignment = 5, baseline: float = 0.0) 

Sets new size and alignment of embedded object.

---

void set_bidi_override(override: Array) 

Overrides BiDi for the structured text.

Override ranges should cover full source text without overlaps. BiDi algorithm will be used on each range separately.

---

void tab_align(tab_stops: PackedFloat32Array) 

Aligns text to the given tab-stops.
# TextParagraph

Inherits: RefCounted < Object

Holds a paragraph of text.

## Description

Abstraction over TextServer for handling a single paragraph of text.

## Properties

HorizontalAlignment | alignment | 0
BitField[LineBreakFlag] | break_flags | 3
String | custom_punctuation | ""
Direction | direction | 0
String | ellipsis_char | "…"
BitField[JustificationFlag] | justification_flags | 163
float | line_spacing | 0.0
int | max_lines_visible | -1
Orientation | orientation | 0
bool | preserve_control | false
bool | preserve_invalid | true
OverrunBehavior | text_overrun_behavior | 0
float | width | -1.0

## Methods

bool | add_object(key: Variant, size: Vector2, inline_align: InlineAlignment = 5, length: int = 1, baseline: float = 0.0)
bool | add_string(text: String, font: Font, font_size: int, language: String = "", meta: Variant = null)
void | clear()
void | clear_dropcap()
void | draw(canvas: RID, pos: Vector2, color: Color = Color(1, 1, 1, 1), dc_color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const
void | draw_dropcap(canvas: RID, pos: Vector2, color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const
void | draw_dropcap_outline(canvas: RID, pos: Vector2, outline_size: int = 1, color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const
void | draw_line(canvas: RID, pos: Vector2, line: int, color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const
void | draw_line_outline(canvas: RID, pos: Vector2, line: int, outline_size: int = 1, color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const
void | draw_outline(canvas: RID, pos: Vector2, outline_size: int = 1, color: Color = Color(1, 1, 1, 1), dc_color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const
TextParagraph | duplicate() const
int | get_dropcap_lines() const
RID | get_dropcap_rid() const
Vector2 | get_dropcap_size() const
Direction | get_inferred_direction() const
float | get_line_ascent(line: int) const
int | get_line_count() const
float | get_line_descent(line: int) const
Rect2 | get_line_object_rect(line: int, key: Variant) const
Array | get_line_objects(line: int) const
Vector2i | get_line_range(line: int) const
RID | get_line_rid(line: int) const
Vector2 | get_line_size(line: int) const
float | get_line_underline_position(line: int) const
float | get_line_underline_thickness(line: int) const
float | get_line_width(line: int) const
Vector2 | get_non_wrapped_size() const
Vector2i | get_range() const
RID | get_rid() const
Vector2 | get_size() const
bool | has_object(key: Variant) const
int | hit_test(coords: Vector2) const
bool | resize_object(key: Variant, size: Vector2, inline_align: InlineAlignment = 5, baseline: float = 0.0)
void | set_bidi_override(override: Array)
bool | set_dropcap(text: String, font: Font, font_size: int, dropcap_margins: Rect2 = Rect2(0, 0, 0, 0), language: String = "")
void | tab_align(tab_stops: PackedFloat32Array)

---

## Property Descriptions

HorizontalAlignment alignment = 0 

- void set_alignment(value: HorizontalAlignment)
- HorizontalAlignment get_alignment()

Paragraph horizontal alignment.

---

BitField[LineBreakFlag] break_flags = 3 

- void set_break_flags(value: BitField[LineBreakFlag])
- BitField[LineBreakFlag] get_break_flags()

Line breaking rules. For more info see TextServer.

---

String custom_punctuation = "" 

- void set_custom_punctuation(value: String)
- String get_custom_punctuation()

Custom punctuation character list, used for word breaking. If set to empty string, server defaults are used.

---

Direction direction = 0 

- void set_direction(value: Direction)
- Direction get_direction()

Text writing direction.

---

String ellipsis_char = "…" 

- void set_ellipsis_char(value: String)
- String get_ellipsis_char()

Ellipsis character used for text clipping.

---

BitField[JustificationFlag] justification_flags = 163 

- void set_justification_flags(value: BitField[JustificationFlag])
- BitField[JustificationFlag] get_justification_flags()

Line fill alignment rules.

---

float line_spacing = 0.0 

- void set_line_spacing(value: float)
- float get_line_spacing()

Additional vertical spacing between lines (in pixels), spacing is added to line descent. This value can be negative.

---

int max_lines_visible = -1 

- void set_max_lines_visible(value: int)
- int get_max_lines_visible()

Limits the lines of text shown.

---

Orientation orientation = 0 

- void set_orientation(value: Orientation)
- Orientation get_orientation()

Text orientation.

---

bool preserve_control = false 

- void set_preserve_control(value: bool)
- bool get_preserve_control()

If set to true text will display control characters.

---

bool preserve_invalid = true 

- void set_preserve_invalid(value: bool)
- bool get_preserve_invalid()

If set to true text will display invalid characters.

---

OverrunBehavior text_overrun_behavior = 0 

- void set_text_overrun_behavior(value: OverrunBehavior)
- OverrunBehavior get_text_overrun_behavior()

The clipping behavior when the text exceeds the paragraph's set width.

---

float width = -1.0 

- void set_width(value: float)
- float get_width()

Paragraph width.

---

## Method Descriptions

bool add_object(key: Variant, size: Vector2, inline_align: InlineAlignment = 5, length: int = 1, baseline: float = 0.0) 

Adds inline object to the text buffer, key must be unique. In the text, object is represented as length object replacement characters.

---

bool add_string(text: String, font: Font, font_size: int, language: String = "", meta: Variant = null) 

Adds text span and font to draw it.

---

void clear() 

Clears text paragraph (removes text and inline objects).

---

void clear_dropcap() 

Removes dropcap.

---

void draw(canvas: RID, pos: Vector2, color: Color = Color(1, 1, 1, 1), dc_color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const 

Draw all lines of the text and drop cap into a canvas item at a given position, with color. pos specifies the top left corner of the bounding box. If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

---

void draw_dropcap(canvas: RID, pos: Vector2, color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const 

Draw drop cap into a canvas item at a given position, with color. pos specifies the top left corner of the bounding box. If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

---

void draw_dropcap_outline(canvas: RID, pos: Vector2, outline_size: int = 1, color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const 

Draw drop cap outline into a canvas item at a given position, with color. pos specifies the top left corner of the bounding box. If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

---

void draw_line(canvas: RID, pos: Vector2, line: int, color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const 

Draw single line of text into a canvas item at a given position, with color. pos specifies the top left corner of the bounding box. If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

---

void draw_line_outline(canvas: RID, pos: Vector2, line: int, outline_size: int = 1, color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const 

Draw outline of the single line of text into a canvas item at a given position, with color. pos specifies the top left corner of the bounding box. If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

---

void draw_outline(canvas: RID, pos: Vector2, outline_size: int = 1, color: Color = Color(1, 1, 1, 1), dc_color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const 

Draw outlines of all lines of the text and drop cap into a canvas item at a given position, with color. pos specifies the top left corner of the bounding box. If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

---

TextParagraph duplicate() const 

Duplicates this TextParagraph.

---

int get_dropcap_lines() const 

Returns number of lines used by dropcap.

---

RID get_dropcap_rid() const 

Returns drop cap text buffer RID.

---

Vector2 get_dropcap_size() const 

Returns drop cap bounding box size.

---

Direction get_inferred_direction() const 

Returns the text writing direction inferred by the BiDi algorithm.

---

float get_line_ascent(line: int) const 

Returns the text line ascent (number of pixels above the baseline for horizontal layout or to the left of baseline for vertical).

---

int get_line_count() const 

Returns number of lines in the paragraph.

---

float get_line_descent(line: int) const 

Returns the text line descent (number of pixels below the baseline for horizontal layout or to the right of baseline for vertical).

---

Rect2 get_line_object_rect(line: int, key: Variant) const 

Returns bounding rectangle of the inline object.

---

Array get_line_objects(line: int) const 

Returns array of inline objects in the line.

---

Vector2i get_line_range(line: int) const 

Returns character range of the line.

---

RID get_line_rid(line: int) const 

Returns TextServer line buffer RID.

---

Vector2 get_line_size(line: int) const 

Returns size of the bounding box of the line of text. Returned size is rounded up.

---

float get_line_underline_position(line: int) const 

Returns pixel offset of the underline below the baseline.

---

float get_line_underline_thickness(line: int) const 

Returns thickness of the underline.

---

float get_line_width(line: int) const 

Returns width (for horizontal layout) or height (for vertical) of the line of text.

---

Vector2 get_non_wrapped_size() const 

Returns the size of the bounding box of the paragraph, without line breaks.

---

Vector2i get_range() const 

Returns the character range of the paragraph.

---

RID get_rid() const 

Returns TextServer full string buffer RID.

---

Vector2 get_size() const 

Returns the size of the bounding box of the paragraph.

---

bool has_object(key: Variant) const 

Returns true if an object with key is embedded in this shaped text buffer.

---

int hit_test(coords: Vector2) const 

Returns caret character offset at the specified coordinates. This function always returns a valid position.

---

bool resize_object(key: Variant, size: Vector2, inline_align: InlineAlignment = 5, baseline: float = 0.0) 

Sets new size and alignment of embedded object.

---

void set_bidi_override(override: Array) 

Overrides BiDi for the structured text.

Override ranges should cover full source text without overlaps. BiDi algorithm will be used on each range separately.

---

bool set_dropcap(text: String, font: Font, font_size: int, dropcap_margins: Rect2 = Rect2(0, 0, 0, 0), language: String = "") 

Sets drop cap, overrides previously set drop cap. Drop cap (dropped capital) is a decorative element at the beginning of a paragraph that is larger than the rest of the text.

---

void tab_align(tab_stops: PackedFloat32Array) 

Aligns paragraph to the given tab-stops.
# TextServer

Inherits: RefCounted < Object

Inherited By: TextServerExtension

A server interface for font management and text rendering.

## Description

TextServer is the API backend for managing fonts and rendering text.

Note: This is a low-level API, consider using TextLine, TextParagraph, and Font classes instead.

This is an abstract class, so to get the currently active TextServer instance, use the following code:

```
var ts = TextServerManager.get_primary_interface()
```

```
var ts = TextServerManager.GetPrimaryInterface();
```

## Methods

RID | create_font()
RID | create_font_linked_variation(font_rid: RID)
RID | create_shaped_text(direction: Direction = 0, orientation: Orientation = 0)
void | draw_hex_code_box(canvas: RID, size: int, pos: Vector2, index: int, color: Color) const
void | font_clear_glyphs(font_rid: RID, size: Vector2i)
void | font_clear_kerning_map(font_rid: RID, size: int)
void | font_clear_size_cache(font_rid: RID)
void | font_clear_system_fallback_cache()
void | font_clear_textures(font_rid: RID, size: Vector2i)
void | font_draw_glyph(font_rid: RID, canvas: RID, size: int, pos: Vector2, index: int, color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const
void | font_draw_glyph_outline(font_rid: RID, canvas: RID, size: int, outline_size: int, pos: Vector2, index: int, color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const
FontAntialiasing | font_get_antialiasing(font_rid: RID) const
float | font_get_ascent(font_rid: RID, size: int) const
float | font_get_baseline_offset(font_rid: RID) const
int | font_get_char_from_glyph_index(font_rid: RID, size: int, glyph_index: int) const
float | font_get_descent(font_rid: RID, size: int) const
bool | font_get_disable_embedded_bitmaps(font_rid: RID) const
float | font_get_embolden(font_rid: RID) const
int | font_get_face_count(font_rid: RID) const
int | font_get_face_index(font_rid: RID) const
int | font_get_fixed_size(font_rid: RID) const
FixedSizeScaleMode | font_get_fixed_size_scale_mode(font_rid: RID) const
bool | font_get_generate_mipmaps(font_rid: RID) const
float | font_get_global_oversampling() const
Vector2 | font_get_glyph_advance(font_rid: RID, size: int, glyph: int) const
Dictionary | font_get_glyph_contours(font: RID, size: int, index: int) const
int | font_get_glyph_index(font_rid: RID, size: int, char: int, variation_selector: int) const
PackedInt32Array | font_get_glyph_list(font_rid: RID, size: Vector2i) const
Vector2 | font_get_glyph_offset(font_rid: RID, size: Vector2i, glyph: int) const
Vector2 | font_get_glyph_size(font_rid: RID, size: Vector2i, glyph: int) const
int | font_get_glyph_texture_idx(font_rid: RID, size: Vector2i, glyph: int) const
RID | font_get_glyph_texture_rid(font_rid: RID, size: Vector2i, glyph: int) const
Vector2 | font_get_glyph_texture_size(font_rid: RID, size: Vector2i, glyph: int) const
Rect2 | font_get_glyph_uv_rect(font_rid: RID, size: Vector2i, glyph: int) const
Hinting | font_get_hinting(font_rid: RID) const
bool | font_get_keep_rounding_remainders(font_rid: RID) const
Vector2 | font_get_kerning(font_rid: RID, size: int, glyph_pair: Vector2i) const
Array[Vector2i] | font_get_kerning_list(font_rid: RID, size: int) const
bool | font_get_language_support_override(font_rid: RID, language: String)
PackedStringArray | font_get_language_support_overrides(font_rid: RID)
int | font_get_msdf_pixel_range(font_rid: RID) const
int | font_get_msdf_size(font_rid: RID) const
String | font_get_name(font_rid: RID) const
Dictionary | font_get_opentype_feature_overrides(font_rid: RID) const
Dictionary | font_get_ot_name_strings(font_rid: RID) const
float | font_get_oversampling(font_rid: RID) const
PackedColorArray | font_get_palette_colors(font_rid: RID, index: int) const
int | font_get_palette_count(font_rid: RID) const
PackedColorArray | font_get_palette_custom_colors(font_rid: RID) const
String | font_get_palette_name(font_rid: RID, index: int) const
float | font_get_scale(font_rid: RID, size: int) const
bool | font_get_script_support_override(font_rid: RID, script: String)
PackedStringArray | font_get_script_support_overrides(font_rid: RID)
Array[Dictionary] | font_get_size_cache_info(font_rid: RID) const
Array[Vector2i] | font_get_size_cache_list(font_rid: RID) const
int | font_get_spacing(font_rid: RID, spacing: SpacingType) const
int | font_get_stretch(font_rid: RID) const
BitField[FontStyle] | font_get_style(font_rid: RID) const
String | font_get_style_name(font_rid: RID) const
SubpixelPositioning | font_get_subpixel_positioning(font_rid: RID) const
String | font_get_supported_chars(font_rid: RID) const
PackedInt32Array | font_get_supported_glyphs(font_rid: RID) const
int | font_get_texture_count(font_rid: RID, size: Vector2i) const
Image | font_get_texture_image(font_rid: RID, size: Vector2i, texture_index: int) const
PackedInt32Array | font_get_texture_offsets(font_rid: RID, size: Vector2i, texture_index: int) const
Transform2D | font_get_transform(font_rid: RID) const
float | font_get_underline_position(font_rid: RID, size: int) const
float | font_get_underline_thickness(font_rid: RID, size: int) const
int | font_get_used_palette(font_rid: RID) const
Dictionary | font_get_variation_coordinates(font_rid: RID) const
int | font_get_weight(font_rid: RID) const
bool | font_has_char(font_rid: RID, char: int) const
bool | font_is_allow_system_fallback(font_rid: RID) const
bool | font_is_force_autohinter(font_rid: RID) const
bool | font_is_language_supported(font_rid: RID, language: String) const
bool | font_is_modulate_color_glyphs(font_rid: RID) const
bool | font_is_multichannel_signed_distance_field(font_rid: RID) const
bool | font_is_script_supported(font_rid: RID, script: String) const
void | font_remove_glyph(font_rid: RID, size: Vector2i, glyph: int)
void | font_remove_kerning(font_rid: RID, size: int, glyph_pair: Vector2i)
void | font_remove_language_support_override(font_rid: RID, language: String)
void | font_remove_script_support_override(font_rid: RID, script: String)
void | font_remove_size_cache(font_rid: RID, size: Vector2i)
void | font_remove_texture(font_rid: RID, size: Vector2i, texture_index: int)
void | font_render_glyph(font_rid: RID, size: Vector2i, index: int)
void | font_render_range(font_rid: RID, size: Vector2i, start: int, end: int)
void | font_set_allow_system_fallback(font_rid: RID, allow_system_fallback: bool)
void | font_set_antialiasing(font_rid: RID, antialiasing: FontAntialiasing)
void | font_set_ascent(font_rid: RID, size: int, ascent: float)
void | font_set_baseline_offset(font_rid: RID, baseline_offset: float)
void | font_set_data(font_rid: RID, data: PackedByteArray)
void | font_set_descent(font_rid: RID, size: int, descent: float)
void | font_set_disable_embedded_bitmaps(font_rid: RID, disable_embedded_bitmaps: bool)
void | font_set_embolden(font_rid: RID, strength: float)
void | font_set_face_index(font_rid: RID, face_index: int)
void | font_set_fixed_size(font_rid: RID, fixed_size: int)
void | font_set_fixed_size_scale_mode(font_rid: RID, fixed_size_scale_mode: FixedSizeScaleMode)
void | font_set_force_autohinter(font_rid: RID, force_autohinter: bool)
void | font_set_generate_mipmaps(font_rid: RID, generate_mipmaps: bool)
void | font_set_global_oversampling(oversampling: float)
void | font_set_glyph_advance(font_rid: RID, size: int, glyph: int, advance: Vector2)
void | font_set_glyph_offset(font_rid: RID, size: Vector2i, glyph: int, offset: Vector2)
void | font_set_glyph_size(font_rid: RID, size: Vector2i, glyph: int, gl_size: Vector2)
void | font_set_glyph_texture_idx(font_rid: RID, size: Vector2i, glyph: int, texture_idx: int)
void | font_set_glyph_uv_rect(font_rid: RID, size: Vector2i, glyph: int, uv_rect: Rect2)
void | font_set_hinting(font_rid: RID, hinting: Hinting)
void | font_set_keep_rounding_remainders(font_rid: RID, keep_rounding_remainders: bool)
void | font_set_kerning(font_rid: RID, size: int, glyph_pair: Vector2i, kerning: Vector2)
void | font_set_language_support_override(font_rid: RID, language: String, supported: bool)
void | font_set_modulate_color_glyphs(font_rid: RID, modulate: bool)
void | font_set_msdf_pixel_range(font_rid: RID, msdf_pixel_range: int)
void | font_set_msdf_size(font_rid: RID, msdf_size: int)
void | font_set_multichannel_signed_distance_field(font_rid: RID, msdf: bool)
void | font_set_name(font_rid: RID, name: String)
void | font_set_opentype_feature_overrides(font_rid: RID, overrides: Dictionary)
void | font_set_oversampling(font_rid: RID, oversampling: float)
void | font_set_palette_custom_colors(font_rid: RID, colors: PackedColorArray)
void | font_set_scale(font_rid: RID, size: int, scale: float)
void | font_set_script_support_override(font_rid: RID, script: String, supported: bool)
void | font_set_spacing(font_rid: RID, spacing: SpacingType, value: int)
void | font_set_stretch(font_rid: RID, weight: int)
void | font_set_style(font_rid: RID, style: BitField[FontStyle])
void | font_set_style_name(font_rid: RID, name: String)
void | font_set_subpixel_positioning(font_rid: RID, subpixel_positioning: SubpixelPositioning)
void | font_set_texture_image(font_rid: RID, size: Vector2i, texture_index: int, image: Image)
void | font_set_texture_offsets(font_rid: RID, size: Vector2i, texture_index: int, offset: PackedInt32Array)
void | font_set_transform(font_rid: RID, transform: Transform2D)
void | font_set_underline_position(font_rid: RID, size: int, underline_position: float)
void | font_set_underline_thickness(font_rid: RID, size: int, underline_thickness: float)
void | font_set_used_palette(font_rid: RID, index: int)
void | font_set_variation_coordinates(font_rid: RID, variation_coordinates: Dictionary)
void | font_set_weight(font_rid: RID, weight: int)
Dictionary | font_supported_feature_list(font_rid: RID) const
Dictionary | font_supported_variation_list(font_rid: RID) const
String | format_number(number: String, language: String = "") const
void | free_rid(rid: RID)
int | get_features() const
Vector2 | get_hex_code_box_size(size: int, index: int) const
String | get_name() const
PackedByteArray | get_support_data() const
String | get_support_data_filename() const
String | get_support_data_info() const
bool | has(rid: RID)
bool | has_feature(feature: Feature) const
int | is_confusable(string: String, dict: PackedStringArray) const
bool | is_locale_right_to_left(locale: String) const
bool | is_locale_using_support_data(locale: String) const
bool | is_valid_identifier(string: String) const
bool | is_valid_letter(unicode: int) const
bool | load_support_data(filename: String)
int | name_to_tag(name: String) const
String | parse_number(number: String, language: String = "") const
Array[Vector3i] | parse_structured_text(parser_type: StructuredTextParser, args: Array, text: String) const
String | percent_sign(language: String = "") const
bool | save_support_data(filename: String) const
int | shaped_get_run_count(shaped: RID) const
Direction | shaped_get_run_direction(shaped: RID, index: int) const
RID | shaped_get_run_font_rid(shaped: RID, index: int) const
int | shaped_get_run_font_size(shaped: RID, index: int) const
Vector2i | shaped_get_run_glyph_range(shaped: RID, index: int) const
String | shaped_get_run_language(shaped: RID, index: int) const
Variant | shaped_get_run_object(shaped: RID, index: int) const
Vector2i | shaped_get_run_range(shaped: RID, index: int) const
String | shaped_get_run_text(shaped: RID, index: int) const
int | shaped_get_span_count(shaped: RID) const
Variant | shaped_get_span_embedded_object(shaped: RID, index: int) const
Variant | shaped_get_span_meta(shaped: RID, index: int) const
Variant | shaped_get_span_object(shaped: RID, index: int) const
String | shaped_get_span_text(shaped: RID, index: int) const
String | shaped_get_text(shaped: RID) const
void | shaped_set_span_update_font(shaped: RID, index: int, fonts: Array[RID], size: int, opentype_features: Dictionary = {})
bool | shaped_text_add_object(shaped: RID, key: Variant, size: Vector2, inline_align: InlineAlignment = 5, length: int = 1, baseline: float = 0.0)
bool | shaped_text_add_string(shaped: RID, text: String, fonts: Array[RID], size: int, opentype_features: Dictionary = {}, language: String = "", meta: Variant = null)
void | shaped_text_clear(rid: RID)
int | shaped_text_closest_character_pos(shaped: RID, pos: int) const
void | shaped_text_draw(shaped: RID, canvas: RID, pos: Vector2, clip_l: float = -1, clip_r: float = -1, color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const
void | shaped_text_draw_outline(shaped: RID, canvas: RID, pos: Vector2, clip_l: float = -1, clip_r: float = -1, outline_size: int = 1, color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const
RID | shaped_text_duplicate(rid: RID)
float | shaped_text_fit_to_width(shaped: RID, width: float, justification_flags: BitField[JustificationFlag] = 3)
float | shaped_text_get_ascent(shaped: RID) const
Dictionary | shaped_text_get_carets(shaped: RID, position: int) const
PackedInt32Array | shaped_text_get_character_breaks(shaped: RID) const
int | shaped_text_get_custom_ellipsis(shaped: RID) const
String | shaped_text_get_custom_punctuation(shaped: RID) const
float | shaped_text_get_descent(shaped: RID) const
Direction | shaped_text_get_direction(shaped: RID) const
Direction | shaped_text_get_dominant_direction_in_range(shaped: RID, start: int, end: int) const
int | shaped_text_get_ellipsis_glyph_count(shaped: RID) const
Array[Dictionary] | shaped_text_get_ellipsis_glyphs(shaped: RID) const
int | shaped_text_get_ellipsis_pos(shaped: RID) const
int | shaped_text_get_glyph_count(shaped: RID) const
Array[Dictionary] | shaped_text_get_glyphs(shaped: RID) const
Vector2 | shaped_text_get_grapheme_bounds(shaped: RID, pos: int) const
Direction | shaped_text_get_inferred_direction(shaped: RID) const
PackedInt32Array | shaped_text_get_line_breaks(shaped: RID, width: float, start: int = 0, break_flags: BitField[LineBreakFlag] = 3) const
PackedInt32Array | shaped_text_get_line_breaks_adv(shaped: RID, width: PackedFloat32Array, start: int = 0, once: bool = true, break_flags: BitField[LineBreakFlag] = 3) const
int | shaped_text_get_object_glyph(shaped: RID, key: Variant) const
Vector2i | shaped_text_get_object_range(shaped: RID, key: Variant) const
Rect2 | shaped_text_get_object_rect(shaped: RID, key: Variant) const
Array | shaped_text_get_objects(shaped: RID) const
Orientation | shaped_text_get_orientation(shaped: RID) const
RID | shaped_text_get_parent(shaped: RID) const
bool | shaped_text_get_preserve_control(shaped: RID) const
bool | shaped_text_get_preserve_invalid(shaped: RID) const
Vector2i | shaped_text_get_range(shaped: RID) const
PackedVector2Array | shaped_text_get_selection(shaped: RID, start: int, end: int) const
Vector2 | shaped_text_get_size(shaped: RID) const
int | shaped_text_get_spacing(shaped: RID, spacing: SpacingType) const
int | shaped_text_get_trim_pos(shaped: RID) const
float | shaped_text_get_underline_position(shaped: RID) const
float | shaped_text_get_underline_thickness(shaped: RID) const
float | shaped_text_get_width(shaped: RID) const
PackedInt32Array | shaped_text_get_word_breaks(shaped: RID, grapheme_flags: BitField[GraphemeFlag] = 264, skip_grapheme_flags: BitField[GraphemeFlag] = 4) const
bool | shaped_text_has_object(shaped: RID, key: Variant) const
bool | shaped_text_has_visible_chars(shaped: RID) const
int | shaped_text_hit_test_grapheme(shaped: RID, coords: float) const
int | shaped_text_hit_test_position(shaped: RID, coords: float) const
bool | shaped_text_is_ready(shaped: RID) const
int | shaped_text_next_character_pos(shaped: RID, pos: int) const
int | shaped_text_next_grapheme_pos(shaped: RID, pos: int) const
void | shaped_text_overrun_trim_to_width(shaped: RID, width: float = 0, overrun_trim_flags: BitField[TextOverrunFlag] = 0)
int | shaped_text_prev_character_pos(shaped: RID, pos: int) const
int | shaped_text_prev_grapheme_pos(shaped: RID, pos: int) const
bool | shaped_text_resize_object(shaped: RID, key: Variant, size: Vector2, inline_align: InlineAlignment = 5, baseline: float = 0.0)
void | shaped_text_set_bidi_override(shaped: RID, override: Array)
void | shaped_text_set_custom_ellipsis(shaped: RID, char: int)
void | shaped_text_set_custom_punctuation(shaped: RID, punct: String)
void | shaped_text_set_direction(shaped: RID, direction: Direction = 0)
void | shaped_text_set_orientation(shaped: RID, orientation: Orientation = 0)
void | shaped_text_set_preserve_control(shaped: RID, enabled: bool)
void | shaped_text_set_preserve_invalid(shaped: RID, enabled: bool)
void | shaped_text_set_spacing(shaped: RID, spacing: SpacingType, value: int)
bool | shaped_text_shape(shaped: RID)
Array[Dictionary] | shaped_text_sort_logical(shaped: RID)
RID | shaped_text_substr(shaped: RID, start: int, length: int) const
float | shaped_text_tab_align(shaped: RID, tab_stops: PackedFloat32Array)
bool | spoof_check(string: String) const
PackedInt32Array | string_get_character_breaks(string: String, language: String = "") const
PackedInt32Array | string_get_word_breaks(string: String, language: String = "", chars_per_line: int = 0) const
String | string_to_lower(string: String, language: String = "") const
String | string_to_title(string: String, language: String = "") const
String | string_to_upper(string: String, language: String = "") const
String | strip_diacritics(string: String) const
String | tag_to_name(tag: int) const

---

## Enumerations

enum FontAntialiasing
FontAntialiasing FONT_ANTIALIASING_NONE = 0

Font glyphs are rasterized as 1-bit bitmaps.

FontAntialiasing FONT_ANTIALIASING_GRAY = 1

Font glyphs are rasterized as 8-bit grayscale anti-aliased bitmaps.

FontAntialiasing FONT_ANTIALIASING_LCD = 2

Font glyphs are rasterized for LCD screens.

LCD subpixel layout is determined by the value of the ProjectSettings.gui/theme/lcd_subpixel_layout setting.

LCD subpixel anti-aliasing mode is suitable only for rendering horizontal, unscaled text in 2D.

---

enum FontLCDSubpixelLayout
FontLCDSubpixelLayout FONT_LCD_SUBPIXEL_LAYOUT_NONE = 0

Unknown or unsupported subpixel layout, LCD subpixel antialiasing is disabled.

FontLCDSubpixelLayout FONT_LCD_SUBPIXEL_LAYOUT_HRGB = 1

Horizontal RGB subpixel layout.

FontLCDSubpixelLayout FONT_LCD_SUBPIXEL_LAYOUT_HBGR = 2

Horizontal BGR subpixel layout.

FontLCDSubpixelLayout FONT_LCD_SUBPIXEL_LAYOUT_VRGB = 3

Vertical RGB subpixel layout.

FontLCDSubpixelLayout FONT_LCD_SUBPIXEL_LAYOUT_VBGR = 4

Vertical BGR subpixel layout.

FontLCDSubpixelLayout FONT_LCD_SUBPIXEL_LAYOUT_MAX = 5

Represents the size of the FontLCDSubpixelLayout enum.

---

enum Direction
Direction DIRECTION_AUTO = 0

Text direction is determined based on contents and current locale.

Direction DIRECTION_LTR = 1

Text is written from left to right.

Direction DIRECTION_RTL = 2

Text is written from right to left.

Direction DIRECTION_INHERITED = 3

Text writing direction is the same as base string writing direction. Used for BiDi override only.

---

enum Orientation
Orientation ORIENTATION_HORIZONTAL = 0

Text is written horizontally.

Orientation ORIENTATION_VERTICAL = 1

Left to right text is written vertically from top to bottom.

Right to left text is written vertically from bottom to top.

---

flags JustificationFlag: 

JustificationFlag JUSTIFICATION_NONE = 0

Do not justify text.

JustificationFlag JUSTIFICATION_KASHIDA = 1

Justify text by adding and removing kashidas.

JustificationFlag JUSTIFICATION_WORD_BOUND = 2

Justify text by changing width of the spaces between the words.

JustificationFlag JUSTIFICATION_TRIM_EDGE_SPACES = 4

Remove trailing and leading spaces from the justified text.

JustificationFlag JUSTIFICATION_AFTER_LAST_TAB = 8

Only apply justification to the part of the text after the last tab.

JustificationFlag JUSTIFICATION_CONSTRAIN_ELLIPSIS = 16

Apply justification to the trimmed line with ellipsis.

JustificationFlag JUSTIFICATION_SKIP_LAST_LINE = 32

Do not apply justification to the last line of the paragraph.

JustificationFlag JUSTIFICATION_SKIP_LAST_LINE_WITH_VISIBLE_CHARS = 64

Do not apply justification to the last line of the paragraph with visible characters (takes precedence over JUSTIFICATION_SKIP_LAST_LINE).

JustificationFlag JUSTIFICATION_DO_NOT_SKIP_SINGLE_LINE = 128

Always apply justification to the paragraphs with a single line (JUSTIFICATION_SKIP_LAST_LINE and JUSTIFICATION_SKIP_LAST_LINE_WITH_VISIBLE_CHARS are ignored).

---

enum AutowrapMode
AutowrapMode AUTOWRAP_OFF = 0

Autowrap is disabled.

AutowrapMode AUTOWRAP_ARBITRARY = 1

Wraps the text inside the node's bounding rectangle by allowing to break lines at arbitrary positions, which is useful when very limited space is available.

AutowrapMode AUTOWRAP_WORD = 2

Wraps the text inside the node's bounding rectangle by soft-breaking between words.

AutowrapMode AUTOWRAP_WORD_SMART = 3

Behaves similarly to AUTOWRAP_WORD, but force-breaks a word if that single word does not fit in one line.

---

flags LineBreakFlag: 

LineBreakFlag BREAK_NONE = 0

Do not break the line.

LineBreakFlag BREAK_MANDATORY = 1

Break the line at the line mandatory break characters (e.g. "\n").

LineBreakFlag BREAK_WORD_BOUND = 2

Break the line between the words.

LineBreakFlag BREAK_GRAPHEME_BOUND = 4

Break the line between any unconnected graphemes.

LineBreakFlag BREAK_ADAPTIVE = 8

Should be used only in conjunction with BREAK_WORD_BOUND, break the line between any unconnected graphemes, if it's impossible to break it between the words.

LineBreakFlag BREAK_TRIM_EDGE_SPACES = 16

Deprecated: Use BREAK_TRIM_START_EDGE_SPACES | BREAK_TRIM_END_EDGE_SPACES instead.

Remove edge spaces from the broken line segments.

LineBreakFlag BREAK_TRIM_INDENT = 32

Subtract first line indentation width from all lines after the first one.

LineBreakFlag BREAK_TRIM_START_EDGE_SPACES = 64

Remove spaces and line break characters from the start of broken line segments.

E.g, after line breaking, the second segment of the following text test  \n  next, is next if the flag is set, and ``  next`` if it is not.

LineBreakFlag BREAK_TRIM_END_EDGE_SPACES = 128

Remove spaces and line break characters from the end of broken line segments.

E.g, after line breaking, the first segment of the following text test  \n  next, is test if the flag is set, and test  \n if it is not.

---

enum VisibleCharactersBehavior
VisibleCharactersBehavior VC_CHARS_BEFORE_SHAPING = 0

Trims text before the shaping. e.g, increasing Label.visible_characters or RichTextLabel.visible_characters value is visually identical to typing the text.

Note: In this mode, trimmed text is not processed at all. It is not accounted for in line breaking and size calculations.

VisibleCharactersBehavior VC_CHARS_AFTER_SHAPING = 1

Displays glyphs that are mapped to the first Label.visible_characters or RichTextLabel.visible_characters characters from the beginning of the text.

VisibleCharactersBehavior VC_GLYPHS_AUTO = 2

Displays Label.visible_ratio or RichTextLabel.visible_ratio glyphs, starting from the left or from the right, depending on Control.layout_direction value.

VisibleCharactersBehavior VC_GLYPHS_LTR = 3

Displays Label.visible_ratio or RichTextLabel.visible_ratio glyphs, starting from the left.

VisibleCharactersBehavior VC_GLYPHS_RTL = 4

Displays Label.visible_ratio or RichTextLabel.visible_ratio glyphs, starting from the right.

---

enum OverrunBehavior
OverrunBehavior OVERRUN_NO_TRIMMING = 0

No text trimming is performed.

OverrunBehavior OVERRUN_TRIM_CHAR = 1

Trims the text per character.

OverrunBehavior OVERRUN_TRIM_WORD = 2

Trims the text per word.

OverrunBehavior OVERRUN_TRIM_ELLIPSIS = 3

Trims the text per character and adds an ellipsis to indicate that parts are hidden if trimmed text is 6 characters or longer.

OverrunBehavior OVERRUN_TRIM_WORD_ELLIPSIS = 4

Trims the text per word and adds an ellipsis to indicate that parts are hidden if trimmed text is 6 characters or longer.

OverrunBehavior OVERRUN_TRIM_ELLIPSIS_FORCE = 5

Trims the text per character and adds an ellipsis to indicate that parts are hidden regardless of trimmed text length.

OverrunBehavior OVERRUN_TRIM_WORD_ELLIPSIS_FORCE = 6

Trims the text per word and adds an ellipsis to indicate that parts are hidden regardless of trimmed text length.

---

flags TextOverrunFlag: 

TextOverrunFlag OVERRUN_NO_TRIM = 0

No trimming is performed.

TextOverrunFlag OVERRUN_TRIM = 1

Trims the text when it exceeds the given width.

TextOverrunFlag OVERRUN_TRIM_WORD_ONLY = 2

Trims the text per word instead of per grapheme.

TextOverrunFlag OVERRUN_ADD_ELLIPSIS = 4

Determines whether an ellipsis should be added at the end of the text.

TextOverrunFlag OVERRUN_ENFORCE_ELLIPSIS = 8

Determines whether the ellipsis at the end of the text is enforced and may not be hidden.

TextOverrunFlag OVERRUN_JUSTIFICATION_AWARE = 16

Accounts for the text being justified before attempting to trim it (see JustificationFlag).

TextOverrunFlag OVERRUN_SHORT_STRING_ELLIPSIS = 32

Determines whether the ellipsis should be added regardless of the string length, otherwise it is added only if the string is 6 characters or longer.

---

flags GraphemeFlag: 

GraphemeFlag GRAPHEME_IS_VALID = 1

Grapheme is supported by the font, and can be drawn.

GraphemeFlag GRAPHEME_IS_RTL = 2

Grapheme is part of right-to-left or bottom-to-top run.

GraphemeFlag GRAPHEME_IS_VIRTUAL = 4

Grapheme is not part of source text, it was added by justification process.

GraphemeFlag GRAPHEME_IS_SPACE = 8

Grapheme is whitespace.

GraphemeFlag GRAPHEME_IS_BREAK_HARD = 16

Grapheme is mandatory break point (e.g. "\n").

GraphemeFlag GRAPHEME_IS_BREAK_SOFT = 32

Grapheme is optional break point (e.g. space).

GraphemeFlag GRAPHEME_IS_TAB = 64

Grapheme is the tabulation character.

GraphemeFlag GRAPHEME_IS_ELONGATION = 128

Grapheme is kashida.

GraphemeFlag GRAPHEME_IS_PUNCTUATION = 256

Grapheme is punctuation character.

GraphemeFlag GRAPHEME_IS_UNDERSCORE = 512

Grapheme is underscore character.

GraphemeFlag GRAPHEME_IS_CONNECTED = 1024

Grapheme is connected to the previous grapheme. Breaking line before this grapheme is not safe.

GraphemeFlag GRAPHEME_IS_SAFE_TO_INSERT_TATWEEL = 2048

It is safe to insert a U+0640 before this grapheme for elongation.

GraphemeFlag GRAPHEME_IS_EMBEDDED_OBJECT = 4096

Grapheme is an object replacement character for the embedded object.

GraphemeFlag GRAPHEME_IS_SOFT_HYPHEN = 8192

Grapheme is a soft hyphen.

---

enum Hinting
Hinting HINTING_NONE = 0

Disables font hinting (smoother but less crisp).

Hinting HINTING_LIGHT = 1

Use the light font hinting mode.

Hinting HINTING_NORMAL = 2

Use the default font hinting mode (crisper but less smooth).

Note: This hinting mode changes both horizontal and vertical glyph metrics. If applied to monospace font, some glyphs might have different width.

---

enum SubpixelPositioning
SubpixelPositioning SUBPIXEL_POSITIONING_DISABLED = 0

Glyph horizontal position is rounded to the whole pixel size, each glyph is rasterized once.

SubpixelPositioning SUBPIXEL_POSITIONING_AUTO = 1

Glyph horizontal position is rounded based on font size.

- To one quarter of the pixel size if font size is smaller or equal to SUBPIXEL_POSITIONING_ONE_QUARTER_MAX_SIZE.
- To one half of the pixel size if font size is smaller or equal to SUBPIXEL_POSITIONING_ONE_HALF_MAX_SIZE.
- To the whole pixel size for larger fonts.

SubpixelPositioning SUBPIXEL_POSITIONING_ONE_HALF = 2

Glyph horizontal position is rounded to one half of the pixel size, each glyph is rasterized up to two times.

SubpixelPositioning SUBPIXEL_POSITIONING_ONE_QUARTER = 3

Glyph horizontal position is rounded to one quarter of the pixel size, each glyph is rasterized up to four times.

SubpixelPositioning SUBPIXEL_POSITIONING_ONE_HALF_MAX_SIZE = 20

Maximum font size which will use "one half of the pixel" subpixel positioning in SUBPIXEL_POSITIONING_AUTO mode.

SubpixelPositioning SUBPIXEL_POSITIONING_ONE_QUARTER_MAX_SIZE = 16

Maximum font size which will use "one quarter of the pixel" subpixel positioning in SUBPIXEL_POSITIONING_AUTO mode.

---

enum Feature
Feature FEATURE_SIMPLE_LAYOUT = 1

TextServer supports simple text layouts.

Feature FEATURE_BIDI_LAYOUT = 2

TextServer supports bidirectional text layouts.

Feature FEATURE_VERTICAL_LAYOUT = 4

TextServer supports vertical layouts.

Feature FEATURE_SHAPING = 8

TextServer supports complex text shaping.

Feature FEATURE_KASHIDA_JUSTIFICATION = 16

TextServer supports justification using kashidas.

Feature FEATURE_BREAK_ITERATORS = 32

TextServer supports complex line/word breaking rules (e.g. dictionary based).

Feature FEATURE_FONT_BITMAP = 64

TextServer supports loading bitmap fonts.

Feature FEATURE_FONT_DYNAMIC = 128

TextServer supports loading dynamic (TrueType, OpeType, etc.) fonts.

Feature FEATURE_FONT_MSDF = 256

TextServer supports multichannel signed distance field dynamic font rendering.

Feature FEATURE_FONT_SYSTEM = 512

TextServer supports loading system fonts.

Feature FEATURE_FONT_VARIABLE = 1024

TextServer supports variable fonts.

Feature FEATURE_CONTEXT_SENSITIVE_CASE_CONVERSION = 2048

TextServer supports locale dependent and context sensitive case conversion.

Feature FEATURE_USE_SUPPORT_DATA = 4096

TextServer require external data file for some features, see load_support_data().

Feature FEATURE_UNICODE_IDENTIFIERS = 8192

TextServer supports UAX #31 identifier validation, see is_valid_identifier().

Feature FEATURE_UNICODE_SECURITY = 16384

TextServer supports Unicode Technical Report #36 [https://unicode.org/reports/tr36/] and Unicode Technical Standard #39 [https://unicode.org/reports/tr39/] based spoof detection features.

---

enum ContourPointTag
ContourPointTag CONTOUR_CURVE_TAG_ON = 1

Contour point is on the curve.

ContourPointTag CONTOUR_CURVE_TAG_OFF_CONIC = 0

Contour point isn't on the curve, but serves as a control point for a conic (quadratic) Bézier arc.

ContourPointTag CONTOUR_CURVE_TAG_OFF_CUBIC = 2

Contour point isn't on the curve, but serves as a control point for a cubic Bézier arc.

---

enum SpacingType
SpacingType SPACING_GLYPH = 0

Spacing for each glyph.

SpacingType SPACING_SPACE = 1

Spacing for the space character.

SpacingType SPACING_TOP = 2

Spacing at the top of the line.

SpacingType SPACING_BOTTOM = 3

Spacing at the bottom of the line.

SpacingType SPACING_MAX = 4

Represents the size of the SpacingType enum.

---

flags FontStyle: 

FontStyle FONT_BOLD = 1

Font is bold.

FontStyle FONT_ITALIC = 2

Font is italic or oblique.

FontStyle FONT_FIXED_WIDTH = 4

Font has fixed-width characters (also known as monospace).

---

enum StructuredTextParser
StructuredTextParser STRUCTURED_TEXT_DEFAULT = 0

Use default Unicode BiDi algorithm.

StructuredTextParser STRUCTURED_TEXT_URI = 1

BiDi override for URI.

StructuredTextParser STRUCTURED_TEXT_FILE = 2

BiDi override for file path.

StructuredTextParser STRUCTURED_TEXT_EMAIL = 3

BiDi override for email.

StructuredTextParser STRUCTURED_TEXT_LIST = 4

BiDi override for lists. Structured text options: list separator String.

StructuredTextParser STRUCTURED_TEXT_GDSCRIPT = 5

BiDi override for GDScript.

StructuredTextParser STRUCTURED_TEXT_CUSTOM = 6

User defined structured text BiDi override function.

---

enum FixedSizeScaleMode
FixedSizeScaleMode FIXED_SIZE_SCALE_DISABLE = 0

Bitmap font is not scaled.

FixedSizeScaleMode FIXED_SIZE_SCALE_INTEGER_ONLY = 1

Bitmap font is scaled to the closest integer multiple of the font's fixed size. This is the recommended option for pixel art fonts.

FixedSizeScaleMode FIXED_SIZE_SCALE_ENABLED = 2

Bitmap font is scaled to an arbitrary (fractional) size. This is the recommended option for non-pixel art fonts.

---

## Method Descriptions

RID create_font() 

Creates a new, empty font cache entry resource. To free the resulting resource, use the free_rid() method.

---

RID create_font_linked_variation(font_rid: RID) 

Creates a new variation existing font which is reusing the same glyph cache and font data. To free the resulting resource, use the free_rid() method.

---

RID create_shaped_text(direction: Direction = 0, orientation: Orientation = 0) 

Creates a new buffer for complex text layout, with the given direction and orientation. To free the resulting buffer, use free_rid() method.

Note: Direction is ignored if server does not support FEATURE_BIDI_LAYOUT feature (supported by TextServerAdvanced).

Note: Orientation is ignored if server does not support FEATURE_VERTICAL_LAYOUT feature (supported by TextServerAdvanced).

---

void draw_hex_code_box(canvas: RID, size: int, pos: Vector2, index: int, color: Color) const 

Draws box displaying character hexadecimal code. Used for replacing missing characters.

---

void font_clear_glyphs(font_rid: RID, size: Vector2i) 

Removes all rendered glyph information from the cache entry.

Note: This function will not remove textures associated with the glyphs, use font_remove_texture() to remove them manually.

---

void font_clear_kerning_map(font_rid: RID, size: int) 

Removes all kerning overrides.

---

void font_clear_size_cache(font_rid: RID) 

Removes all font sizes from the cache entry.

---

void font_clear_system_fallback_cache() 

Frees all automatically loaded system fonts.

---

void font_clear_textures(font_rid: RID, size: Vector2i) 

Removes all textures from font cache entry.

Note: This function will not remove glyphs associated with the texture, use font_remove_glyph() to remove them manually.

---

void font_draw_glyph(font_rid: RID, canvas: RID, size: int, pos: Vector2, index: int, color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const 

Draws single glyph into a canvas item at the position, using font_rid at the size size. If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

Note: Glyph index is specific to the font, use glyphs indices returned by shaped_text_get_glyphs() or font_get_glyph_index().

Note: If there are pending glyphs to render, calling this function might trigger the texture cache update.

---

void font_draw_glyph_outline(font_rid: RID, canvas: RID, size: int, outline_size: int, pos: Vector2, index: int, color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const 

Draws single glyph outline of size outline_size into a canvas item at the position, using font_rid at the size size. If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

Note: Glyph index is specific to the font, use glyphs indices returned by shaped_text_get_glyphs() or font_get_glyph_index().

Note: If there are pending glyphs to render, calling this function might trigger the texture cache update.

---

FontAntialiasing font_get_antialiasing(font_rid: RID) const 

Returns font anti-aliasing mode.

---

float font_get_ascent(font_rid: RID, size: int) const 

Returns the font ascent (number of pixels above the baseline).

---

float font_get_baseline_offset(font_rid: RID) const 

Returns extra baseline offset (as a fraction of font height).

---

int font_get_char_from_glyph_index(font_rid: RID, size: int, glyph_index: int) const 

Returns character code associated with glyph_index, or 0 if glyph_index is invalid. See font_get_glyph_index().

---

float font_get_descent(font_rid: RID, size: int) const 

Returns the font descent (number of pixels below the baseline).

---

bool font_get_disable_embedded_bitmaps(font_rid: RID) const 

Returns whether the font's embedded bitmap loading is disabled.

---

float font_get_embolden(font_rid: RID) const 

Returns font embolden strength.

---

int font_get_face_count(font_rid: RID) const 

Returns number of faces in the TrueType / OpenType collection.

---

int font_get_face_index(font_rid: RID) const 

Returns an active face index in the TrueType / OpenType collection.

---

int font_get_fixed_size(font_rid: RID) const 

Returns bitmap font fixed size.

---

FixedSizeScaleMode font_get_fixed_size_scale_mode(font_rid: RID) const 

Returns bitmap font scaling mode.

---

bool font_get_generate_mipmaps(font_rid: RID) const 

Returns true if font texture mipmap generation is enabled.

---

float font_get_global_oversampling() const 

Deprecated: Use Viewport oversampling, or the oversampling argument of the draw_* methods instead.

This method does nothing and always returns 1.0.

---

Vector2 font_get_glyph_advance(font_rid: RID, size: int, glyph: int) const 

Returns glyph advance (offset of the next glyph).

Note: Advance for glyphs outlines is the same as the base glyph advance and is not saved.

---

Dictionary font_get_glyph_contours(font: RID, size: int, index: int) const 

Returns outline contours of the glyph as a Dictionary with the following contents:

points         - PackedVector3Array, containing outline points. x and y are point coordinates. z is the type of the point, using the ContourPointTag values.

contours       - PackedInt32Array, containing indices the end points of each contour.

orientation    - bool, contour orientation. If true, clockwise contours must be filled.

- Two successive CONTOUR_CURVE_TAG_ON points indicate a line segment.
- One CONTOUR_CURVE_TAG_OFF_CONIC point between two CONTOUR_CURVE_TAG_ON points indicates a single conic (quadratic) Bézier arc.
- Two CONTOUR_CURVE_TAG_OFF_CUBIC points between two CONTOUR_CURVE_TAG_ON points indicate a single cubic Bézier arc.
- Two successive CONTOUR_CURVE_TAG_OFF_CONIC points indicate two successive conic (quadratic) Bézier arcs with a virtual CONTOUR_CURVE_TAG_ON point at their middle.
- Each contour is closed. The last point of a contour uses the first point of a contour as its next point, and vice versa. The first point can be CONTOUR_CURVE_TAG_OFF_CONIC point.

---

int font_get_glyph_index(font_rid: RID, size: int, char: int, variation_selector: int) const 

Returns the glyph index of a char, optionally modified by the variation_selector. See font_get_char_from_glyph_index().

---

PackedInt32Array font_get_glyph_list(font_rid: RID, size: Vector2i) const 

Returns list of rendered glyphs in the cache entry.

---

Vector2 font_get_glyph_offset(font_rid: RID, size: Vector2i, glyph: int) const 

Returns glyph offset from the baseline.

---

Vector2 font_get_glyph_size(font_rid: RID, size: Vector2i, glyph: int) const 

Returns size of the glyph.

---

int font_get_glyph_texture_idx(font_rid: RID, size: Vector2i, glyph: int) const 

Returns index of the cache texture containing the glyph.

---

RID font_get_glyph_texture_rid(font_rid: RID, size: Vector2i, glyph: int) const 

Returns resource ID of the cache texture containing the glyph.

Note: If there are pending glyphs to render, calling this function might trigger the texture cache update.

---

Vector2 font_get_glyph_texture_size(font_rid: RID, size: Vector2i, glyph: int) const 

Returns size of the cache texture containing the glyph.

Note: If there are pending glyphs to render, calling this function might trigger the texture cache update.

---

Rect2 font_get_glyph_uv_rect(font_rid: RID, size: Vector2i, glyph: int) const 

Returns rectangle in the cache texture containing the glyph.

---

Hinting font_get_hinting(font_rid: RID) const 

Returns the font hinting mode. Used by dynamic fonts only.

---

bool font_get_keep_rounding_remainders(font_rid: RID) const 

Returns glyph position rounding behavior. If set to true, when aligning glyphs to the pixel boundaries rounding remainders are accumulated to ensure more uniform glyph distribution. This setting has no effect if subpixel positioning is enabled.

---

Vector2 font_get_kerning(font_rid: RID, size: int, glyph_pair: Vector2i) const 

Returns kerning for the pair of glyphs.

---

Array[Vector2i] font_get_kerning_list(font_rid: RID, size: int) const 

Returns list of the kerning overrides.

---

bool font_get_language_support_override(font_rid: RID, language: String) 

Returns true if support override is enabled for the language.

---

PackedStringArray font_get_language_support_overrides(font_rid: RID) 

Returns list of language support overrides.

---

int font_get_msdf_pixel_range(font_rid: RID) const 

Returns the width of the range around the shape between the minimum and maximum representable signed distance.

---

int font_get_msdf_size(font_rid: RID) const 

Returns source font size used to generate MSDF textures.

---

String font_get_name(font_rid: RID) const 

Returns font family name.

---

Dictionary font_get_opentype_feature_overrides(font_rid: RID) const 

Returns font OpenType feature set override.

---

Dictionary font_get_ot_name_strings(font_rid: RID) const 

Returns Dictionary with OpenType font name strings (localized font names, version, description, license information, sample text, etc.).

---

float font_get_oversampling(font_rid: RID) const 

Returns oversampling factor override. If set to a positive value, overrides the oversampling factor of the viewport this font is used in. See Viewport.oversampling. This value doesn't override the oversampling parameter of draw_* methods. Used by dynamic fonts only.

---

PackedColorArray font_get_palette_colors(font_rid: RID, index: int) const 

Returns the array in the predefined color palette at index. Palette contains all colors used to render font glyphs. Each palette has the same number of colors. Colors can be overridden using font_set_palette_custom_colors().

---

int font_get_palette_count(font_rid: RID) const 

Returns the number of predefined color palettes. Palette contains all colors used to render font glyphs. Each palette has the same number of colors.

---

PackedColorArray font_get_palette_custom_colors(font_rid: RID) const 

Returns array of custom colors to override predefined palette.

---

String font_get_palette_name(font_rid: RID, index: int) const 

Returns the name of the predefined color palette at index. Palette contains all colors used to render font glyphs. Each palette has the same number of colors.

---

float font_get_scale(font_rid: RID, size: int) const 

Returns scaling factor of the color bitmap font.

---

bool font_get_script_support_override(font_rid: RID, script: String) 

Returns true if support override is enabled for the script.

---

PackedStringArray font_get_script_support_overrides(font_rid: RID) 

Returns list of script support overrides.

---

Array[Dictionary] font_get_size_cache_info(font_rid: RID) const 

Returns font cache information, each entry contains the following fields: Vector2i size_px - font size in pixels, float viewport_oversampling - viewport oversampling factor, int glyphs - number of rendered glyphs, int textures - number of used textures, int textures_size - size of texture data in bytes.

---

Array[Vector2i] font_get_size_cache_list(font_rid: RID) const 

Returns list of the font sizes in the cache. Each size is Vector2i with font size and outline size.

---

int font_get_spacing(font_rid: RID, spacing: SpacingType) const 

Returns the spacing for spacing in pixels (not relative to the font size).

---

int font_get_stretch(font_rid: RID) const 

Returns font stretch amount, compared to a normal width. A percentage value between 50% and 200%.

---

BitField[FontStyle] font_get_style(font_rid: RID) const 

Returns font style flags.

---

String font_get_style_name(font_rid: RID) const 

Returns font style name.

---

SubpixelPositioning font_get_subpixel_positioning(font_rid: RID) const 

Returns font subpixel glyph positioning mode.

---

String font_get_supported_chars(font_rid: RID) const 

Returns a string containing all the characters available in the font.

---

PackedInt32Array font_get_supported_glyphs(font_rid: RID) const 

Returns an array containing all glyph indices in the font.

---

int font_get_texture_count(font_rid: RID, size: Vector2i) const 

Returns number of textures used by font cache entry.

---

Image font_get_texture_image(font_rid: RID, size: Vector2i, texture_index: int) const 

Returns font cache texture image data.

---

PackedInt32Array font_get_texture_offsets(font_rid: RID, size: Vector2i, texture_index: int) const 

Returns array containing glyph packing data.

---

Transform2D font_get_transform(font_rid: RID) const 

Returns 2D transform applied to the font outlines.

---

float font_get_underline_position(font_rid: RID, size: int) const 

Returns pixel offset of the underline below the baseline.

---

float font_get_underline_thickness(font_rid: RID, size: int) const 

Returns thickness of the underline in pixels.

---

int font_get_used_palette(font_rid: RID) const 

Returns used palette index.

---

Dictionary font_get_variation_coordinates(font_rid: RID) const 

Returns variation coordinates for the specified font cache entry. See font_supported_variation_list() for more info.

---

int font_get_weight(font_rid: RID) const 

Returns weight (boldness) of the font. A value in the 100...999 range, normal font weight is 400, bold font weight is 700.

---

bool font_has_char(font_rid: RID, char: int) const 

Returns true if a Unicode char is available in the font.

---

bool font_is_allow_system_fallback(font_rid: RID) const 

Returns true if system fonts can be automatically used as fallbacks.

---

bool font_is_force_autohinter(font_rid: RID) const 

Returns true if auto-hinting is supported and preferred over font built-in hinting. Used by dynamic fonts only.

---

bool font_is_language_supported(font_rid: RID, language: String) const 

Returns true if the font supports the given language (as a ISO 639 [https://en.wikipedia.org/wiki/ISO_639-1] code).

---

bool font_is_modulate_color_glyphs(font_rid: RID) const 

Returns true if color modulation is applied when drawing the font's colored glyphs.

---

bool font_is_multichannel_signed_distance_field(font_rid: RID) const 

Returns true if glyphs of all sizes are rendered using single multichannel signed distance field generated from the dynamic font vector data.

---

bool font_is_script_supported(font_rid: RID, script: String) const 

Returns true if the font supports the given script (as a ISO 15924 [https://en.wikipedia.org/wiki/ISO_15924] code).

---

void font_remove_glyph(font_rid: RID, size: Vector2i, glyph: int) 

Removes specified rendered glyph information from the cache entry.

Note: This function will not remove textures associated with the glyphs, use font_remove_texture() to remove them manually.

---

void font_remove_kerning(font_rid: RID, size: int, glyph_pair: Vector2i) 

Removes kerning override for the pair of glyphs.

---

void font_remove_language_support_override(font_rid: RID, language: String) 

Remove language support override.

---

void font_remove_script_support_override(font_rid: RID, script: String) 

Removes script support override.

---

void font_remove_size_cache(font_rid: RID, size: Vector2i) 

Removes specified font size from the cache entry.

---

void font_remove_texture(font_rid: RID, size: Vector2i, texture_index: int) 

Removes specified texture from the cache entry.

Note: This function will not remove glyphs associated with the texture, remove them manually, using font_remove_glyph().

---

void font_render_glyph(font_rid: RID, size: Vector2i, index: int) 

Renders specified glyph to the font cache texture.

---

void font_render_range(font_rid: RID, size: Vector2i, start: int, end: int) 

Renders the range of characters to the font cache texture.

---

void font_set_allow_system_fallback(font_rid: RID, allow_system_fallback: bool) 

If set to true, system fonts can be automatically used as fallbacks.

---

void font_set_antialiasing(font_rid: RID, antialiasing: FontAntialiasing) 

Sets font anti-aliasing mode.

---

void font_set_ascent(font_rid: RID, size: int, ascent: float) 

Sets the font ascent (number of pixels above the baseline).

---

void font_set_baseline_offset(font_rid: RID, baseline_offset: float) 

Sets extra baseline offset (as a fraction of font height).

---

void font_set_data(font_rid: RID, data: PackedByteArray) 

Sets font source data, e.g contents of the dynamic font source file.

---

void font_set_descent(font_rid: RID, size: int, descent: float) 

Sets the font descent (number of pixels below the baseline).

---

void font_set_disable_embedded_bitmaps(font_rid: RID, disable_embedded_bitmaps: bool) 

If set to true, embedded font bitmap loading is disabled (bitmap-only and color fonts ignore this property).

---

void font_set_embolden(font_rid: RID, strength: float) 

Sets font embolden strength. If strength is not equal to zero, emboldens the font outlines. Negative values reduce the outline thickness.

---

void font_set_face_index(font_rid: RID, face_index: int) 

Sets an active face index in the TrueType / OpenType collection.

---

void font_set_fixed_size(font_rid: RID, fixed_size: int) 

Sets bitmap font fixed size. If set to value greater than zero, same cache entry will be used for all font sizes.

---

void font_set_fixed_size_scale_mode(font_rid: RID, fixed_size_scale_mode: FixedSizeScaleMode) 

Sets bitmap font scaling mode. This property is used only if fixed_size is greater than zero.

---

void font_set_force_autohinter(font_rid: RID, force_autohinter: bool) 

If set to true auto-hinting is preferred over font built-in hinting.

---

void font_set_generate_mipmaps(font_rid: RID, generate_mipmaps: bool) 

If set to true font texture mipmap generation is enabled.

---

void font_set_global_oversampling(oversampling: float) 

Deprecated: Use Viewport oversampling, or the oversampling argument of the draw_* methods instead.

This method does nothing.

---

void font_set_glyph_advance(font_rid: RID, size: int, glyph: int, advance: Vector2) 

Sets glyph advance (offset of the next glyph).

Note: Advance for glyphs outlines is the same as the base glyph advance and is not saved.

---

void font_set_glyph_offset(font_rid: RID, size: Vector2i, glyph: int, offset: Vector2) 

Sets glyph offset from the baseline.

---

void font_set_glyph_size(font_rid: RID, size: Vector2i, glyph: int, gl_size: Vector2) 

Sets size of the glyph.

---

void font_set_glyph_texture_idx(font_rid: RID, size: Vector2i, glyph: int, texture_idx: int) 

Sets index of the cache texture containing the glyph.

---

void font_set_glyph_uv_rect(font_rid: RID, size: Vector2i, glyph: int, uv_rect: Rect2) 

Sets rectangle in the cache texture containing the glyph.

---

void font_set_hinting(font_rid: RID, hinting: Hinting) 

Sets font hinting mode. Used by dynamic fonts only.

---

void font_set_keep_rounding_remainders(font_rid: RID, keep_rounding_remainders: bool) 

Sets glyph position rounding behavior. If set to true, when aligning glyphs to the pixel boundaries rounding remainders are accumulated to ensure more uniform glyph distribution. This setting has no effect if subpixel positioning is enabled.

---

void font_set_kerning(font_rid: RID, size: int, glyph_pair: Vector2i, kerning: Vector2) 

Sets kerning for the pair of glyphs.

---

void font_set_language_support_override(font_rid: RID, language: String, supported: bool) 

Adds override for font_is_language_supported().

---

void font_set_modulate_color_glyphs(font_rid: RID, modulate: bool) 

If set to true, color modulation is applied when drawing colored glyphs, otherwise it's applied to the monochrome glyphs only.

---

void font_set_msdf_pixel_range(font_rid: RID, msdf_pixel_range: int) 

Sets the width of the range around the shape between the minimum and maximum representable signed distance.

---

void font_set_msdf_size(font_rid: RID, msdf_size: int) 

Sets source font size used to generate MSDF textures.

---

void font_set_multichannel_signed_distance_field(font_rid: RID, msdf: bool) 

If set to true, glyphs of all sizes are rendered using single multichannel signed distance field generated from the dynamic font vector data. MSDF rendering allows displaying the font at any scaling factor without blurriness, and without incurring a CPU cost when the font size changes (since the font no longer needs to be rasterized on the CPU). As a downside, font hinting is not available with MSDF. The lack of font hinting may result in less crisp and less readable fonts at small sizes.

Note: MSDF font rendering does not render glyphs with overlapping shapes correctly. Overlapping shapes are not valid per the OpenType standard, but are still commonly found in many font files, especially those converted by Google Fonts. To avoid issues with overlapping glyphs, consider downloading the font file directly from the type foundry instead of relying on Google Fonts.

---

void font_set_name(font_rid: RID, name: String) 

Sets the font family name.

---

void font_set_opentype_feature_overrides(font_rid: RID, overrides: Dictionary) 

Sets font OpenType feature set override.

---

void font_set_oversampling(font_rid: RID, oversampling: float) 

If set to a positive value, overrides the oversampling factor of the viewport this font is used in. See Viewport.oversampling. This value doesn't override the oversampling parameter of draw_* methods. Used by dynamic fonts only.

---

void font_set_palette_custom_colors(font_rid: RID, colors: PackedColorArray) 

Sets array of custom colors to override predefined palette. Set to empty array to reset overrides. Use Color(0, 0, 0, 0), to keep predefined palette color at specific position.

---

void font_set_scale(font_rid: RID, size: int, scale: float) 

Sets scaling factor of the color bitmap font.

---

void font_set_script_support_override(font_rid: RID, script: String, supported: bool) 

Adds override for font_is_script_supported().

---

void font_set_spacing(font_rid: RID, spacing: SpacingType, value: int) 

Sets the spacing for spacing to value in pixels (not relative to the font size).

---

void font_set_stretch(font_rid: RID, weight: int) 

Sets font stretch amount, compared to a normal width. A percentage value between 50% and 200%.

Note: This value is used for font matching only and will not affect font rendering. Use font_set_face_index(), font_set_variation_coordinates(), or font_set_transform() instead.

---

void font_set_style(font_rid: RID, style: BitField[FontStyle]) 

Sets the font style flags.

Note: This value is used for font matching only and will not affect font rendering. Use font_set_face_index(), font_set_variation_coordinates(), font_set_embolden(), or font_set_transform() instead.

---

void font_set_style_name(font_rid: RID, name: String) 

Sets the font style name.

---

void font_set_subpixel_positioning(font_rid: RID, subpixel_positioning: SubpixelPositioning) 

Sets font subpixel glyph positioning mode.

---

void font_set_texture_image(font_rid: RID, size: Vector2i, texture_index: int, image: Image) 

Sets font cache texture image data.

---

void font_set_texture_offsets(font_rid: RID, size: Vector2i, texture_index: int, offset: PackedInt32Array) 

Sets array containing glyph packing data.

---

void font_set_transform(font_rid: RID, transform: Transform2D) 

Sets 2D transform, applied to the font outlines, can be used for slanting, flipping, and rotating glyphs.

For example, to simulate italic typeface by slanting, apply the following transform Transform2D(1.0, slant, 0.0, 1.0, 0.0, 0.0).

---

void font_set_underline_position(font_rid: RID, size: int, underline_position: float) 

Sets pixel offset of the underline below the baseline.

---

void font_set_underline_thickness(font_rid: RID, size: int, underline_thickness: float) 

Sets thickness of the underline in pixels.

---

void font_set_used_palette(font_rid: RID, index: int) 

Sets used palette index.

---

void font_set_variation_coordinates(font_rid: RID, variation_coordinates: Dictionary) 

Sets variation coordinates for the specified font cache entry. See font_supported_variation_list() for more info.

---

void font_set_weight(font_rid: RID, weight: int) 

Sets weight (boldness) of the font. A value in the 100...999 range, normal font weight is 400, bold font weight is 700.

Note: This value is used for font matching only and will not affect font rendering. Use font_set_face_index(), font_set_variation_coordinates(), or font_set_embolden() instead.

---

Dictionary font_supported_feature_list(font_rid: RID) const 

Returns the dictionary of the supported OpenType features.

---

Dictionary font_supported_variation_list(font_rid: RID) const 

Returns the dictionary of the supported OpenType variation coordinates.

---

String format_number(number: String, language: String = "") const 

Deprecated: Use TranslationServer.format_number() instead.

Converts a number from Western Arabic (0..9) to the numeral system used in the given language.

If language is an empty string, the active locale will be used.

---

void free_rid(rid: RID) 

Frees an object created by this TextServer.

---

int get_features() const 

Returns text server features, see Feature.

---

Vector2 get_hex_code_box_size(size: int, index: int) const 

Returns size of the replacement character (box with character hexadecimal code that is drawn in place of invalid characters).

---

String get_name() const 

Returns the name of the server interface.

---

PackedByteArray get_support_data() const 

Returns default TextServer database (e.g. ICU break iterators and dictionaries).

---

String get_support_data_filename() const 

Returns default TextServer database (e.g. ICU break iterators and dictionaries) filename.

---

String get_support_data_info() const 

Returns TextServer database (e.g. ICU break iterators and dictionaries) description.

---

bool has(rid: RID) 

Returns true if rid is valid resource owned by this text server.

---

bool has_feature(feature: Feature) const 

Returns true if the server supports a feature.

---

int is_confusable(string: String, dict: PackedStringArray) const 

Returns index of the first string in dict which is visually confusable with the string, or -1 if none is found.

Note: This method doesn't detect invisible characters, for spoof detection use it in combination with spoof_check().

Note: Always returns -1 if the server does not support the FEATURE_UNICODE_SECURITY feature.

---

bool is_locale_right_to_left(locale: String) const 

Returns true if locale is right-to-left.

---

bool is_locale_using_support_data(locale: String) const 

Returns true if the locale requires text server support data for line/word breaking.

---

bool is_valid_identifier(string: String) const 

Returns true if string is a valid identifier.

If the text server supports the FEATURE_UNICODE_IDENTIFIERS feature, a valid identifier must:

- Conform to normalization form C.
- Begin with a Unicode character of class XID_Start or "_".
- May contain Unicode characters of class XID_Continue in the other positions.
- Use UAX #31 recommended scripts only (mixed scripts are allowed).

If the FEATURE_UNICODE_IDENTIFIERS feature is not supported, a valid identifier must:

- Begin with a Unicode character of class XID_Start or "_".
- May contain Unicode characters of class XID_Continue in the other positions.

---

bool is_valid_letter(unicode: int) const 

Returns true if the given code point is a valid letter, i.e. it belongs to the Unicode category "L".

---

bool load_support_data(filename: String) 

Loads optional TextServer database (e.g. ICU break iterators and dictionaries).

Note: This function should be called before any other TextServer functions used, otherwise it won't have any effect.

---

int name_to_tag(name: String) const 

Converts the given readable name of a feature, variation, script, or language to an OpenType tag.

---

String parse_number(number: String, language: String = "") const 

Deprecated: Use TranslationServer.parse_number() instead.

Converts number from the numeral system used in the given language to Western Arabic (0..9).

If language is an empty string, the active locale will be used.

---

Array[Vector3i] parse_structured_text(parser_type: StructuredTextParser, args: Array, text: String) const 

Default implementation of the BiDi algorithm override function.

---

String percent_sign(language: String = "") const 

Deprecated: Use TranslationServer.get_percent_sign() instead.

Returns the percent sign used in the given language.

If language is an empty string, the active locale will be used.

---

bool save_support_data(filename: String) const 

Saves optional TextServer database (e.g. ICU break iterators and dictionaries) to the file.

Note: This function is used by during project export, to include TextServer database.

---

int shaped_get_run_count(shaped: RID) const 

Returns the number of uniform text runs in the buffer.

---

Direction shaped_get_run_direction(shaped: RID, index: int) const 

Returns the direction of the index text run (in visual order).

---

RID shaped_get_run_font_rid(shaped: RID, index: int) const 

Returns the font RID of the index text run (in visual order).

---

int shaped_get_run_font_size(shaped: RID, index: int) const 

Returns the font size of the index text run (in visual order).

---

Vector2i shaped_get_run_glyph_range(shaped: RID, index: int) const 

Returns the glyph range of the index text run (in visual order).

---

String shaped_get_run_language(shaped: RID, index: int) const 

Returns the language of the index text run (in visual order).

---

Variant shaped_get_run_object(shaped: RID, index: int) const 

Returns the embedded object of the index text run (in visual order).

---

Vector2i shaped_get_run_range(shaped: RID, index: int) const 

Returns the source text range of the index text run (in visual order).

---

String shaped_get_run_text(shaped: RID, index: int) const 

Returns the source text of the index text run (in visual order).

---

int shaped_get_span_count(shaped: RID) const 

Returns number of text spans added using shaped_text_add_string() or shaped_text_add_object().

---

Variant shaped_get_span_embedded_object(shaped: RID, index: int) const 

Returns text embedded object key.

---

Variant shaped_get_span_meta(shaped: RID, index: int) const 

Returns text span metadata.

---

Variant shaped_get_span_object(shaped: RID, index: int) const 

Returns the text span embedded object key.

---

String shaped_get_span_text(shaped: RID, index: int) const 

Returns the text span source text.

---

String shaped_get_text(shaped: RID) const 

Returns the text buffer source text, including object replacement characters.

---

void shaped_set_span_update_font(shaped: RID, index: int, fonts: Array[RID], size: int, opentype_features: Dictionary = {}) 

Changes text span font, font size, and OpenType features, without changing the text.

---

bool shaped_text_add_object(shaped: RID, key: Variant, size: Vector2, inline_align: InlineAlignment = 5, length: int = 1, baseline: float = 0.0) 

Adds inline object to the text buffer, key must be unique. In the text, object is represented as length object replacement characters.

---

bool shaped_text_add_string(shaped: RID, text: String, fonts: Array[RID], size: int, opentype_features: Dictionary = {}, language: String = "", meta: Variant = null) 

Adds text span and font to draw it to the text buffer.

---

void shaped_text_clear(rid: RID) 

Clears text buffer (removes text and inline objects).

---

int shaped_text_closest_character_pos(shaped: RID, pos: int) const 

Returns composite character position closest to the pos.

---

void shaped_text_draw(shaped: RID, canvas: RID, pos: Vector2, clip_l: float = -1, clip_r: float = -1, color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const 

Draw shaped text into a canvas item at a given position, with color. pos specifies the leftmost point of the baseline (for horizontal layout) or topmost point of the baseline (for vertical layout). If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

clip_l and clip_r are offsets relative to pos, going to the right in horizontal layout and downward in vertical layout. If clip_l is not negative, glyphs starting before the offset are clipped. If clip_r is not negative, glyphs ending after the offset are clipped.

---

void shaped_text_draw_outline(shaped: RID, canvas: RID, pos: Vector2, clip_l: float = -1, clip_r: float = -1, outline_size: int = 1, color: Color = Color(1, 1, 1, 1), oversampling: float = 0.0) const 

Draw the outline of the shaped text into a canvas item at a given position, with color. pos specifies the leftmost point of the baseline (for horizontal layout) or topmost point of the baseline (for vertical layout). If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

clip_l and clip_r are offsets relative to pos, going to the right in horizontal layout and downward in vertical layout. If clip_l is not negative, glyphs starting before the offset are clipped. If clip_r is not negative, glyphs ending after the offset are clipped.

---

RID shaped_text_duplicate(rid: RID) 

Duplicates shaped text buffer.

---

float shaped_text_fit_to_width(shaped: RID, width: float, justification_flags: BitField[JustificationFlag] = 3) 

Adjusts text width to fit to specified width, returns new text width.

---

float shaped_text_get_ascent(shaped: RID) const 

Returns the text ascent (number of pixels above the baseline for horizontal layout or to the left of baseline for vertical).

Note: Overall ascent can be higher than font ascent, if some glyphs are displaced from the baseline.

---

Dictionary shaped_text_get_carets(shaped: RID, position: int) const 

Returns shapes of the carets corresponding to the character offset position in the text. Returned caret shape is 1 pixel wide rectangle.

---

PackedInt32Array shaped_text_get_character_breaks(shaped: RID) const 

Returns array of the composite character boundaries.

---

int shaped_text_get_custom_ellipsis(shaped: RID) const 

Returns ellipsis character used for text clipping.

---

String shaped_text_get_custom_punctuation(shaped: RID) const 

Returns custom punctuation character list, used for word breaking. If set to empty string, server defaults are used.

---

float shaped_text_get_descent(shaped: RID) const 

Returns the text descent (number of pixels below the baseline for horizontal layout or to the right of baseline for vertical).

Note: Overall descent can be higher than font descent, if some glyphs are displaced from the baseline.

---

Direction shaped_text_get_direction(shaped: RID) const 

Returns direction of the text.

---

Direction shaped_text_get_dominant_direction_in_range(shaped: RID, start: int, end: int) const 

Returns dominant direction of in the range of text.

---

int shaped_text_get_ellipsis_glyph_count(shaped: RID) const 

Returns number of glyphs in the ellipsis.

---

Array[Dictionary] shaped_text_get_ellipsis_glyphs(shaped: RID) const 

Returns array of the glyphs in the ellipsis.

---

int shaped_text_get_ellipsis_pos(shaped: RID) const 

Returns position of the ellipsis.

---

int shaped_text_get_glyph_count(shaped: RID) const 

Returns number of glyphs in the buffer.

---

Array[Dictionary] shaped_text_get_glyphs(shaped: RID) const 

Returns an array of glyphs in the visual order.

---

Vector2 shaped_text_get_grapheme_bounds(shaped: RID, pos: int) const 

Returns composite character's bounds as offsets from the start of the line.

---

Direction shaped_text_get_inferred_direction(shaped: RID) const 

Returns direction of the text, inferred by the BiDi algorithm.

---

PackedInt32Array shaped_text_get_line_breaks(shaped: RID, width: float, start: int = 0, break_flags: BitField[LineBreakFlag] = 3) const 

Breaks text to the lines and returns character ranges for each line.

---

PackedInt32Array shaped_text_get_line_breaks_adv(shaped: RID, width: PackedFloat32Array, start: int = 0, once: bool = true, break_flags: BitField[LineBreakFlag] = 3) const 

Breaks text to the lines and columns. Returns character ranges for each segment.

---

int shaped_text_get_object_glyph(shaped: RID, key: Variant) const 

Returns the glyph index of the inline object.

---

Vector2i shaped_text_get_object_range(shaped: RID, key: Variant) const 

Returns the character range of the inline object.

---

Rect2 shaped_text_get_object_rect(shaped: RID, key: Variant) const 

Returns bounding rectangle of the inline object.

---

Array shaped_text_get_objects(shaped: RID) const 

Returns array of inline objects.

---

Orientation shaped_text_get_orientation(shaped: RID) const 

Returns text orientation.

---

RID shaped_text_get_parent(shaped: RID) const 

Returns the parent buffer from which the substring originates.

---

bool shaped_text_get_preserve_control(shaped: RID) const 

Returns true if text buffer is configured to display control characters.

---

bool shaped_text_get_preserve_invalid(shaped: RID) const 

Returns true if text buffer is configured to display hexadecimal codes in place of invalid characters.

Note: If set to false, nothing is displayed in place of invalid characters.

---

Vector2i shaped_text_get_range(shaped: RID) const 

Returns substring buffer character range in the parent buffer.

---

PackedVector2Array shaped_text_get_selection(shaped: RID, start: int, end: int) const 

Returns selection rectangles for the specified character range.

---

Vector2 shaped_text_get_size(shaped: RID) const 

Returns size of the text.

---

int shaped_text_get_spacing(shaped: RID, spacing: SpacingType) const 

Returns extra spacing added between glyphs or lines in pixels.

---

int shaped_text_get_trim_pos(shaped: RID) const 

Returns the position of the overrun trim.

---

float shaped_text_get_underline_position(shaped: RID) const 

Returns pixel offset of the underline below the baseline.

---

float shaped_text_get_underline_thickness(shaped: RID) const 

Returns thickness of the underline.

---

float shaped_text_get_width(shaped: RID) const 

Returns width (for horizontal layout) or height (for vertical) of the text.

---

PackedInt32Array shaped_text_get_word_breaks(shaped: RID, grapheme_flags: BitField[GraphemeFlag] = 264, skip_grapheme_flags: BitField[GraphemeFlag] = 4) const 

Breaks text into words and returns array of character ranges. Use grapheme_flags to set what characters are used for breaking.

---

bool shaped_text_has_object(shaped: RID, key: Variant) const 

Returns true if an object with key is embedded in this shaped text buffer.

---

bool shaped_text_has_visible_chars(shaped: RID) const 

Returns true if text buffer contains any visible characters.

---

int shaped_text_hit_test_grapheme(shaped: RID, coords: float) const 

Returns grapheme index at the specified pixel offset at the baseline, or -1 if none is found.

---

int shaped_text_hit_test_position(shaped: RID, coords: float) const 

Returns caret character offset at the specified pixel offset at the baseline. This function always returns a valid position.

---

bool shaped_text_is_ready(shaped: RID) const 

Returns true if buffer is successfully shaped.

---

int shaped_text_next_character_pos(shaped: RID, pos: int) const 

Returns composite character end position closest to the pos.

---

int shaped_text_next_grapheme_pos(shaped: RID, pos: int) const 

Returns grapheme end position closest to the pos.

---

void shaped_text_overrun_trim_to_width(shaped: RID, width: float = 0, overrun_trim_flags: BitField[TextOverrunFlag] = 0) 

Trims text if it exceeds the given width.

---

int shaped_text_prev_character_pos(shaped: RID, pos: int) const 

Returns composite character start position closest to the pos.

---

int shaped_text_prev_grapheme_pos(shaped: RID, pos: int) const 

Returns grapheme start position closest to the pos.

---

bool shaped_text_resize_object(shaped: RID, key: Variant, size: Vector2, inline_align: InlineAlignment = 5, baseline: float = 0.0) 

Sets new size and alignment of embedded object.

---

void shaped_text_set_bidi_override(shaped: RID, override: Array) 

Overrides BiDi for the structured text.

Override ranges should cover full source text without overlaps. BiDi algorithm will be used on each range separately.

---

void shaped_text_set_custom_ellipsis(shaped: RID, char: int) 

Sets ellipsis character used for text clipping.

---

void shaped_text_set_custom_punctuation(shaped: RID, punct: String) 

Sets custom punctuation character list, used for word breaking. If set to empty string, server defaults are used.

---

void shaped_text_set_direction(shaped: RID, direction: Direction = 0) 

Sets desired text direction. If set to DIRECTION_AUTO, direction will be detected based on the buffer contents and current locale.

Note: Direction is ignored if server does not support FEATURE_BIDI_LAYOUT feature (supported by TextServerAdvanced).

---

void shaped_text_set_orientation(shaped: RID, orientation: Orientation = 0) 

Sets desired text orientation.

Note: Orientation is ignored if server does not support FEATURE_VERTICAL_LAYOUT feature (supported by TextServerAdvanced).

---

void shaped_text_set_preserve_control(shaped: RID, enabled: bool) 

If set to true text buffer will display control characters.

---

void shaped_text_set_preserve_invalid(shaped: RID, enabled: bool) 

If set to true text buffer will display invalid characters as hexadecimal codes, otherwise nothing is displayed.

---

void shaped_text_set_spacing(shaped: RID, spacing: SpacingType, value: int) 

Sets extra spacing added between glyphs or lines in pixels.

---

bool shaped_text_shape(shaped: RID) 

Shapes buffer if it's not shaped. Returns true if the string is shaped successfully.

Note: It is not necessary to call this function manually, buffer will be shaped automatically as soon as any of its output data is requested.

---

Array[Dictionary] shaped_text_sort_logical(shaped: RID) 

Returns text glyphs in the logical order.

---

RID shaped_text_substr(shaped: RID, start: int, length: int) const 

Returns text buffer for the substring of the text in the shaped text buffer (including inline objects).

---

float shaped_text_tab_align(shaped: RID, tab_stops: PackedFloat32Array) 

Aligns shaped text to the given tab-stops.

---

bool spoof_check(string: String) const 

Returns true if string is likely to be an attempt at confusing the reader.

Note: Always returns false if the server does not support the FEATURE_UNICODE_SECURITY feature.

---

PackedInt32Array string_get_character_breaks(string: String, language: String = "") const 

Returns array of the composite character boundaries.

```gdscript
var ts = TextServerManager.get_primary_interface()
print(ts.string_get_character_breaks("Test ❤️‍🔥 Test")) # Prints [1, 2, 3, 4, 5, 9, 10, 11, 12, 13, 14]
```

---

PackedInt32Array string_get_word_breaks(string: String, language: String = "", chars_per_line: int = 0) const 

Returns an array of the word break boundaries. Elements in the returned array are the offsets of the start and end of words. Therefore the length of the array is always even.

When chars_per_line is greater than zero, line break boundaries are returned instead.

```gdscript
var ts = TextServerManager.get_primary_interface()
# Corresponds to the substrings "The", "Godot", "Engine", and "4".
print(ts.string_get_word_breaks("The Godot Engine, 4")) # Prints [0, 3, 4, 9, 10, 16, 18, 19]
# Corresponds to the substrings "The", "Godot", "Engin", and "e, 4".
print(ts.string_get_word_breaks("The Godot Engine, 4", "en", 5)) # Prints [0, 3, 4, 9, 10, 15, 15, 19]
# Corresponds to the substrings "The Godot" and "Engine, 4".
print(ts.string_get_word_breaks("The Godot Engine, 4", "en", 10)) # Prints [0, 9, 10, 19]
```

---

String string_to_lower(string: String, language: String = "") const 

Returns the string converted to lowercase.

Note: Casing is locale dependent and context sensitive if server support FEATURE_CONTEXT_SENSITIVE_CASE_CONVERSION feature (supported by TextServerAdvanced).

Note: The result may be longer or shorter than the original.

---

String string_to_title(string: String, language: String = "") const 

Returns the string converted to Title Case.

Note: Casing is locale dependent and context sensitive if server support FEATURE_CONTEXT_SENSITIVE_CASE_CONVERSION feature (supported by TextServerAdvanced).

Note: The result may be longer or shorter than the original.

---

String string_to_upper(string: String, language: String = "") const 

Returns the string converted to UPPERCASE.

Note: Casing is locale dependent and context sensitive if server support FEATURE_CONTEXT_SENSITIVE_CASE_CONVERSION feature (supported by TextServerAdvanced).

Note: The result may be longer or shorter than the original.

---

String strip_diacritics(string: String) const 

Strips diacritics from the string.

Note: The result may be longer or shorter than the original.

---

String tag_to_name(tag: int) const 

Converts the given OpenType tag to the readable name of a feature, variation, script, or language.
# TextServerAdvanced

Inherits: TextServerExtension < TextServer < RefCounted < Object

An advanced text server with support for BiDi, complex text layout, and contextual OpenType features. Used in Godot by default.

## Description

An implementation of TextServer that uses HarfBuzz, ICU and SIL Graphite to support BiDi, complex text layouts and contextual OpenType features. This is Godot's default primary TextServer interface.
# TextServerDummy

Inherits: TextServerExtension < TextServer < RefCounted < Object

A dummy text server that can't render text or manage fonts.

## Description

A dummy TextServer interface that doesn't do anything. Useful for freeing up memory when rendering text is not needed, as text servers are resource-intensive. It can also be used for performance comparisons in complex GUIs to check the impact of text rendering.

A dummy text server is always available at the start of a project. Here's how to access it:

```gdscript
var dummy_text_server = TextServerManager.find_interface("Dummy")
if dummy_text_server != null:
    TextServerManager.set_primary_interface(dummy_text_server)
    # If the other text servers are unneeded, they can be removed:
    for i in TextServerManager.get_interface_count():
        var text_server = TextServerManager.get_interface(i)
        if text_server != dummy_text_server:
            TextServerManager.remove_interface(text_server)
```

The command line argument --text-driver Dummy (case-sensitive) can be used to force the "Dummy" TextServer on any project.
# TextServerExtension

Inherits: TextServer < RefCounted < Object

Inherited By: TextServerAdvanced, TextServerDummy, TextServerFallback

Base class for custom TextServer implementations (plugins).

## Description

External TextServer implementations should inherit from this class.

## Methods

void | _cleanup() virtual
RID | _create_font() virtual required
RID | _create_font_linked_variation(font_rid: RID) virtual
RID | _create_shaped_text(direction: Direction, orientation: Orientation) virtual required
void | _draw_hex_code_box(canvas: RID, size: int, pos: Vector2, index: int, color: Color) virtual const
void | _font_clear_glyphs(font_rid: RID, size: Vector2i) virtual required
void | _font_clear_kerning_map(font_rid: RID, size: int) virtual
void | _font_clear_size_cache(font_rid: RID) virtual required
void | _font_clear_system_fallback_cache() virtual
void | _font_clear_textures(font_rid: RID, size: Vector2i) virtual required
void | _font_draw_glyph(font_rid: RID, canvas: RID, size: int, pos: Vector2, index: int, color: Color, oversampling: float) virtual required const
void | _font_draw_glyph_outline(font_rid: RID, canvas: RID, size: int, outline_size: int, pos: Vector2, index: int, color: Color, oversampling: float) virtual required const
FontAntialiasing | _font_get_antialiasing(font_rid: RID) virtual const
float | _font_get_ascent(font_rid: RID, size: int) virtual required const
float | _font_get_baseline_offset(font_rid: RID) virtual const
int | _font_get_char_from_glyph_index(font_rid: RID, size: int, glyph_index: int) virtual required const
float | _font_get_descent(font_rid: RID, size: int) virtual required const
bool | _font_get_disable_embedded_bitmaps(font_rid: RID) virtual const
float | _font_get_embolden(font_rid: RID) virtual const
int | _font_get_face_count(font_rid: RID) virtual const
int | _font_get_face_index(font_rid: RID) virtual const
int | _font_get_fixed_size(font_rid: RID) virtual required const
FixedSizeScaleMode | _font_get_fixed_size_scale_mode(font_rid: RID) virtual required const
bool | _font_get_generate_mipmaps(font_rid: RID) virtual const
float | _font_get_global_oversampling() virtual const
Vector2 | _font_get_glyph_advance(font_rid: RID, size: int, glyph: int) virtual required const
Dictionary | _font_get_glyph_contours(font_rid: RID, size: int, index: int) virtual const
int | _font_get_glyph_index(font_rid: RID, size: int, char: int, variation_selector: int) virtual required const
PackedInt32Array | _font_get_glyph_list(font_rid: RID, size: Vector2i) virtual required const
Vector2 | _font_get_glyph_offset(font_rid: RID, size: Vector2i, glyph: int) virtual required const
Vector2 | _font_get_glyph_size(font_rid: RID, size: Vector2i, glyph: int) virtual required const
int | _font_get_glyph_texture_idx(font_rid: RID, size: Vector2i, glyph: int) virtual required const
RID | _font_get_glyph_texture_rid(font_rid: RID, size: Vector2i, glyph: int) virtual required const
Vector2 | _font_get_glyph_texture_size(font_rid: RID, size: Vector2i, glyph: int) virtual required const
Rect2 | _font_get_glyph_uv_rect(font_rid: RID, size: Vector2i, glyph: int) virtual required const
Hinting | _font_get_hinting(font_rid: RID) virtual const
bool | _font_get_keep_rounding_remainders(font_rid: RID) virtual const
Vector2 | _font_get_kerning(font_rid: RID, size: int, glyph_pair: Vector2i) virtual const
Array[Vector2i] | _font_get_kerning_list(font_rid: RID, size: int) virtual const
bool | _font_get_language_support_override(font_rid: RID, language: String) virtual
PackedStringArray | _font_get_language_support_overrides(font_rid: RID) virtual
int | _font_get_msdf_pixel_range(font_rid: RID) virtual const
int | _font_get_msdf_size(font_rid: RID) virtual const
String | _font_get_name(font_rid: RID) virtual const
Dictionary | _font_get_opentype_feature_overrides(font_rid: RID) virtual const
Dictionary | _font_get_ot_name_strings(font_rid: RID) virtual const
float | _font_get_oversampling(font_rid: RID) virtual const
PackedColorArray | _font_get_palette_colors(font_rid: RID, index: int) virtual const
int | _font_get_palette_count(font_rid: RID) virtual const
PackedColorArray | _font_get_palette_custom_colors(font_rid: RID) virtual const
String | _font_get_palette_name(font_rid: RID, index: int) virtual const
float | _font_get_scale(font_rid: RID, size: int) virtual required const
bool | _font_get_script_support_override(font_rid: RID, script: String) virtual
PackedStringArray | _font_get_script_support_overrides(font_rid: RID) virtual
Array[Dictionary] | _font_get_size_cache_info(font_rid: RID) virtual const
Array[Vector2i] | _font_get_size_cache_list(font_rid: RID) virtual required const
int | _font_get_spacing(font_rid: RID, spacing: SpacingType) virtual const
int | _font_get_stretch(font_rid: RID) virtual const
BitField[FontStyle] | _font_get_style(font_rid: RID) virtual const
String | _font_get_style_name(font_rid: RID) virtual const
SubpixelPositioning | _font_get_subpixel_positioning(font_rid: RID) virtual const
String | _font_get_supported_chars(font_rid: RID) virtual required const
PackedInt32Array | _font_get_supported_glyphs(font_rid: RID) virtual required const
int | _font_get_texture_count(font_rid: RID, size: Vector2i) virtual required const
Image | _font_get_texture_image(font_rid: RID, size: Vector2i, texture_index: int) virtual required const
PackedInt32Array | _font_get_texture_offsets(font_rid: RID, size: Vector2i, texture_index: int) virtual const
Transform2D | _font_get_transform(font_rid: RID) virtual const
float | _font_get_underline_position(font_rid: RID, size: int) virtual required const
float | _font_get_underline_thickness(font_rid: RID, size: int) virtual required const
int | _font_get_used_palette(font_rid: RID) virtual const
Dictionary | _font_get_variation_coordinates(font_rid: RID) virtual const
int | _font_get_weight(font_rid: RID) virtual const
bool | _font_has_char(font_rid: RID, char: int) virtual required const
bool | _font_is_allow_system_fallback(font_rid: RID) virtual const
bool | _font_is_force_autohinter(font_rid: RID) virtual const
bool | _font_is_language_supported(font_rid: RID, language: String) virtual const
bool | _font_is_modulate_color_glyphs(font_rid: RID) virtual const
bool | _font_is_multichannel_signed_distance_field(font_rid: RID) virtual const
bool | _font_is_script_supported(font_rid: RID, script: String) virtual const
void | _font_remove_glyph(font_rid: RID, size: Vector2i, glyph: int) virtual required
void | _font_remove_kerning(font_rid: RID, size: int, glyph_pair: Vector2i) virtual
void | _font_remove_language_support_override(font_rid: RID, language: String) virtual
void | _font_remove_script_support_override(font_rid: RID, script: String) virtual
void | _font_remove_size_cache(font_rid: RID, size: Vector2i) virtual required
void | _font_remove_texture(font_rid: RID, size: Vector2i, texture_index: int) virtual required
void | _font_render_glyph(font_rid: RID, size: Vector2i, index: int) virtual
void | _font_render_range(font_rid: RID, size: Vector2i, start: int, end: int) virtual
void | _font_set_allow_system_fallback(font_rid: RID, allow_system_fallback: bool) virtual
void | _font_set_antialiasing(font_rid: RID, antialiasing: FontAntialiasing) virtual
void | _font_set_ascent(font_rid: RID, size: int, ascent: float) virtual required
void | _font_set_baseline_offset(font_rid: RID, baseline_offset: float) virtual
void | _font_set_data(font_rid: RID, data: PackedByteArray) virtual
void | _font_set_data_ptr(font_rid: RID, data_ptr: const uint8_t*, data_size: int) virtual
void | _font_set_descent(font_rid: RID, size: int, descent: float) virtual required
void | _font_set_disable_embedded_bitmaps(font_rid: RID, disable_embedded_bitmaps: bool) virtual
void | _font_set_embolden(font_rid: RID, strength: float) virtual
void | _font_set_face_index(font_rid: RID, face_index: int) virtual
void | _font_set_fixed_size(font_rid: RID, fixed_size: int) virtual required
void | _font_set_fixed_size_scale_mode(font_rid: RID, fixed_size_scale_mode: FixedSizeScaleMode) virtual required
void | _font_set_force_autohinter(font_rid: RID, force_autohinter: bool) virtual
void | _font_set_generate_mipmaps(font_rid: RID, generate_mipmaps: bool) virtual
void | _font_set_global_oversampling(oversampling: float) virtual
void | _font_set_glyph_advance(font_rid: RID, size: int, glyph: int, advance: Vector2) virtual required
void | _font_set_glyph_offset(font_rid: RID, size: Vector2i, glyph: int, offset: Vector2) virtual required
void | _font_set_glyph_size(font_rid: RID, size: Vector2i, glyph: int, gl_size: Vector2) virtual required
void | _font_set_glyph_texture_idx(font_rid: RID, size: Vector2i, glyph: int, texture_idx: int) virtual required
void | _font_set_glyph_uv_rect(font_rid: RID, size: Vector2i, glyph: int, uv_rect: Rect2) virtual required
void | _font_set_hinting(font_rid: RID, hinting: Hinting) virtual
void | _font_set_keep_rounding_remainders(font_rid: RID, keep_rounding_remainders: bool) virtual
void | _font_set_kerning(font_rid: RID, size: int, glyph_pair: Vector2i, kerning: Vector2) virtual
void | _font_set_language_support_override(font_rid: RID, language: String, supported: bool) virtual
void | _font_set_modulate_color_glyphs(font_rid: RID, modulate: bool) virtual
void | _font_set_msdf_pixel_range(font_rid: RID, msdf_pixel_range: int) virtual
void | _font_set_msdf_size(font_rid: RID, msdf_size: int) virtual
void | _font_set_multichannel_signed_distance_field(font_rid: RID, msdf: bool) virtual
void | _font_set_name(font_rid: RID, name: String) virtual
void | _font_set_opentype_feature_overrides(font_rid: RID, overrides: Dictionary) virtual
void | _font_set_oversampling(font_rid: RID, oversampling: float) virtual
void | _font_set_palette_custom_colors(font_rid: RID, colors: PackedColorArray) virtual
void | _font_set_scale(font_rid: RID, size: int, scale: float) virtual required
void | _font_set_script_support_override(font_rid: RID, script: String, supported: bool) virtual
void | _font_set_spacing(font_rid: RID, spacing: SpacingType, value: int) virtual
void | _font_set_stretch(font_rid: RID, stretch: int) virtual
void | _font_set_style(font_rid: RID, style: BitField[FontStyle]) virtual
void | _font_set_style_name(font_rid: RID, name_style: String) virtual
void | _font_set_subpixel_positioning(font_rid: RID, subpixel_positioning: SubpixelPositioning) virtual
void | _font_set_texture_image(font_rid: RID, size: Vector2i, texture_index: int, image: Image) virtual required
void | _font_set_texture_offsets(font_rid: RID, size: Vector2i, texture_index: int, offset: PackedInt32Array) virtual
void | _font_set_transform(font_rid: RID, transform: Transform2D) virtual
void | _font_set_underline_position(font_rid: RID, size: int, underline_position: float) virtual required
void | _font_set_underline_thickness(font_rid: RID, size: int, underline_thickness: float) virtual required
void | _font_set_used_palette(font_rid: RID, index: int) virtual
void | _font_set_variation_coordinates(font_rid: RID, variation_coordinates: Dictionary) virtual
void | _font_set_weight(font_rid: RID, weight: int) virtual
Dictionary | _font_supported_feature_list(font_rid: RID) virtual const
Dictionary | _font_supported_variation_list(font_rid: RID) virtual const
String | _format_number(number: String, language: String) virtual const
void | _free_rid(rid: RID) virtual required
int | _get_features() virtual required const
Vector2 | _get_hex_code_box_size(size: int, index: int) virtual const
String | _get_name() virtual required const
PackedByteArray | _get_support_data() virtual const
String | _get_support_data_filename() virtual const
String | _get_support_data_info() virtual const
bool | _has(rid: RID) virtual required
bool | _has_feature(feature: Feature) virtual required const
int | _is_confusable(string: String, dict: PackedStringArray) virtual const
bool | _is_locale_right_to_left(locale: String) virtual const
bool | _is_locale_using_support_data(locale: String) virtual const
bool | _is_valid_identifier(string: String) virtual const
bool | _is_valid_letter(unicode: int) virtual const
bool | _load_support_data(filename: String) virtual
int | _name_to_tag(name: String) virtual const
String | _parse_number(number: String, language: String) virtual const
Array[Vector3i] | _parse_structured_text(parser_type: StructuredTextParser, args: Array, text: String) virtual const
String | _percent_sign(language: String) virtual const
void | _reference_oversampling_level(oversampling: float) virtual
bool | _save_support_data(filename: String) virtual const
int | _shaped_get_run_count(shaped: RID) virtual const
Direction | _shaped_get_run_direction(shaped: RID, index: int) virtual const
RID | _shaped_get_run_font_rid(shaped: RID, index: int) virtual const
int | _shaped_get_run_font_size(shaped: RID, index: int) virtual const
Vector2i | _shaped_get_run_glyph_range(shaped: RID, index: int) virtual const
String | _shaped_get_run_language(shaped: RID, index: int) virtual const
Variant | _shaped_get_run_object(shaped: RID, index: int) virtual const
Vector2i | _shaped_get_run_range(shaped: RID, index: int) virtual const
String | _shaped_get_run_text(shaped: RID, index: int) virtual const
int | _shaped_get_span_count(shaped: RID) virtual required const
Variant | _shaped_get_span_embedded_object(shaped: RID, index: int) virtual required const
Variant | _shaped_get_span_meta(shaped: RID, index: int) virtual required const
Variant | _shaped_get_span_object(shaped: RID, index: int) virtual required const
String | _shaped_get_span_text(shaped: RID, index: int) virtual required const
String | _shaped_get_text(shaped: RID) virtual required const
void | _shaped_set_span_update_font(shaped: RID, index: int, fonts: Array[RID], size: int, opentype_features: Dictionary) virtual required
bool | _shaped_text_add_object(shaped: RID, key: Variant, size: Vector2, inline_align: InlineAlignment, length: int, baseline: float) virtual required
bool | _shaped_text_add_string(shaped: RID, text: String, fonts: Array[RID], size: int, opentype_features: Dictionary, language: String, meta: Variant) virtual required
void | _shaped_text_clear(shaped: RID) virtual required
int | _shaped_text_closest_character_pos(shaped: RID, pos: int) virtual const
void | _shaped_text_draw(shaped: RID, canvas: RID, pos: Vector2, clip_l: float, clip_r: float, color: Color, oversampling: float) virtual const
void | _shaped_text_draw_outline(shaped: RID, canvas: RID, pos: Vector2, clip_l: float, clip_r: float, outline_size: int, color: Color, oversampling: float) virtual const
RID | _shaped_text_duplicate(shaped: RID) virtual required
float | _shaped_text_fit_to_width(shaped: RID, width: float, justification_flags: BitField[JustificationFlag]) virtual
float | _shaped_text_get_ascent(shaped: RID) virtual required const
void | _shaped_text_get_carets(shaped: RID, position: int, r_caret: CaretInfo*) virtual const
PackedInt32Array | _shaped_text_get_character_breaks(shaped: RID) virtual const
int | _shaped_text_get_custom_ellipsis(shaped: RID) virtual const
String | _shaped_text_get_custom_punctuation(shaped: RID) virtual const
float | _shaped_text_get_descent(shaped: RID) virtual required const
Direction | _shaped_text_get_direction(shaped: RID) virtual const
int | _shaped_text_get_dominant_direction_in_range(shaped: RID, start: int, end: int) virtual const
int | _shaped_text_get_ellipsis_glyph_count(shaped: RID) virtual required const
const Glyph* | _shaped_text_get_ellipsis_glyphs(shaped: RID) virtual required const
int | _shaped_text_get_ellipsis_pos(shaped: RID) virtual required const
int | _shaped_text_get_glyph_count(shaped: RID) virtual required const
const Glyph* | _shaped_text_get_glyphs(shaped: RID) virtual required const
Vector2 | _shaped_text_get_grapheme_bounds(shaped: RID, pos: int) virtual const
Direction | _shaped_text_get_inferred_direction(shaped: RID) virtual const
PackedInt32Array | _shaped_text_get_line_breaks(shaped: RID, width: float, start: int, break_flags: BitField[LineBreakFlag]) virtual const
PackedInt32Array | _shaped_text_get_line_breaks_adv(shaped: RID, width: PackedFloat32Array, start: int, once: bool, break_flags: BitField[LineBreakFlag]) virtual const
int | _shaped_text_get_object_glyph(shaped: RID, key: Variant) virtual required const
Vector2i | _shaped_text_get_object_range(shaped: RID, key: Variant) virtual required const
Rect2 | _shaped_text_get_object_rect(shaped: RID, key: Variant) virtual required const
Array | _shaped_text_get_objects(shaped: RID) virtual required const
Orientation | _shaped_text_get_orientation(shaped: RID) virtual const
RID | _shaped_text_get_parent(shaped: RID) virtual required const
bool | _shaped_text_get_preserve_control(shaped: RID) virtual const
bool | _shaped_text_get_preserve_invalid(shaped: RID) virtual const
Vector2i | _shaped_text_get_range(shaped: RID) virtual required const
PackedVector2Array | _shaped_text_get_selection(shaped: RID, start: int, end: int) virtual const
Vector2 | _shaped_text_get_size(shaped: RID) virtual required const
int | _shaped_text_get_spacing(shaped: RID, spacing: SpacingType) virtual const
int | _shaped_text_get_trim_pos(shaped: RID) virtual required const
float | _shaped_text_get_underline_position(shaped: RID) virtual required const
float | _shaped_text_get_underline_thickness(shaped: RID) virtual required const
float | _shaped_text_get_width(shaped: RID) virtual required const
PackedInt32Array | _shaped_text_get_word_breaks(shaped: RID, grapheme_flags: BitField[GraphemeFlag], skip_grapheme_flags: BitField[GraphemeFlag]) virtual const
bool | _shaped_text_has_object(shaped: RID, key: Variant) virtual required const
int | _shaped_text_hit_test_grapheme(shaped: RID, coord: float) virtual const
int | _shaped_text_hit_test_position(shaped: RID, coord: float) virtual const
bool | _shaped_text_is_ready(shaped: RID) virtual required const
int | _shaped_text_next_character_pos(shaped: RID, pos: int) virtual const
int | _shaped_text_next_grapheme_pos(shaped: RID, pos: int) virtual const
void | _shaped_text_overrun_trim_to_width(shaped: RID, width: float, trim_flags: BitField[TextOverrunFlag]) virtual
int | _shaped_text_prev_character_pos(shaped: RID, pos: int) virtual const
int | _shaped_text_prev_grapheme_pos(shaped: RID, pos: int) virtual const
bool | _shaped_text_resize_object(shaped: RID, key: Variant, size: Vector2, inline_align: InlineAlignment, baseline: float) virtual required
void | _shaped_text_set_bidi_override(shaped: RID, override: Array) virtual
void | _shaped_text_set_custom_ellipsis(shaped: RID, char: int) virtual
void | _shaped_text_set_custom_punctuation(shaped: RID, punct: String) virtual
void | _shaped_text_set_direction(shaped: RID, direction: Direction) virtual
void | _shaped_text_set_orientation(shaped: RID, orientation: Orientation) virtual
void | _shaped_text_set_preserve_control(shaped: RID, enabled: bool) virtual
void | _shaped_text_set_preserve_invalid(shaped: RID, enabled: bool) virtual
void | _shaped_text_set_spacing(shaped: RID, spacing: SpacingType, value: int) virtual
bool | _shaped_text_shape(shaped: RID) virtual required
const Glyph* | _shaped_text_sort_logical(shaped: RID) virtual required
RID | _shaped_text_substr(shaped: RID, start: int, length: int) virtual required const
float | _shaped_text_tab_align(shaped: RID, tab_stops: PackedFloat32Array) virtual
bool | _shaped_text_update_breaks(shaped: RID) virtual
bool | _shaped_text_update_justification_ops(shaped: RID) virtual
bool | _spoof_check(string: String) virtual const
PackedInt32Array | _string_get_character_breaks(string: String, language: String) virtual const
PackedInt32Array | _string_get_word_breaks(string: String, language: String, chars_per_line: int) virtual const
String | _string_to_lower(string: String, language: String) virtual const
String | _string_to_title(string: String, language: String) virtual const
String | _string_to_upper(string: String, language: String) virtual const
String | _strip_diacritics(string: String) virtual const
String | _tag_to_name(tag: int) virtual const
void | _unreference_oversampling_level(oversampling: float) virtual

---

## Method Descriptions

void _cleanup() virtual 

This method is called before text server is unregistered.

---

RID _create_font() virtual required 

Creates a new, empty font cache entry resource.

---

RID _create_font_linked_variation(font_rid: RID) virtual 

Optional, implement if font supports extra spacing or baseline offset.

Creates a new variation existing font which is reusing the same glyph cache and font data.

---

RID _create_shaped_text(direction: Direction, orientation: Orientation) virtual required 

Creates a new buffer for complex text layout, with the given direction and orientation.

---

void _draw_hex_code_box(canvas: RID, size: int, pos: Vector2, index: int, color: Color) virtual const 

Draws box displaying character hexadecimal code.

---

void _font_clear_glyphs(font_rid: RID, size: Vector2i) virtual required 

Removes all rendered glyph information from the cache entry.

---

void _font_clear_kerning_map(font_rid: RID, size: int) virtual 

Removes all kerning overrides.

---

void _font_clear_size_cache(font_rid: RID) virtual required 

Removes all font sizes from the cache entry.

---

void _font_clear_system_fallback_cache() virtual 

Frees all automatically loaded system fonts.

---

void _font_clear_textures(font_rid: RID, size: Vector2i) virtual required 

Removes all textures from font cache entry.

---

void _font_draw_glyph(font_rid: RID, canvas: RID, size: int, pos: Vector2, index: int, color: Color, oversampling: float) virtual required const 

Draws single glyph into a canvas item at the position, using font_rid at the size size. If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

---

void _font_draw_glyph_outline(font_rid: RID, canvas: RID, size: int, outline_size: int, pos: Vector2, index: int, color: Color, oversampling: float) virtual required const 

Draws single glyph outline of size outline_size into a canvas item at the position, using font_rid at the size size. If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

---

FontAntialiasing _font_get_antialiasing(font_rid: RID) virtual const 

Returns font anti-aliasing mode.

---

float _font_get_ascent(font_rid: RID, size: int) virtual required const 

Returns the font ascent (number of pixels above the baseline).

---

float _font_get_baseline_offset(font_rid: RID) virtual const 

Returns extra baseline offset (as a fraction of font height).

---

int _font_get_char_from_glyph_index(font_rid: RID, size: int, glyph_index: int) virtual required const 

Returns character code associated with glyph_index, or 0 if glyph_index is invalid.

---

float _font_get_descent(font_rid: RID, size: int) virtual required const 

Returns the font descent (number of pixels below the baseline).

---

bool _font_get_disable_embedded_bitmaps(font_rid: RID) virtual const 

Returns whether the font's embedded bitmap loading is disabled.

---

float _font_get_embolden(font_rid: RID) virtual const 

Returns font embolden strength.

---

int _font_get_face_count(font_rid: RID) virtual const 

Returns number of faces in the TrueType / OpenType collection.

---

int _font_get_face_index(font_rid: RID) virtual const 

Returns an active face index in the TrueType / OpenType collection.

---

int _font_get_fixed_size(font_rid: RID) virtual required const 

Returns bitmap font fixed size.

---

FixedSizeScaleMode _font_get_fixed_size_scale_mode(font_rid: RID) virtual required const 

Returns bitmap font scaling mode.

---

bool _font_get_generate_mipmaps(font_rid: RID) virtual const 

Returns true if font texture mipmap generation is enabled.

---

float _font_get_global_oversampling() virtual const 

Returns the font oversampling factor, shared by all fonts in the TextServer.

---

Vector2 _font_get_glyph_advance(font_rid: RID, size: int, glyph: int) virtual required const 

Returns glyph advance (offset of the next glyph).

---

Dictionary _font_get_glyph_contours(font_rid: RID, size: int, index: int) virtual const 

Returns outline contours of the glyph.

---

int _font_get_glyph_index(font_rid: RID, size: int, char: int, variation_selector: int) virtual required const 

Returns the glyph index of a char, optionally modified by the variation_selector.

---

PackedInt32Array _font_get_glyph_list(font_rid: RID, size: Vector2i) virtual required const 

Returns list of rendered glyphs in the cache entry.

---

Vector2 _font_get_glyph_offset(font_rid: RID, size: Vector2i, glyph: int) virtual required const 

Returns glyph offset from the baseline.

---

Vector2 _font_get_glyph_size(font_rid: RID, size: Vector2i, glyph: int) virtual required const 

Returns size of the glyph.

---

int _font_get_glyph_texture_idx(font_rid: RID, size: Vector2i, glyph: int) virtual required const 

Returns index of the cache texture containing the glyph.

---

RID _font_get_glyph_texture_rid(font_rid: RID, size: Vector2i, glyph: int) virtual required const 

Returns resource ID of the cache texture containing the glyph.

---

Vector2 _font_get_glyph_texture_size(font_rid: RID, size: Vector2i, glyph: int) virtual required const 

Returns size of the cache texture containing the glyph.

---

Rect2 _font_get_glyph_uv_rect(font_rid: RID, size: Vector2i, glyph: int) virtual required const 

Returns rectangle in the cache texture containing the glyph.

---

Hinting _font_get_hinting(font_rid: RID) virtual const 

Returns the font hinting mode. Used by dynamic fonts only.

---

bool _font_get_keep_rounding_remainders(font_rid: RID) virtual const 

Returns glyph position rounding behavior. If set to true, when aligning glyphs to the pixel boundaries rounding remainders are accumulated to ensure more uniform glyph distribution. This setting has no effect if subpixel positioning is enabled.

---

Vector2 _font_get_kerning(font_rid: RID, size: int, glyph_pair: Vector2i) virtual const 

Returns kerning for the pair of glyphs.

---

Array[Vector2i] _font_get_kerning_list(font_rid: RID, size: int) virtual const 

Returns list of the kerning overrides.

---

bool _font_get_language_support_override(font_rid: RID, language: String) virtual 

Returns true if support override is enabled for the language.

---

PackedStringArray _font_get_language_support_overrides(font_rid: RID) virtual 

Returns list of language support overrides.

---

int _font_get_msdf_pixel_range(font_rid: RID) virtual const 

Returns the width of the range around the shape between the minimum and maximum representable signed distance.

---

int _font_get_msdf_size(font_rid: RID) virtual const 

Returns source font size used to generate MSDF textures.

---

String _font_get_name(font_rid: RID) virtual const 

Returns font family name.

---

Dictionary _font_get_opentype_feature_overrides(font_rid: RID) virtual const 

Returns font OpenType feature set override.

---

Dictionary _font_get_ot_name_strings(font_rid: RID) virtual const 

Returns Dictionary with OpenType font name strings (localized font names, version, description, license information, sample text, etc.).

---

float _font_get_oversampling(font_rid: RID) virtual const 

Returns oversampling factor override. If set to a positive value, overrides the oversampling factor of the viewport this font is used in. See Viewport.oversampling. This value doesn't override the oversampling parameter of draw_* methods. Used by dynamic fonts only.

---

PackedColorArray _font_get_palette_colors(font_rid: RID, index: int) virtual const 

Returns the array in the predefined color palette at index. Palette contains all colors used to render font glyphs. Each palette has the same number of colors. Colors can be overridden using _font_set_palette_custom_colors().

---

int _font_get_palette_count(font_rid: RID) virtual const 

Returns the number of predefined color palettes. Palette contains all colors used to render font glyphs. Each palette has the same number of colors.

---

PackedColorArray _font_get_palette_custom_colors(font_rid: RID) virtual const 

Returns array of custom colors to override predefined palette.

---

String _font_get_palette_name(font_rid: RID, index: int) virtual const 

Returns the name of the predefined color palette at index. Palette contains all colors used to render font glyphs. Each palette has the same number of colors.

---

float _font_get_scale(font_rid: RID, size: int) virtual required const 

Returns scaling factor of the color bitmap font.

---

bool _font_get_script_support_override(font_rid: RID, script: String) virtual 

Returns true if support override is enabled for the script.

---

PackedStringArray _font_get_script_support_overrides(font_rid: RID) virtual 

Returns list of script support overrides.

---

Array[Dictionary] _font_get_size_cache_info(font_rid: RID) virtual const 

Returns font cache information, each entry contains the following fields: Vector2i size_px - font size in pixels, float viewport_oversampling - viewport oversampling factor, int glyphs - number of rendered glyphs, int textures - number of used textures, int textures_size - size of texture data in bytes.

---

Array[Vector2i] _font_get_size_cache_list(font_rid: RID) virtual required const 

Returns list of the font sizes in the cache. Each size is Vector2i with font size and outline size.

---

int _font_get_spacing(font_rid: RID, spacing: SpacingType) virtual const 

Returns the spacing for spacing in pixels (not relative to the font size).

---

int _font_get_stretch(font_rid: RID) virtual const 

Returns font stretch amount, compared to a normal width. A percentage value between 50% and 200%.

---

BitField[FontStyle] _font_get_style(font_rid: RID) virtual const 

Returns font style flags.

---

String _font_get_style_name(font_rid: RID) virtual const 

Returns font style name.

---

SubpixelPositioning _font_get_subpixel_positioning(font_rid: RID) virtual const 

Returns font subpixel glyph positioning mode.

---

String _font_get_supported_chars(font_rid: RID) virtual required const 

Returns a string containing all the characters available in the font.

---

PackedInt32Array _font_get_supported_glyphs(font_rid: RID) virtual required const 

Returns an array containing all glyph indices in the font.

---

int _font_get_texture_count(font_rid: RID, size: Vector2i) virtual required const 

Returns number of textures used by font cache entry.

---

Image _font_get_texture_image(font_rid: RID, size: Vector2i, texture_index: int) virtual required const 

Returns font cache texture image data.

---

PackedInt32Array _font_get_texture_offsets(font_rid: RID, size: Vector2i, texture_index: int) virtual const 

Returns array containing glyph packing data.

---

Transform2D _font_get_transform(font_rid: RID) virtual const 

Returns 2D transform applied to the font outlines.

---

float _font_get_underline_position(font_rid: RID, size: int) virtual required const 

Returns pixel offset of the underline below the baseline.

---

float _font_get_underline_thickness(font_rid: RID, size: int) virtual required const 

Returns thickness of the underline in pixels.

---

int _font_get_used_palette(font_rid: RID) virtual const 

Returns used palette index.

---

Dictionary _font_get_variation_coordinates(font_rid: RID) virtual const 

Returns variation coordinates for the specified font cache entry.

---

int _font_get_weight(font_rid: RID) virtual const 

Returns weight (boldness) of the font. A value in the 100...999 range, normal font weight is 400, bold font weight is 700.

---

bool _font_has_char(font_rid: RID, char: int) virtual required const 

Returns true if a Unicode char is available in the font.

---

bool _font_is_allow_system_fallback(font_rid: RID) virtual const 

Returns true if system fonts can be automatically used as fallbacks.

---

bool _font_is_force_autohinter(font_rid: RID) virtual const 

Returns true if auto-hinting is supported and preferred over font built-in hinting.

---

bool _font_is_language_supported(font_rid: RID, language: String) virtual const 

Returns true if the font supports the given language (as a ISO 639 [https://en.wikipedia.org/wiki/ISO_639-1] code).

---

bool _font_is_modulate_color_glyphs(font_rid: RID) virtual const 

Returns true if color modulation is applied when drawing the font's colored glyphs.

---

bool _font_is_multichannel_signed_distance_field(font_rid: RID) virtual const 

Returns true if glyphs of all sizes are rendered using single multichannel signed distance field generated from the dynamic font vector data.

---

bool _font_is_script_supported(font_rid: RID, script: String) virtual const 

Returns true if the font supports the given script (as a ISO 15924 [https://en.wikipedia.org/wiki/ISO_15924] code).

---

void _font_remove_glyph(font_rid: RID, size: Vector2i, glyph: int) virtual required 

Removes specified rendered glyph information from the cache entry.

---

void _font_remove_kerning(font_rid: RID, size: int, glyph_pair: Vector2i) virtual 

Removes kerning override for the pair of glyphs.

---

void _font_remove_language_support_override(font_rid: RID, language: String) virtual 

Remove language support override.

---

void _font_remove_script_support_override(font_rid: RID, script: String) virtual 

Removes script support override.

---

void _font_remove_size_cache(font_rid: RID, size: Vector2i) virtual required 

Removes specified font size from the cache entry.

---

void _font_remove_texture(font_rid: RID, size: Vector2i, texture_index: int) virtual required 

Removes specified texture from the cache entry.

---

void _font_render_glyph(font_rid: RID, size: Vector2i, index: int) virtual 

Renders specified glyph to the font cache texture.

---

void _font_render_range(font_rid: RID, size: Vector2i, start: int, end: int) virtual 

Renders the range of characters to the font cache texture.

---

void _font_set_allow_system_fallback(font_rid: RID, allow_system_fallback: bool) virtual 

If set to true, system fonts can be automatically used as fallbacks.

---

void _font_set_antialiasing(font_rid: RID, antialiasing: FontAntialiasing) virtual 

Sets font anti-aliasing mode.

---

void _font_set_ascent(font_rid: RID, size: int, ascent: float) virtual required 

Sets the font ascent (number of pixels above the baseline).

---

void _font_set_baseline_offset(font_rid: RID, baseline_offset: float) virtual 

Sets extra baseline offset (as a fraction of font height).

---

void _font_set_data(font_rid: RID, data: PackedByteArray) virtual 

Sets font source data, e.g contents of the dynamic font source file.

---

void _font_set_data_ptr(font_rid: RID, data_ptr: const uint8_t*, data_size: int) virtual 

Sets pointer to the font source data, e.g contents of the dynamic font source file.

---

void _font_set_descent(font_rid: RID, size: int, descent: float) virtual required 

Sets the font descent (number of pixels below the baseline).

---

void _font_set_disable_embedded_bitmaps(font_rid: RID, disable_embedded_bitmaps: bool) virtual 

If set to true, embedded font bitmap loading is disabled.

---

void _font_set_embolden(font_rid: RID, strength: float) virtual 

Sets font embolden strength. If strength is not equal to zero, emboldens the font outlines. Negative values reduce the outline thickness.

---

void _font_set_face_index(font_rid: RID, face_index: int) virtual 

Sets an active face index in the TrueType / OpenType collection.

---

void _font_set_fixed_size(font_rid: RID, fixed_size: int) virtual required 

Sets bitmap font fixed size. If set to value greater than zero, same cache entry will be used for all font sizes.

---

void _font_set_fixed_size_scale_mode(font_rid: RID, fixed_size_scale_mode: FixedSizeScaleMode) virtual required 

Sets bitmap font scaling mode. This property is used only if fixed_size is greater than zero.

---

void _font_set_force_autohinter(font_rid: RID, force_autohinter: bool) virtual 

If set to true auto-hinting is preferred over font built-in hinting.

---

void _font_set_generate_mipmaps(font_rid: RID, generate_mipmaps: bool) virtual 

If set to true font texture mipmap generation is enabled.

---

void _font_set_global_oversampling(oversampling: float) virtual 

Sets oversampling factor, shared by all font in the TextServer.

---

void _font_set_glyph_advance(font_rid: RID, size: int, glyph: int, advance: Vector2) virtual required 

Sets glyph advance (offset of the next glyph).

---

void _font_set_glyph_offset(font_rid: RID, size: Vector2i, glyph: int, offset: Vector2) virtual required 

Sets glyph offset from the baseline.

---

void _font_set_glyph_size(font_rid: RID, size: Vector2i, glyph: int, gl_size: Vector2) virtual required 

Sets size of the glyph.

---

void _font_set_glyph_texture_idx(font_rid: RID, size: Vector2i, glyph: int, texture_idx: int) virtual required 

Sets index of the cache texture containing the glyph.

---

void _font_set_glyph_uv_rect(font_rid: RID, size: Vector2i, glyph: int, uv_rect: Rect2) virtual required 

Sets rectangle in the cache texture containing the glyph.

---

void _font_set_hinting(font_rid: RID, hinting: Hinting) virtual 

Sets font hinting mode. Used by dynamic fonts only.

---

void _font_set_keep_rounding_remainders(font_rid: RID, keep_rounding_remainders: bool) virtual 

Sets glyph position rounding behavior. If set to true, when aligning glyphs to the pixel boundaries rounding remainders are accumulated to ensure more uniform glyph distribution. This setting has no effect if subpixel positioning is enabled.

---

void _font_set_kerning(font_rid: RID, size: int, glyph_pair: Vector2i, kerning: Vector2) virtual 

Sets kerning for the pair of glyphs.

---

void _font_set_language_support_override(font_rid: RID, language: String, supported: bool) virtual 

Adds override for _font_is_language_supported().

---

void _font_set_modulate_color_glyphs(font_rid: RID, modulate: bool) virtual 

If set to true, color modulation is applied when drawing colored glyphs, otherwise it's applied to the monochrome glyphs only.

---

void _font_set_msdf_pixel_range(font_rid: RID, msdf_pixel_range: int) virtual 

Sets the width of the range around the shape between the minimum and maximum representable signed distance.

---

void _font_set_msdf_size(font_rid: RID, msdf_size: int) virtual 

Sets source font size used to generate MSDF textures.

---

void _font_set_multichannel_signed_distance_field(font_rid: RID, msdf: bool) virtual 

If set to true, glyphs of all sizes are rendered using single multichannel signed distance field generated from the dynamic font vector data. MSDF rendering allows displaying the font at any scaling factor without blurriness, and without incurring a CPU cost when the font size changes (since the font no longer needs to be rasterized on the CPU). As a downside, font hinting is not available with MSDF. The lack of font hinting may result in less crisp and less readable fonts at small sizes.

---

void _font_set_name(font_rid: RID, name: String) virtual 

Sets the font family name.

---

void _font_set_opentype_feature_overrides(font_rid: RID, overrides: Dictionary) virtual 

Sets font OpenType feature set override.

---

void _font_set_oversampling(font_rid: RID, oversampling: float) virtual 

If set to a positive value, overrides the oversampling factor of the viewport this font is used in. See Viewport.oversampling. This value doesn't override the oversampling parameter of draw_* methods. Used by dynamic fonts only.

---

void _font_set_palette_custom_colors(font_rid: RID, colors: PackedColorArray) virtual 

Sets array of custom colors to override predefined palette. Set to empty array to reset overrides. Use Color(0, 0, 0, 0), to keep predefined palette color at specific position.

---

void _font_set_scale(font_rid: RID, size: int, scale: float) virtual required 

Sets scaling factor of the color bitmap font.

---

void _font_set_script_support_override(font_rid: RID, script: String, supported: bool) virtual 

Adds override for _font_is_script_supported().

---

void _font_set_spacing(font_rid: RID, spacing: SpacingType, value: int) virtual 

Sets the spacing for spacing to value in pixels (not relative to the font size).

---

void _font_set_stretch(font_rid: RID, stretch: int) virtual 

Sets font stretch amount, compared to a normal width. A percentage value between 50% and 200%.

---

void _font_set_style(font_rid: RID, style: BitField[FontStyle]) virtual 

Sets the font style flags.

---

void _font_set_style_name(font_rid: RID, name_style: String) virtual 

Sets the font style name.

---

void _font_set_subpixel_positioning(font_rid: RID, subpixel_positioning: SubpixelPositioning) virtual 

Sets font subpixel glyph positioning mode.

---

void _font_set_texture_image(font_rid: RID, size: Vector2i, texture_index: int, image: Image) virtual required 

Sets font cache texture image data.

---

void _font_set_texture_offsets(font_rid: RID, size: Vector2i, texture_index: int, offset: PackedInt32Array) virtual 

Sets array containing glyph packing data.

---

void _font_set_transform(font_rid: RID, transform: Transform2D) virtual 

Sets 2D transform, applied to the font outlines, can be used for slanting, flipping, and rotating glyphs.

---

void _font_set_underline_position(font_rid: RID, size: int, underline_position: float) virtual required 

Sets pixel offset of the underline below the baseline.

---

void _font_set_underline_thickness(font_rid: RID, size: int, underline_thickness: float) virtual required 

Sets thickness of the underline in pixels.

---

void _font_set_used_palette(font_rid: RID, index: int) virtual 

Sets used palette index.

---

void _font_set_variation_coordinates(font_rid: RID, variation_coordinates: Dictionary) virtual 

Sets variation coordinates for the specified font cache entry.

---

void _font_set_weight(font_rid: RID, weight: int) virtual 

Sets weight (boldness) of the font. A value in the 100...999 range, normal font weight is 400, bold font weight is 700.

---

Dictionary _font_supported_feature_list(font_rid: RID) virtual const 

Returns the dictionary of the supported OpenType features.

---

Dictionary _font_supported_variation_list(font_rid: RID) virtual const 

Returns the dictionary of the supported OpenType variation coordinates.

---

String _format_number(number: String, language: String) virtual const 

Deprecated: Use TranslationServer.format_number() instead.

Converts a number from Western Arabic (0..9) to the numeral system used in the given language.

If language is an empty string, the active locale will be used.

---

void _free_rid(rid: RID) virtual required 

Frees an object created by this TextServer.

---

int _get_features() virtual required const 

Returns text server features, see Feature.

---

Vector2 _get_hex_code_box_size(size: int, index: int) virtual const 

Returns size of the replacement character (box with character hexadecimal code that is drawn in place of invalid characters).

---

String _get_name() virtual required const 

Returns the name of the server interface.

---

PackedByteArray _get_support_data() virtual const 

Returns default TextServer database (e.g. ICU break iterators and dictionaries).

---

String _get_support_data_filename() virtual const 

Returns default TextServer database (e.g. ICU break iterators and dictionaries) filename.

---

String _get_support_data_info() virtual const 

Returns TextServer database (e.g. ICU break iterators and dictionaries) description.

---

bool _has(rid: RID) virtual required 

Returns true if rid is valid resource owned by this text server.

---

bool _has_feature(feature: Feature) virtual required const 

Returns true if the server supports a feature.

---

int _is_confusable(string: String, dict: PackedStringArray) virtual const 

Returns index of the first string in dict which is visually confusable with the string, or -1 if none is found.

---

bool _is_locale_right_to_left(locale: String) virtual const 

Returns true if locale is right-to-left.

---

bool _is_locale_using_support_data(locale: String) virtual const 

Returns true if the locale requires text server support data for line/word breaking.

---

bool _is_valid_identifier(string: String) virtual const 

Returns true if string is a valid identifier.

---

bool _is_valid_letter(unicode: int) virtual const 

There is currently no description for this method. Please help us by contributing one [https://contributing.godotengine.org/en/latest/documentation/class_reference.html]!

---

bool _load_support_data(filename: String) virtual 

Loads optional TextServer database (e.g. ICU break iterators and dictionaries).

---

int _name_to_tag(name: String) virtual const 

Converts the given readable name of a feature, variation, script, or language to an OpenType tag.

---

String _parse_number(number: String, language: String) virtual const 

Deprecated: Use TranslationServer.parse_number() instead.

Converts number from the numeral system used in the given language to Western Arabic (0..9).

If language is an empty string, the active locale will be used.

---

Array[Vector3i] _parse_structured_text(parser_type: StructuredTextParser, args: Array, text: String) virtual const 

Default implementation of the BiDi algorithm override function.

---

String _percent_sign(language: String) virtual const 

Deprecated: Use TranslationServer.get_percent_sign() instead.

Returns percent sign used in the given language.

---

void _reference_oversampling_level(oversampling: float) virtual 

Increases the reference count of the specified oversampling level. This method is called by Viewport, and should not be used directly.

---

bool _save_support_data(filename: String) virtual const 

Saves optional TextServer database (e.g. ICU break iterators and dictionaries) to the file.

---

int _shaped_get_run_count(shaped: RID) virtual const 

Returns the number of uniform text runs in the buffer.

---

Direction _shaped_get_run_direction(shaped: RID, index: int) virtual const 

Returns the direction of the index text run (in visual order).

---

RID _shaped_get_run_font_rid(shaped: RID, index: int) virtual const 

Returns the font RID of the index text run (in visual order).

---

int _shaped_get_run_font_size(shaped: RID, index: int) virtual const 

Returns the font size of the index text run (in visual order).

---

Vector2i _shaped_get_run_glyph_range(shaped: RID, index: int) virtual const 

Returns the glyph range of the index text run (in visual order).

---

String _shaped_get_run_language(shaped: RID, index: int) virtual const 

Returns the language of the index text run (in visual order).

---

Variant _shaped_get_run_object(shaped: RID, index: int) virtual const 

Returns the embedded object of the index text run (in visual order).

---

Vector2i _shaped_get_run_range(shaped: RID, index: int) virtual const 

Returns the source text range of the index text run (in visual order).

---

String _shaped_get_run_text(shaped: RID, index: int) virtual const 

Returns the source text of the index text run (in visual order).

---

int _shaped_get_span_count(shaped: RID) virtual required const 

Returns number of text spans added using _shaped_text_add_string() or _shaped_text_add_object().

---

Variant _shaped_get_span_embedded_object(shaped: RID, index: int) virtual required const 

Returns text embedded object key.

---

Variant _shaped_get_span_meta(shaped: RID, index: int) virtual required const 

Returns text span metadata.

---

Variant _shaped_get_span_object(shaped: RID, index: int) virtual required const 

Returns the text span embedded object key.

---

String _shaped_get_span_text(shaped: RID, index: int) virtual required const 

Returns the text span source text.

---

String _shaped_get_text(shaped: RID) virtual required const 

Returns the text buffer source text, including object replacement characters.

---

void _shaped_set_span_update_font(shaped: RID, index: int, fonts: Array[RID], size: int, opentype_features: Dictionary) virtual required 

Changes text span font, font size, and OpenType features, without changing the text.

---

bool _shaped_text_add_object(shaped: RID, key: Variant, size: Vector2, inline_align: InlineAlignment, length: int, baseline: float) virtual required 

Adds inline object to the text buffer, key must be unique. In the text, object is represented as length object replacement characters.

---

bool _shaped_text_add_string(shaped: RID, text: String, fonts: Array[RID], size: int, opentype_features: Dictionary, language: String, meta: Variant) virtual required 

Adds text span and font to draw it to the text buffer.

---

void _shaped_text_clear(shaped: RID) virtual required 

Clears text buffer (removes text and inline objects).

---

int _shaped_text_closest_character_pos(shaped: RID, pos: int) virtual const 

Returns composite character position closest to the pos.

---

void _shaped_text_draw(shaped: RID, canvas: RID, pos: Vector2, clip_l: float, clip_r: float, color: Color, oversampling: float) virtual const 

Draw shaped text into a canvas item at a given position, with color. pos specifies the leftmost point of the baseline (for horizontal layout) or topmost point of the baseline (for vertical layout). If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

---

void _shaped_text_draw_outline(shaped: RID, canvas: RID, pos: Vector2, clip_l: float, clip_r: float, outline_size: int, color: Color, oversampling: float) virtual const 

Draw the outline of the shaped text into a canvas item at a given position, with color. pos specifies the leftmost point of the baseline (for horizontal layout) or topmost point of the baseline (for vertical layout). If oversampling is greater than zero, it is used as font oversampling factor, otherwise viewport oversampling settings are used.

---

RID _shaped_text_duplicate(shaped: RID) virtual required 

Duplicates shaped text buffer.

---

float _shaped_text_fit_to_width(shaped: RID, width: float, justification_flags: BitField[JustificationFlag]) virtual 

Adjusts text width to fit to specified width, returns new text width.

---

float _shaped_text_get_ascent(shaped: RID) virtual required const 

Returns the text ascent (number of pixels above the baseline for horizontal layout or to the left of baseline for vertical).

---

void _shaped_text_get_carets(shaped: RID, position: int, r_caret: CaretInfo*) virtual const 

Returns shapes of the carets corresponding to the character offset position in the text. Returned caret shape is 1 pixel wide rectangle.

---

PackedInt32Array _shaped_text_get_character_breaks(shaped: RID) virtual const 

Returns array of the composite character boundaries.

---

int _shaped_text_get_custom_ellipsis(shaped: RID) virtual const 

Returns ellipsis character used for text clipping.

---

String _shaped_text_get_custom_punctuation(shaped: RID) virtual const 

Returns custom punctuation character list, used for word breaking. If set to empty string, server defaults are used.

---

float _shaped_text_get_descent(shaped: RID) virtual required const 

Returns the text descent (number of pixels below the baseline for horizontal layout or to the right of baseline for vertical).

---

Direction _shaped_text_get_direction(shaped: RID) virtual const 

Returns direction of the text.

---

int _shaped_text_get_dominant_direction_in_range(shaped: RID, start: int, end: int) virtual const 

Returns dominant direction of in the range of text.

---

int _shaped_text_get_ellipsis_glyph_count(shaped: RID) virtual required const 

Returns number of glyphs in the ellipsis.

---

const Glyph* _shaped_text_get_ellipsis_glyphs(shaped: RID) virtual required const 

Returns array of the glyphs in the ellipsis.

---

int _shaped_text_get_ellipsis_pos(shaped: RID) virtual required const 

Returns position of the ellipsis.

---

int _shaped_text_get_glyph_count(shaped: RID) virtual required const 

Returns number of glyphs in the buffer.

---

const Glyph* _shaped_text_get_glyphs(shaped: RID) virtual required const 

Returns an array of glyphs in the visual order.

---

Vector2 _shaped_text_get_grapheme_bounds(shaped: RID, pos: int) virtual const 

Returns composite character's bounds as offsets from the start of the line.

---

Direction _shaped_text_get_inferred_direction(shaped: RID) virtual const 

Returns direction of the text, inferred by the BiDi algorithm.

---

PackedInt32Array _shaped_text_get_line_breaks(shaped: RID, width: float, start: int, break_flags: BitField[LineBreakFlag]) virtual const 

Breaks text to the lines and returns character ranges for each line.

---

PackedInt32Array _shaped_text_get_line_breaks_adv(shaped: RID, width: PackedFloat32Array, start: int, once: bool, break_flags: BitField[LineBreakFlag]) virtual const 

Breaks text to the lines and columns. Returns character ranges for each segment.

---

int _shaped_text_get_object_glyph(shaped: RID, key: Variant) virtual required const 

Returns the glyph index of the inline object.

---

Vector2i _shaped_text_get_object_range(shaped: RID, key: Variant) virtual required const 

Returns the character range of the inline object.

---

Rect2 _shaped_text_get_object_rect(shaped: RID, key: Variant) virtual required const 

Returns bounding rectangle of the inline object.

---

Array _shaped_text_get_objects(shaped: RID) virtual required const 

Returns array of inline objects.

---

Orientation _shaped_text_get_orientation(shaped: RID) virtual const 

Returns text orientation.

---

RID _shaped_text_get_parent(shaped: RID) virtual required const 

Returns the parent buffer from which the substring originates.

---

bool _shaped_text_get_preserve_control(shaped: RID) virtual const 

Returns true if text buffer is configured to display control characters.

---

bool _shaped_text_get_preserve_invalid(shaped: RID) virtual const 

Returns true if text buffer is configured to display hexadecimal codes in place of invalid characters.

---

Vector2i _shaped_text_get_range(shaped: RID) virtual required const 

Returns substring buffer character range in the parent buffer.

---

PackedVector2Array _shaped_text_get_selection(shaped: RID, start: int, end: int) virtual const 

Returns selection rectangles for the specified character range.

---

Vector2 _shaped_text_get_size(shaped: RID) virtual required const 

Returns size of the text.

---

int _shaped_text_get_spacing(shaped: RID, spacing: SpacingType) virtual const 

Returns extra spacing added between glyphs or lines in pixels.

---

int _shaped_text_get_trim_pos(shaped: RID) virtual required const 

Returns the position of the overrun trim.

---

float _shaped_text_get_underline_position(shaped: RID) virtual required const 

Returns pixel offset of the underline below the baseline.

---

float _shaped_text_get_underline_thickness(shaped: RID) virtual required const 

Returns thickness of the underline.

---

float _shaped_text_get_width(shaped: RID) virtual required const 

Returns width (for horizontal layout) or height (for vertical) of the text.

---

PackedInt32Array _shaped_text_get_word_breaks(shaped: RID, grapheme_flags: BitField[GraphemeFlag], skip_grapheme_flags: BitField[GraphemeFlag]) virtual const 

Breaks text into words and returns array of character ranges. Use grapheme_flags to set what characters are used for breaking.

---

bool _shaped_text_has_object(shaped: RID, key: Variant) virtual required const 

Returns true if an object with key is embedded in this shaped text buffer.

---

int _shaped_text_hit_test_grapheme(shaped: RID, coord: float) virtual const 

Returns grapheme index at the specified pixel offset at the baseline, or -1 if none is found.

---

int _shaped_text_hit_test_position(shaped: RID, coord: float) virtual const 

Returns caret character offset at the specified pixel offset at the baseline. This function always returns a valid position.

---

bool _shaped_text_is_ready(shaped: RID) virtual required const 

Returns true if buffer is successfully shaped.

---

int _shaped_text_next_character_pos(shaped: RID, pos: int) virtual const 

Returns composite character end position closest to the pos.

---

int _shaped_text_next_grapheme_pos(shaped: RID, pos: int) virtual const 

Returns grapheme end position closest to the pos.

---

void _shaped_text_overrun_trim_to_width(shaped: RID, width: float, trim_flags: BitField[TextOverrunFlag]) virtual 

Trims text if it exceeds the given width.

---

int _shaped_text_prev_character_pos(shaped: RID, pos: int) virtual const 

Returns composite character start position closest to the pos.

---

int _shaped_text_prev_grapheme_pos(shaped: RID, pos: int) virtual const 

Returns grapheme start position closest to the pos.

---

bool _shaped_text_resize_object(shaped: RID, key: Variant, size: Vector2, inline_align: InlineAlignment, baseline: float) virtual required 

Sets new size and alignment of embedded object.

---

void _shaped_text_set_bidi_override(shaped: RID, override: Array) virtual 

Overrides BiDi for the structured text.

---

void _shaped_text_set_custom_ellipsis(shaped: RID, char: int) virtual 

Sets ellipsis character used for text clipping.

---

void _shaped_text_set_custom_punctuation(shaped: RID, punct: String) virtual 

Sets custom punctuation character list, used for word breaking. If set to empty string, server defaults are used.

---

void _shaped_text_set_direction(shaped: RID, direction: Direction) virtual 

Sets desired text direction. If set to TextServer.DIRECTION_AUTO, direction will be detected based on the buffer contents and current locale.

---

void _shaped_text_set_orientation(shaped: RID, orientation: Orientation) virtual 

Sets desired text orientation.

---

void _shaped_text_set_preserve_control(shaped: RID, enabled: bool) virtual 

If set to true text buffer will display control characters.

---

void _shaped_text_set_preserve_invalid(shaped: RID, enabled: bool) virtual 

If set to true text buffer will display invalid characters as hexadecimal codes, otherwise nothing is displayed.

---

void _shaped_text_set_spacing(shaped: RID, spacing: SpacingType, value: int) virtual 

Sets extra spacing added between glyphs or lines in pixels.

---

bool _shaped_text_shape(shaped: RID) virtual required 

Shapes buffer if it's not shaped. Returns true if the string is shaped successfully.

---

const Glyph* _shaped_text_sort_logical(shaped: RID) virtual required 

Returns text glyphs in the logical order.

---

RID _shaped_text_substr(shaped: RID, start: int, length: int) virtual required const 

Returns text buffer for the substring of the text in the shaped text buffer (including inline objects).

---

float _shaped_text_tab_align(shaped: RID, tab_stops: PackedFloat32Array) virtual 

Aligns shaped text to the given tab-stops.

---

bool _shaped_text_update_breaks(shaped: RID) virtual 

Updates break points in the shaped text. This method is called by default implementation of text breaking functions.

---

bool _shaped_text_update_justification_ops(shaped: RID) virtual 

Updates justification points in the shaped text. This method is called by default implementation of text justification functions.

---

bool _spoof_check(string: String) virtual const 

Returns true if string is likely to be an attempt at confusing the reader.

---

PackedInt32Array _string_get_character_breaks(string: String, language: String) virtual const 

Returns array of the composite character boundaries.

---

PackedInt32Array _string_get_word_breaks(string: String, language: String, chars_per_line: int) virtual const 

Returns an array of the word break boundaries. Elements in the returned array are the offsets of the start and end of words. Therefore the length of the array is always even.

---

String _string_to_lower(string: String, language: String) virtual const 

Returns the string converted to lowercase.

---

String _string_to_title(string: String, language: String) virtual const 

Returns the string converted to Title Case.

---

String _string_to_upper(string: String, language: String) virtual const 

Returns the string converted to UPPERCASE.

---

String _strip_diacritics(string: String) virtual const 

Strips diacritics from the string.

---

String _tag_to_name(tag: int) virtual const 

Converts the given OpenType tag to the readable name of a feature, variation, script, or language.

---

void _unreference_oversampling_level(oversampling: float) virtual 

Decreases the reference count of the specified oversampling level, and frees the font cache for oversampling level when the reference count reaches zero. This method is called by Viewport, and should not be used directly.
# TextServerFallback

Inherits: TextServerExtension < TextServer < RefCounted < Object

A fallback implementation of Godot's text server, without support for BiDi and complex text layout.

## Description

A fallback implementation of Godot's text server. This fallback is faster than TextServerAdvanced for processing a lot of text, but it does not support BiDi and complex text layout.

Note: This text server is not part of official Godot binaries. If you want to use it, compile the engine with the option module_text_server_fb_enabled=yes. When building with TextServerFallback, consider also disabling TextServerAdvanced with module_text_server_adv_enabled=no to reduce binary size.
# TextServerManager

Inherits: Object

A singleton for managing TextServer implementations.

## Description

TextServerManager is the API backend for loading, enumerating, and switching TextServers.

Note: Switching text server at runtime is possible, but will invalidate all fonts and text buffers. Make sure to unload all controls, fonts, and themes before doing so.

## Methods

void | add_interface(interface: TextServer)
TextServer | find_interface(name: String) const
TextServer | get_interface(idx: int) const
int | get_interface_count() const
Array[Dictionary] | get_interfaces() const
TextServer | get_primary_interface() const
void | remove_interface(interface: TextServer)
void | set_primary_interface(index: TextServer)

---

## Signals

interface_added(interface_name: StringName) 

Emitted when a new interface has been added.

---

interface_removed(interface_name: StringName) 

Emitted when an interface is removed.

---

## Method Descriptions

void add_interface(interface: TextServer) 

Registers a TextServer interface.

---

TextServer find_interface(name: String) const 

Finds an interface by its name.

---

TextServer get_interface(idx: int) const 

Returns the interface registered at a given index.

---

int get_interface_count() const 

Returns the number of interfaces currently registered.

---

Array[Dictionary] get_interfaces() const 

Returns a list of available interfaces, with the index and name of each interface.

---

TextServer get_primary_interface() const 

Returns the primary TextServer interface currently in use.

---

void remove_interface(interface: TextServer) 

Removes an interface. All fonts and shaped text caches should be freed before removing an interface.

---

void set_primary_interface(index: TextServer) 

Sets the primary TextServer interface.
# ThemeDB

Inherits: Object

A singleton that provides access to static information about Theme resources used by the engine and by your project.

## Description

This singleton provides access to static information about Theme resources used by the engine and by your projects. You can fetch the default engine theme, as well as your project configured theme.

ThemeDB also contains fallback values for theme properties.

## Properties

float | fallback_base_scale | 1.0
Font | fallback_font |
int | fallback_font_size | 16
Texture2D | fallback_icon |
StyleBox | fallback_stylebox |

## Methods

Theme | get_default_theme()
Theme | get_project_theme()

---

## Signals

fallback_changed() 

Emitted when one of the fallback values had been changed. Use it to refresh the look of controls that may rely on the fallback theme items.

---

## Property Descriptions

float fallback_base_scale = 1.0 

- void set_fallback_base_scale(value: float)
- float get_fallback_base_scale()

The fallback base scale factor of every Control node and Theme resource. Used when no other value is available to the control.

See also Theme.default_base_scale.

---

Font fallback_font 

- void set_fallback_font(value: Font)
- Font get_fallback_font()

The fallback font of every Control node and Theme resource. Used when no other value is available to the control.

See also Theme.default_font.

---

int fallback_font_size = 16 

- void set_fallback_font_size(value: int)
- int get_fallback_font_size()

The fallback font size of every Control node and Theme resource. Used when no other value is available to the control.

See also Theme.default_font_size.

---

Texture2D fallback_icon 

- void set_fallback_icon(value: Texture2D)
- Texture2D get_fallback_icon()

The fallback icon of every Control node and Theme resource. Used when no other value is available to the control.

---

StyleBox fallback_stylebox 

- void set_fallback_stylebox(value: StyleBox)
- StyleBox get_fallback_stylebox()

The fallback stylebox of every Control node and Theme resource. Used when no other value is available to the control.

---

## Method Descriptions

Theme get_default_theme() 

Returns a reference to the default engine Theme. This theme resource is responsible for the out-of-the-box look of Control nodes and cannot be overridden.

---

Theme get_project_theme() 

Returns a reference to the custom project Theme. This theme resources allows to override the default engine theme for every control node in the project.

To set the project theme, see ProjectSettings.gui/theme/custom.
