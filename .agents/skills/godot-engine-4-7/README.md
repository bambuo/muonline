# Godot Engine 4.7 AI 技能包

一个为 **Godot Engine 4.7** 游戏开发打造的、全面且结构化的 AI 智能体技能包。  
内容提炼自完整的 Godot 4.7 官方文档（1,593 个源文件，339,636 行）。

> **47 个参考文件 | 320,000+ 行 | 完整覆盖 1,083 个 API 类**

---

## 这是什么？

这是一套**开箱即用的 AI 编码技能**（也称为智能体技能 / 自定义指令集），能让任何 AI 助手深入、准确地掌握 Godot Engine 4.7 的知识。它涵盖：

- 完整的 **GDScript** 语言参考（语法、类型、注解、风格指南）
- 完整的 **C#/.NET** 集成参考（命名差异、信号、导出、集合）
- 完整的 **GDExtension/C++** 绑定参考（godot-cpp、构建系统、.gdextension 文件）
- 所有引擎子系统：2D、3D、物理、动画、着色器、UI、音频、导航、输入、网络、XR、渲染
- 全部 **1,083 个 API 类**，含完整属性、方法、信号和枚举
- 性能优化、导出、国际化、插件开发、引擎架构
- 20+ 个开箱即用的代码模式（平台跳跃、俯视角、FPS、子弹生成、存读档、状态机等）

## 适用人群

- **AI 辅助游戏开发者**——希望自己的 AI 编码工具（Claude、GPT、Copilot、Cursor 等）能编写准确的 Godot 4.7 代码
- **AI 智能体构建者**——需要为自主游戏开发智能体准备 Godot 知识库
- **插件/工具作者**——希望 AI 辅助基于完整、最新的 Godot 文档
- **教育工作者**——希望为 AI 导师提供全面的 Godot 参考材料

## 使用方法

### 搭配 Claude Code / Claude Desktop

将 `SKILL.md` 及支持文件复制到 Claude 技能目录：
~/.claude/skills/

text

在处理 Godot 项目时，该技能会被自动检测并激活。

### 搭配其他 AI 工具

将 `SKILL.md`（以及相关的参考文件）作为上下文/系统提示提供给您的 AI 工具。`SKILL.md` 作为主入口，内含所有支持文件的索引。

### 作为参考文档

每个文件都是独立的 Markdown 文档。您可以直接阅读、搜索特定主题，或将其作为文档参考使用。

---

## 文件结构
Godot 4.7 Skills/
├── SKILL.md # 主入口 & 快速参考（1,609 行）
│
├── ── 语言参考 ──
├── gdscript-reference.md # 完整 GDScript 语言（5,831 行）
├── csharp-reference.md # C#/.NET 集成（3,874 行）
├── gdextension-cpp.md # GDExtension 与 C++ 绑定（3,972 行）
│
├── ── 核心概念 ──
├── core-concepts.md # 设计哲学、节点、场景、信号（691 行）
├── best-practices.md # OOP 原则、场景组织、项目结构（589 行）
├── editor-guide.md # 编辑器使用、项目设置、命令行（2,162 行）
├── migration-guide.md # 版本升级指南：3→4、4.0→4.7（2,293 行）
│
├── ── 子系统参考 ──
├── 2d-development.md # 精灵、粒子、TileMap、光照、绘制（1,202 行）
├── 3d-development.md # 材质、光照、全局光照、环境、LOD、剔除（11,327 行）
├── physics.md # 物理体、形状、射线投射、Jolt、插值（3,647 行）
├── animation.md # AnimationPlayer、AnimationTree、Tween（2,481 行）
├── shaders-reference.md # 着色器类型、内置变量、函数、模式（8,702 行）
├── ui-system.md # 控件、容器、主题、字体、BBCode（4,643 行）
├── audio.md # 总线、效果、流、位置音频（922 行）
├── navigation.md # NavMesh、导航代理、障碍物、A*（3,412 行）
├── input-system.md # InputEvent、输入动作、控制器（1,445 行）
├── networking.md # 多人联机、HTTP、WebSocket、WebRTC（1,448 行）
├── rendering.md # 渲染器、视口、分辨率、合成器（2,332 行）
├── xr-development.md # XR/VR/AR、OpenXR、动作映射（4,826 行）
│
├── ── 工具与部署 ──
├── file-io.md # FileAccess、DirAccess、存读档（331 行）
├── asset-pipeline.md # 图像、音频、3D 场景导入（294 行）
├── export-platform.md # 导出、特性标签、所有平台（2,608 行）
├── performance.md # CPU/GPU 优化、服务器、多线程（2,601 行）
├── internationalization.md # i18n、翻译、BiDi、伪本地化（2,010 行）
├── plugins.md # 编辑器插件、工具脚本、Gizmo（2,428 行）
├── math-reference.md # 向量、变换、插值、随机数（2,563 行）
├── engine-architecture.md # 引擎内部、构建、Variant、Object（9,562 行）
├── scripting-system.md # 调试、组、场景管理、日志（4,052 行）
├── platform-specific.md # Android、iOS、Web、Linux 平台细节（1,363 行）
│
└── api-reference/ # 完整 API 类参考（1,083 个类）
├── ── 节点类（300 个类）──
├── node-classes-a-c.md # AcceptDialog → CSGTorus3D（20,113 行）
├── node-classes-d-h.md # DampedSpringJoint2D → HSplitContainer（10,058 行）
├── node-classes-i-n.md # IKModifier3D → Node3D（10,535 行）
├── node-classes-o-s.md # OccluderInstance3D → Sprite3D（12,838 行）
├── node-classes-t-z.md # TabBar → XROrigin3D（12,895 行）
│
├── ── 资源类（420 个类）──
├── resource-classes-a-c.md # AnimatedTexture → CurveXYZTexture（11,320 行）
├── resource-classes-d-i.md # CylinderMesh → InputEventWithModifiers（13,970 行）
├── resource-classes-j-p.md # JointLimitation3D → PrimitiveMesh（7,779 行）
├── resource-classes-q-s.md # PrismMesh → StyleBoxTexture（8,570 行）
├── resource-classes-t-z.md # SyntaxHighlighter → X509Certificate（5,996 行）
│
├── ── 对象类（331 个类）──
├── object-classes-a-e.md # AccessibilityServer → Expression（24,276 行）
├── object-classes-f-n.md # FileAccess → NativeMenu（9,340 行）
├── object-classes-o-p.md # NavigationMeshGenerator → PropertyTweener（22,809 行）
├── object-classes-q-s.md # RandomNumberGenerator → SubtweenTweener（23,328 行）
├── object-classes-t-z.md # SurfaceTool → ZIPReader（9,112 行）
│
├── ── Variant 内置类型（40 种）──
├── variant-types.md # AABB → Vector4i（17,345 行）
│
└── ── 全局作用域 ──
└── gdscript-globals.md # @GDScript、@GlobalScope、索引（5,311 行）

text

---

## 覆盖统计

| 类别 | 文件数 | 行数 | 涵盖的源文档数 |
|---|---|---|---|
| 主入口（SKILL.md） | 1 | 1,609 | 概览 + 20 个代码模式 |
| 语言参考 | 3 | 13,677 | GDScript、C#、GDExtension |
| 核心概念 | 4 | 5,735 | 设计、最佳实践、编辑器、迁移 |
| 子系统参考 | 12 | 46,387 | 2D/3D/物理/动画/着色器/UI/音频/导航/输入/网络/XR/渲染 |
| 工具与部署 | 10 | 25,812 | IO、导出、性能、资源、i18n、插件、数学、引擎、脚本、平台 |
| API 类参考 | 17 | 225,595 | 全部 1,083 个类（节点/资源/对象/Variant） |
| **总计** | **47** | **320,815** | **1,593 个源文档** |

### 源材料

- **来源：** [Godot Engine 4.7 官方文档](https://docs.godotengine.org/en/4.7/)（英文）
- **源格式：** 1,593 个 Markdown 文件，共 339,636 行
- **输出覆盖率：** 约保留了源内容的 94%

---

## 支持的 Godot 特性

### 语言
- **GDScript** —— 完整语法、类型系统、注解、静态类型、格式化字符串、风格指南
- **C#（.NET 8+）** —— 完整集成指南、API 差异、信号、导出、集合、Variant
- **C++（GDExtension）** —— godot-cpp 绑定、构建系统（SCons/CMake）、.gdextension 配置

### 引擎子系统
| 子系统 | 关键主题 |
|---|---|
| **2D** | 精灵、AnimatedSprite2D、TileMapLayer、TileSet、画布层、2D 光照/阴影、粒子、自定义绘制、视差、移动模式 |
| **3D** | 变换（Basis/Quaternion）、StandardMaterial3D（PBR）、光照与阴影（Directional/Omni/Spot/Area）、全局光照（VoxelGI/SDFGI/LightmapGI）、环境与后处理（SSR/SSAO/SSIL/辉光/景深/雾）、网格 LOD、遮挡剔除、MultiMesh、CSG、GridMap、分辨率缩放（FSR 1.0/2.2） |
| **物理** | StaticBody、RigidBody、CharacterBody、Area（2D/3D）、碰撞形状与图层、射线投射、Jolt 物理、物理插值、大世界坐标 |
| **动画** | AnimationPlayer（轨道、库、标记）、AnimationTree（BlendTree、BlendSpace1D/2D、StateMachine）、Tween API、剪纸动画、2D 骨架 |
| **着色器** | 所有着色器类型（spatial/canvas_item/particles/sky/fog/texture_blit）、完整内置变量与函数、带提示的 Uniform、渲染模式、预处理器、计算着色器、可视化着色器、GLSL 转换 |
| **UI** | Control 层级、锚点与偏移、所有容器类型、主题系统、字体（TTF/OTF/MSDF/位图）、RichTextLabel BBCode、焦点/导航 |
| **音频** | 总线架构、所有效果类型、AudioStreamPlayer/2D/3D、位置音频、多普勒、游戏同步 |
| **导航** | NavigationServer、NavigationRegion/Agent/Obstacle、导航网格烘焙、A*/AStarGrid2D、导航图层 |
| **输入** | InputEvent 层级、Input 单例、InputMap、鼠标模式、手柄支持、振动 |
| **网络** | 高级多人联机（@rpc）、ENetMultiplayerPeer、HTTPRequest、WebSocketPeer、WebRTC |
| **渲染** | 三种渲染器（Forward+/Mobile/Compatibility）、视口、多分辨率、合成器、DrawableTexture、可变速率着色 |
| **XR** | XRServer、OpenXR 设置、动作映射、会话生命周期、聚焦渲染、手部/身体追踪 |

### API 类
完整收录 Godot 4.7 类参考中的全部 **1,083 个类**，包含：
- 属性（名称、类型、默认值、说明）
- 方法（签名、参数、返回值、说明）
- 信号（名称、参数、说明）
- 枚举与常量
- 继承层次
- 使用注意事项与代码示例

### 其他主题
- 性能优化（CPU/GPU、服务器 API、MultiMesh、多线程）
- 导出（所有平台、特性标签、专用服务器、PCK 补丁）
- 国际化（翻译、gettext/PO、区域代码、双向文本/RTL）
- 插件开发（EditorPlugin、工具脚本、导入/检视器/Gizmo 插件）
- 引擎架构（Variant、Object、ClassDB、渲染内部、构建系统）
- 版本迁移（Godot 3→4、4.0→4.1→...→4.7）
- 数学工具（向量、变换、插值、贝塞尔曲线、随机数生成）

---

## 代码模式示例（包含在 SKILL.md 中）

主 SKILL.md 中包含 20+ 个完整可用的代码模式：

1. 平台跳跃移动（含“土狼时间”与跳跃缓冲）
2. 俯视角 8 方向移动
3. 子弹/投射物生成（带冷却）
4. 场景切换（淡入淡出效果）
5. 游戏数据存读档（基于 JSON）
6. Tween 动画（7 种子模式）
7. 计时器用法（3 种方式）
8. 摄像机抖动（基于噪声）
9. 自定义资源数据容器
10. 单例/自动加载模式
11. 3D 鼠标拾取/射线投射
12. 信号连接模式（7 种变体）
13. 有限状态机
14. 对话系统（打字机效果）
15. 生命/伤害组件（带无敌帧）
16. 对象池
17. 3D 第一人称控制器
18. 物品栏系统
19. 加权随机生成器
20. 暂停菜单（含音频/显示设置）

---

## 技术细节

### 构建过程

本技能通过系统化流程生成：

1. **源文档摄入：** 读取并分析全部 1,593 个 Godot 4.7 文档文件
2. **内容提取：** 13 个并行研究代理从每个子系统提取技术细节
3. **结构化综合：** 内容整理为 30 个主题参考文件
4. **API 汇编：** 全部 1,083 个 API 类编译为 17 个分类参考文件
5. **模式生成：** 根据文档示例和最佳实践制作 20+ 个常用代码模式

### 格式

- 所有文件均为 **标准 Markdown**（.md）
- 代码示例以 **GDScript** 为主，并在可行处提供 C# 等价代码
- API 参考保留原始文档的属性/方法/信号结构
- 每个文件独立成篇，可单独使用

### 兼容性

- **Godot 版本：** 4.7（也基本适用于 4.4–4.6）
- **AI 工具：** 兼容任何接受文本/Markdown 上下文的 AI 助手
- **技能格式：** 遵循 [agentskills.io 规范](https://agentskills.io/specification) 的 SKILL.md 前置元数据

---

## 许可证

本项目基于 Godot 引擎官方文档生成，该文档采用 [MIT 许可证](https://godotengine.org/license)。

Godot 引擎由 Godot 引擎社区开发，采用 [MIT 许可证](https://godotengine.org/license)。

---

## 贡献

如果您发现错误、缺失内容或有改进建议：

1. 提交 issue，描述问题
2. 指明具体文件和章节
3. 如有可能，附上相关 [Godot 文档页面](https://docs.godotengine.org/en/4.7/) 的链接

欢迎提交修正和改进的 Pull Request。

---

## 致谢

- [Godot 引擎](https://godotengine.org/) —— 开源游戏引擎及其出色的文档团队
- [Godot 文档贡献者](https://github.com/godotengine/godot-docs) —— 所有为官方文档做出贡献的人
- 由 Anthropic 的 [Claude Code](https://claude.ai/code) 构建
