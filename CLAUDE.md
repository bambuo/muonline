# CLAUDE.md
面向 Claude Code 的本仓库开发指南，包含当前最重要的仓库细节。

## 目标与范围
- 基于 .NET 10 与 MonoGame 3.8+ 构建的 MuOnline 客户端克隆项目。
- 使用 Season 6 协议；读取 Season 20（1.20.61）客户端数据提供资源。
- 用于连接 OpenMU（或任意兼容 Season 6 的服务端）。
- 侧重教育与研究，不得提交专有游戏数据。

## 关键：自动模式执行

**重要**：处理特定任务类别时，必须自动应用对应模式，无需用户另行提醒。这些是强制工作流，不是可选建议。

### 任务类别 → 必须应用的模式

| 当用户要求…… | 你必须自动…… |
|----------------|----------------|
| **构建/运行**项目、修复构建错误、配置环境 | 使用 `~/.claude/skills/` 中的 muonline-build-and-run 技能：Windows 上始终传递 `-p:MonoGameFramework=...`，核对 `DataPath`，提供精确命令，诊断常见故障 |
| **修改代码后**（编辑 `.cs` 文件、添加功能、修复缺陷） | 使用 muonline-build-and-run 技能：立即用精确构建命令验证编译，测试受影响的平台项目（DX/GL/Linux），在宣称成功前报告构建状态 |
| **修复动画**、装备渲染、头盔可见性、骨骼挂点 | 使用 `~/.claude/skills/` 中的 muonline-animation-and-equipment 技能：检查 `HelmModelRules.cs`，理解对象层级（`WorldObject`→`ModelObject`→`WalkerObject`），区分单次与循环动作，测试 DX/GL 双后端 |
| **创建 UI 控件**、面板、窗口、HUD 元素 | 使用 `~/.claude/skills/` 中的 muonline-ui-design 技能：定义包含 5 级背景深度与金色强调色的 Theme 类，实现静态表面缓存，使用 `UiDrawHelper`，确保正确释放资源，并参考 `InventoryControl.cs` |
| **优化性能**、减少掉帧、修复分配、减少绘制调用 | 使用 `~/.claude/skills/` 中的 muonline-rendering-performance 技能：停止逐帧分配（`Draw/Update` 中禁止 LINQ），按纹理/特效合批，检查 `Constants.cs` 画质开关，对比修改前后测量结果，并测试 DX/GL 一致性 |

### 执行规则

1. 根据用户请求**识别任务类别**
2. 从 `~/.claude/skills/*/SKILL.md` **读取对应技能**
3. **自动应用**技能中的全部模式（无需请求许可）
4. **遵循技能中的全部规则**（构建命令、文件结构、检查清单）
5. **声明**正在应用的技能：“正在应用 [技能名] 工作流处理该 [任务类别]”
6. **任何代码改动之后**：必须始终使用 muonline-build-and-run 技能验证编译，才能宣称任务完成

**示例：**
- 用户：“构建 Windows 版本” → 你：“正在应用 muonline-build-and-run 工作流。使用 `-p:MonoGameFramework=MonoGame.Framework.WindowsDX` 构建……”
- 用户：“优化 ModelObject 的性能” → 你：[修改代码] → “正在应用 muonline-build-and-run 工作流验证编译。构建 MuLinux 目标……”
- 用户：“戴头盔后头部消失” → 你：“正在应用 muonline-animation-and-equipment 工作流。检查 HelmModelRules.cs 中的头盔类型/职业可见性规则……”
- 用户：“创建商店 UI” → 你：“正在应用 muonline-ui-design 工作流。创建带有 Theme 类（5 级背景、金色强调色）和静态表面缓存的控件……”
- 用户：“游戏运行很慢” → 你：“正在应用 muonline-rendering-performance 工作流。检查 Draw/Update 路径中的逐帧分配……”

**这一点不可协商。**如果任务匹配上述类别，必须自动应用对应模式。

## 高层架构
- 各运行时平台项目（Windows DX/GL、Linux、macOS、Android、iOS）调用共享核心库。
- 核心循环位于 `Client.Main`，包含渲染、场景、网络、任务调度与 UI。
- `Client.Data` 中的数据读取器解析 MU 资源格式并供给渲染/逻辑。
- 每个平台项目传递 `MonoGameFramework` 属性，以便在还原/构建时拉取正确的 MonoGame 包。

## 仓库布局（查找位置）
- `Client.Main/`：核心引擎。
- `Client.Main/Scenes/`：`BaseScene`、`LoginScene`、`LoadScene`、`SelectCharacterScene`、`ServerConfigScene`、`GameScene` 与测试场景。
- `Client.Main/Controls/`：UI 与世界控件（地形、UI 层、世界基类）。
- `Client.Main/Objects/`：运行时对象（玩家、怪物、NPC、特效、物品、地图瓦片、世界）。
- `Client.Main/Objects/Worlds/`：各世界配置（Lorencia、Noria、Devias、Arena、Icarus 等）。
- `Client.Main/Networking/`：数据包路由器、构建器、处理器、服务。
- `Client.Main/Core/Client/`：`CharacterState`、`PartyManager`、`ScopeManager`、枚举。
- `Client.Main/Core/Utilities/`：数据库与特性（`ItemDatabase`、`MapDatabase`、`NpcDatabase`、`CharacterClassDatabase`、`WorldInfoAttribute`、`NpcInfoAttribute`、`PacketHandlerAttribute`）。
- `Client.Main/Core/Models/`：`ScopeObject`、`ServerInfo`。
- `Client.Main/Graphics/` 与 `Client.Main/Effects/`：渲染辅助与特效。
- `Client.Main/Content/`：着色器/内容管线资源。
- `Client.Data/`：文件读取器（`BMD`、`ATT`、`MAP`、`OZB/OZG`、`CWS`、`OBJS`、`Texture`、`LANG`、`CAP`、`ModulusCryptor`）。
- `Client.Editor/`：资源工具（运行时不依赖）。
- 平台项目：`MuWinDX/`、`MuWinGL/`、`MuLinux/`、`MuMac/`、`MuAndroid/`、`MuIos/`。
- 共享 .NET 基准：`global.json` 固定 SDK 10，`Directory.Build.props` 定义 `NetBaselineTargetFramework`（`net10.0`，平台项目追加各自平台后缀）。
- 解决方案：`MuOnline.slnx`（包含所有项目，包括 `Client.Core`、`GodotClient` 与 `Tools/BmdTool`）。

## 关键类（按职责）
- 入口/配置：`Client.Main/MuGame` 单例（启动、配置、类 DI 访问器、主线程调度）。
- 场景：`Scenes/BaseScene`（生命周期）、`LoginScene`、`LoadScene`、`SelectCharacterScene`、`GameScene`、`ServerConfigScene`。
- 调度：`TaskScheduler`（优先级队列、帧预算）；UI/主线程工作使用 `MuGame.ScheduleOnMainThread`。
- 渲染：`Controls/WorldControl`、`Controls/TerrainControl`、`Controls/UI/GameControl` 层级；`Objects/ModelObject`、`DynamicLight`、`WalkableWorldControl`。
- 世界内容：`Objects/Worlds/<WorldName>` 类配置地形/资源。
- 对象：`PlayerObject`、`MonsterObject`、`NPCObject`、`DroppedItemObject`、`CursorObject`、`MapTileObject`、`Effects/*`、`Particles`。
- 网络：`Networking/PacketRouter`、`PacketBuilder`，`Networking/PacketHandling/Handlers/*` 下的处理器，`Networking/Services/*` 下的服务（`LoginService`、`CharacterService`、`ConnectServerService`）。
- 状态：`CharacterState`（属性/背包等数据的唯一数据源）、`ScopeManager`（视野内对象）、`PartyManager`。
- 数据查找：`ItemDatabase`、`SkillDatabase`、`MapDatabase`、`NpcDatabase`、`AppearanceConfig`、`PlayerActionMapper`。
- 特性：`PacketHandlerAttribute`、`WorldInfoAttribute`、`NpcInfoAttribute`、`SubCodeHolder` 辅助类。
- 配置：`Constants`（按构建标志提供默认值）、`appsettings.json`（主机/端口、图形）。

## 网络细节
- 协议：Season 6，C1/C3 数据包结构；基于特性的处理器注册（`[PacketHandler(main, sub)]`）。
- `PacketRouter` 在 ConnectServer 与 GameServer 间切换模式；服务构建发送的数据包。
- 线程：数据包处理器通常在后台线程执行；通过 `MuGame.ScheduleOnMainThread` 封送 UI/场景更新。
- 连接流程：`ConnectServerService`（列出/选择服务器）→ `LoginService` → `CharacterService` → 经 `PacketRouter` 分发游戏数据包。
- 视野更新：`ScopeHandler` 管理生成/移除；`CharacterDataHandler` 更新属性/背包。

## 渲染与 UI
- 基于 MonoGame；使用虚拟 UI 分辨率（见 `appsettings.json` 与 `Constants` 中的基础 UI 宽高）。
- 地形/渲染控件位于 `Controls/Terrain` 与 `Controls/UI`；控件内部的 `UiScaler` 负责虚拟坐标到实际坐标的映射。
- 着色器内容位于 `Client.Main/Content`；DX/GL 后端不同，但共享通过条件编译处理的着色器源码。
- 光照标志与画质开关在 `Constants` 中配置（动态光照、缓冲池、渲染缩放、垂直同步）。

## 处理的数据格式
- BMD（模型/动画）、ATT（可行走属性）、MAP（高度图）、OZB/OZG（纹理）、CWS（摄像机）、OBJS（对象摆放）、LANG（本地化）、CAP（胶囊数据）、纹理图集。
- 数据读取器位于 `Client.Data/<FORMAT>` 目录，由 `Client.Main` 的加载器/管理器消费。

## 配置与环境
- 将 `Client.Main/Constants.cs` 中的 `DataPath` 设置为本地 MU 数据目录；Debug（Windows 路径）与 Release（相对路径）默认值不同。
- `Client.Main/appsettings.json`：主机/端口、协议版本、客户端版本/序列号、图形尺寸/全屏、日志级别。
- 不得提交专有数据或凭据；环境相关路径保留在本地。

## 构建与运行命令
- 还原工具：`dotnet tool restore`。
- 解决方案：`dotnet sln MuOnline.slnx list` / `dotnet build MuOnline.slnx`（仅有桌面环境的机器可构建下方单个平台项目）。
- 构建平台项目（Windows 需传递 MonoGame 框架属性）：
- `dotnet build ./MuWinDX/MuWinDX.csproj -c Debug -p:MonoGameFramework=MonoGame.Framework.WindowsDX`
- `dotnet build ./MuWinGL/MuWinGL.csproj -c Debug -p:MonoGameFramework=MonoGame.Framework.DesktopGL`
- `dotnet build ./MuLinux/MuLinux.csproj -c Debug`
- `dotnet build ./MuMac/MuMac.csproj -c Debug`
- 运行示例：
- DX11：`dotnet run --project ./MuWinDX/MuWinDX.csproj -f net10.0-windows -c Debug -p:MonoGameFramework=MonoGame.Framework.WindowsDX`
- GL：`dotnet run --project ./MuWinGL/MuWinGL.csproj -f net10.0-windows -c Debug -p:MonoGameFramework=MonoGame.Framework.DesktopGL`
- Linux：`dotnet run --project ./MuLinux/MuLinux.csproj -f net10.0 -c Debug`
- 发布：`dotnet publish <head>.csproj -c Release -r <rid> [-p:MonoGameFramework=...]`。

## 编码约定
- C# 14（.NET 10），4 空格缩进，Allman 大括号。
- 类型/方法使用 `PascalCase`，局部变量/字段使用 `camelCase`，异步方法以 `Async` 结尾。
- 遵循场景/处理器模式；处理器返回 `Task`，优先使用 async/await。
- 通过 `MuGame.ScheduleOnMainThread` 将 UI 修改封送到主线程。
- 平台相关引用仅隔离在平台项目中，不要混用 DX/GL 包。
- 避免大型内联数据；优先使用 `Core/Utilities` 中的配置与数据库。

## 线程模型
- MonoGame 渲染/更新在主线程；网络在后台线程异步执行。
- 任何影响渲染的 UI/场景/状态修改都使用 `MuGame.ScheduleOnMainThread`。
- `TaskScheduler` 限制每帧工作量；使用优先级入队以避免掉帧。

## 状态管理
- `CharacterState` 保存属性、位置、背包、技能；事件用于传播变化。
- `ScopeManager` 通过掩码 ID 跟踪视野内对象；使用提供的添加/更新/移除方法。
- `PartyManager` 处理队伍数据；`ServerInfo` 描述服务端端点。

## 场景流程
- `LoadScene` 处理启动/加载。
- `LoginScene` 管理凭据/服务器选择；`ServerConfigScene` 处理配置。
- `SelectCharacterScene` 用于选择角色。
- `GameScene` 编排游戏内世界、UI 与网络钩子。
- 测试场景（`TestScene`、`TestAnimationScene`）用于实验。

## 控件与 UI 组件
- 基类：`Controls/GameControl`（生命周期、事件、子控件），通用于 UI/世界。
- 地形：`Controls/TerrainControl`、`WalkableWorldControl`。
- UI 层位于 `Controls/UI`（HUD、面板）及 `Objects/Logo`（品牌展示）。
- 世界控件管理摄像机、选择与渲染通道。

## 对象与世界
- `Objects/PlayerObject`、`MonsterObject`、`NPCObject`、`DroppedItemObject`、`ModelObject`、`CursorObject`、`MapTileObject`。
- 特效/粒子位于 `Objects/Effects` 与 `Objects/Particles`。
- `Objects/Worlds/<WorldName>` 为特定地图配置地形资源与摆放（Lorencia、Noria、Devias、Arena、Icarus、Atlans、Login、SelectWorld）。
- 载具/翅膀位于 `Objects/Vehicle`、`Objects/Wings`。

## 着色器与内容管线
- 着色器源码位于 `Client.Main/Content`，通过条件编译保持 DX/GL 一致（如 `#if OPENGL` 块）。尽可能保持后端无关。
- 构建时选择的 `MonoGameFramework` 属性决定着色器配置（DesktopGL 与 WindowsDX）。Windows 平台项目必须传递它，使依赖项目还原匹配的内容管线目标。
- 添加/修改着色器时，同时测试 MuWinDX 与 MuWinGL 构建；确保效果参数与渲染控件/对象中的 C# 绑定保持一致。
- 新内容必须在对应平台项目中引用，确保复制到输出/发布目录。

## 数据工具与查找表
- `ItemDatabase`、`SkillDatabase`、`MapDatabase`、`NpcDatabase`、`CharacterClassDatabase` 为渲染与逻辑提供结构化信息。
- `AppearanceConfig` 映射模型/皮肤；`PlayerActionMapper` 将输入关联到动作。
- `WorldInfoAttribute` 与 `NpcInfoAttribute` 为类标注 ID 以便发现。

## 图形与性能开关
- `Constants`：渲染缩放、MSAA 开关、动态光照、GPU 光照、缓冲池、垂直同步、画质开关。
- 光照默认值：太阳方向/强度、阴影强度、高质量纹理开关。
- 调试标志：显示调试面板、包围盒、低画质开关；Debug 与 Release 默认值不同。
- Android 默认降低画质（渲染缩放、光照）以提升性能。

## 日志与诊断
- 日志级别在 `appsettings.json` 中配置（可将网络等命名空间设为 Trace）。
- Debug 构建默认开启调试面板并禁用背景音乐。
- 添加高开销工作时使用任务调度器优先级避免卡顿。

## 测试与验证
- 目前没有自动化测试套件；运行受影响的平台项目并记录命令。
- 冒烟检查：构建平台项目、连接服务器、登录、切换场景、基本移动/渲染、数据包收发正常。
- 添加测试时优先使用确定性数据夹具而非真实服务端。

## 贡献指南
- 保持提交简洁，使用现在时摘要（参考 Git 历史，如“bonfire improvements - sparks and smoke”）。
- PR：说明意图、受影响平台、执行过的命令；视觉改动附截图/录像；说明 `DataPath`/`appsettings` 预期。
- 尊重既有模式（数据包处理器、场景生命周期、任务调度）。

## 常见陷阱
- Windows 上遗漏 `-p:MonoGameFramework=...` → 还原错误的 MonoGame 包。
- `DataPath` 错误 → 资源缺失/黑屏。
- 从网络线程更新 UI → 崩溃；必须封送到主线程。
- 跨项目混用 DX 与 GL 引用 → 包还原冲突。
- 不得提交大型专有资源或密钥。
- 入队任务时忽略帧预算 → 卡顿；使用调度器优先级。

## 新改动快速检查清单
- 运行前配置本地 `DataPath` 与 `appsettings.json`。
- 使用正确的 MonoGame 属性构建受影响的平台项目。
- 通过 `MuGame.ScheduleOnMainThread` 封送 UI 修改。
- 使用 `[PacketHandler]` 添加/更新返回 `Task` 的数据包处理器。
- 在数据库/配置中修改 ID，避免内联硬编码。
- 在 PR 描述中记录运行/构建命令。

## 工作流（AI 助手）
对于非平凡改动：
- 先进行方案构思。
- 在实现前编写计划。
- 优先采用小而可验证的步骤。

如果存在相关 Claude 技能，请使用它们。
