# 仓库开发指南

本文件是 MuOnline 客户端项目的综合贡献者指南。

## 目标与范围
- 基于 .NET 10 与 MonoGame 3.8+ 构建的 MuOnline 客户端克隆项目。
- 使用 Season 6 协议；从 Season 20（1.20.61）客户端数据中读取资源。
- 面向 OpenMU 或任意兼容 S6 的服务端；仅用于教育与研究，不得提交专有数据。

## 关键：自动模式执行

**重要**：处理特定任务类别时，必须自动应用对应模式，无需用户另行提醒。这些是强制工作流，不是可选建议。

### 任务类别 → 必须应用的模式

| 当用户要求…… | 你必须自动…… |
|----------------|----------------|
| **构建/运行**项目、修复构建错误、配置环境 | 应用 muonline-build-and-run 技能：Windows 上始终传递 `-p:MonoGameFramework=...`，核对 `Constants.cs` 中的 `DataPath`，给出精确命令，并诊断常见故障（缺少数据、着色器错误、后端初始化失败） |
| **修改代码后**（编辑 `.cs` 文件、添加功能、修复缺陷） | 应用 muonline-build-and-run 技能：立即使用精确构建命令验证编译，测试受影响的平台项目（DX/GL/Linux），在宣称成功前报告构建状态 |
| **修复动画**、装备渲染、头盔可见性、骨骼挂点 | 应用 muonline-animation-and-equipment 技能：检查 `HelmModelRules.cs`，理解对象层级（`WorldObject`→`ModelObject`→`WalkerObject`→`Player/NPC/Monster`），区分单次动作与循环动作，测试 DX/GL 双后端，并检查骨骼变换 |
| **创建 UI 控件**、面板、窗口、HUD 元素 | 应用 muonline-ui-design 技能：定义包含 5 级背景深度与暖金色强调色的 Theme 类，实现静态表面缓存（`RenderTarget2D`），使用 `UiDrawHelper` 处理常见模式，确保正确释放资源，并以 `InventoryControl.cs` 为参考 |
| **优化性能**、减少掉帧、修复分配、减少绘制调用 | 应用 muonline-rendering-performance 技能：停止逐帧分配（`Draw/Update` 中禁止 LINQ），按纹理/特效合批，减少状态切换，检查 `Constants.cs` 画质开关（`RenderScale`、`UseMSAA`、`UseDynamicLight`），对比修改前后测量结果，并测试 DX/GL 一致性 |

### 执行规则

1. 根据用户请求**识别任务类别**
2. 从 `~/.codex/skills/*/SKILL.md` **读取对应技能**
3. **自动应用**技能中的全部模式（无需请求许可）
4. **遵循技能中的全部规则**（构建命令、文件结构、检查清单）
5. **声明**正在应用的技能：“正在应用 [技能名] 工作流处理该 [任务类别]”
6. **任何代码改动之后**：必须始终使用 muonline-build-and-run 技能验证编译，才能宣称任务完成

**示例：**
- 用户：“构建 Windows 版本” → 你：“正在应用 muonline-build-and-run 工作流。使用 `-p:MonoGameFramework=MonoGame.Framework.WindowsDX` 构建……”
- 用户：“优化 ModelObject 的性能” → 你：[修改代码] → “正在应用 muonline-build-and-run 工作流验证编译。构建 MuLinux 目标……”
- 用户：“戴头盔后头部消失” → 你：“正在应用 muonline-animation-and-equipment 工作流。检查 HelmModelRules.cs 中的头盔类型/职业可见性规则……”
- 用户：“创建商店 UI” → 你：“正在应用 muonline-ui-design 工作流。创建带有 Theme 类（5 级背景、金色强调色 #D4AF55）和静态表面缓存的控件……”
- 用户：“游戏运行很慢” → 你：“正在应用 muonline-rendering-performance 工作流。分析 Draw/Update 路径中的逐帧分配……”

**这一点不可协商。**如果任务匹配上述类别，必须自动读取并应用对应技能。

## 高层架构
- 平台项目（`MuWinDX`、`MuWinGL`、`MuLinux`、`MuMac`、`MuAndroid`、`MuIos`）是调用共享核心的薄启动层。
- `Client.Main` 承载渲染、场景、UI、网络、任务调度与游戏对象。
- `Client.Data` 解析 MU 资源格式并向核心提供数据。
- Windows 平台项目必须传递 `MonoGameFramework` 以选择正确的 MonoGame 包与着色器配置。
- `Client.Core` 承载与引擎无关的共享玩法、数据模型与网络逻辑；`GodotClient` 是基于 Godot 4.8 的客户端实现。

## 仓库布局
- `Client.Main/`：核心引擎与内容。
- 场景：`Client.Main/Scenes/`（`BaseScene`、`LoginScene`、`LoadScene`、`SelectCharacterScene`、`ServerConfigScene`、`GameScene` 及测试场景）。
- UI/世界控件：`Client.Main/Controls/`（地形、UI 基类 `GameControl`、世界控件）。
- 对象：`Client.Main/Objects/`（玩家、怪物、NPC、物品、特效、粒子、世界）。
- 世界：`Client.Main/Objects/Worlds/<WorldName>`（Lorencia、Noria、Devias、Arena、Icarus、Atlans、Login、SelectWorld）。
- 网络：`Client.Main/Networking/`（`PacketRouter`、`PacketBuilder`、处理器、服务）。
- 状态/逻辑：`Client.Main/Core/Client/`（`CharacterState`、`ScopeManager`、`PartyManager`、枚举）。
- 数据库/工具：`Client.Main/Core/Utilities/`（`ItemDatabase`、`SkillDatabase`、`MapDatabase`、`NpcDatabase`、`CharacterClassDatabase`、`AppearanceConfig`、`PlayerActionMapper`、`WorldInfoAttribute`、`NpcInfoAttribute`、`PacketHandlerAttribute`）。
- 模型：`Client.Main/Core/Models/`（`ScopeObject`、`ServerInfo`）。
- 图形/特效：`Client.Main/Graphics/`、`Client.Main/Effects/`。
- 内容/着色器：`Client.Main/Content/`。
- 数据读取器：`Client.Data/<FORMAT>`（BMD、ATT、MAP、OZB/OZG、CWS、OBJS、Texture、LANG、CAP、ModulusCryptor）。
- 编辑器：`Client.Editor/`（资源工具）。
- 共享 .NET 基准：`global.json` 固定 SDK 10，`Directory.Build.props` 定义 `NetBaselineTargetFramework`（`net10.0`）；解决方案为 `MuOnline.slnx`。

## 关键类与职责
- 核心入口/配置：`MuGame` 单例（启动、配置、类 DI 访问器、通过 `ScheduleOnMainThread` 进行主线程封送）。
- 场景：`BaseScene` 生命周期；`LoginScene`、`LoadScene`、`SelectCharacterScene`、`GameScene`、`ServerConfigScene` 及测试场景。
- 调度：`TaskScheduler`（带帧预算的优先级队列）。
- 网络：`PacketRouter`、`PacketBuilder`，`Networking/PacketHandling/Handlers/*` 下的处理器，`Networking/Services/*` 下的服务（`LoginService`、`CharacterService`、`ConnectServerService`）。
- 状态：`CharacterState`（属性、背包、技能）、`ScopeManager`（视野中的对象）、`PartyManager`。
- 渲染/UI：`Controls/GameControl` 基类；`WorldControl`、`TerrainControl`、`WalkableWorldControl`、`DynamicLight`、`ModelObject`、`MapTileObject`。
- 世界内容：`Objects/Worlds/*` 配置每张地图的地形/资源；载具与翅膀位于 `Objects/Vehicle`、`Objects/Wings`。
- 数据查找：`ItemDatabase`、`SkillDatabase`、`MapDatabase`、`NpcDatabase`、`CharacterClassDatabase`、`AppearanceConfig`、`PlayerActionMapper`。

## 网络细节
- Season 6 协议；处理器通过 `[PacketHandler(main, sub)]` 注册。
- `PacketRouter` 在 ConnectServer 与 GameServer 模式间切换；服务负责组装发送的数据包。
- 线程：数据包处理可能发生在非主线程，UI/场景修改必须通过 `MuGame.ScheduleOnMainThread` 封送至主线程。
- 流程：ConnectServer 列表/选择 → 登录 → 角色选择 → 游戏数据包驱动视野更新（`ScopeHandler`）与状态更新（`CharacterDataHandler`）。

## 渲染、UI 与着色器
- 基于 MonoGame；UI 使用虚拟分辨率（见 `Constants` 与 `appsettings.json`）。
- 控件负责坐标缩放；世界控件管理摄像机、选择与渲染通道。
- `Client.Main/Content` 中的着色器源码通过条件编译保持 DX/GL 一致；`MonoGameFramework` 属性选择着色器配置，Windows 构建必须传递该属性。
- 修改着色器时必须同时测试 `MuWinDX` 与 `MuWinGL`，并确保效果参数绑定与 C# 代码一致。
- 新增内容必须被引用，确保其复制到平台项目输出/发布目录。

## 数据格式
- 支持：BMD（模型/动画）、ATT（可行走属性）、MAP（高度图）、OZB/OZG（纹理）、CWS（摄像机）、OBJS（摆放）、LANG（本地化）、CAP（胶囊数据）、纹理图集。
- 读取器位于 `Client.Data/<FORMAT>`，数据供给 `Client.Main` 中的加载器。

## 配置与环境
- .NET 基准为 SDK 10 / C# 14，由 `global.json` 与 `Directory.Build.props` 集中配置；所有项目以 `$(NetBaselineTargetFramework)` 为目标框架（平台项目追加平台后缀）。
- 将 `Client.Main/Constants.cs` 中的 `DataPath` 设置为本地 MU 数据路径；调试版默认指向 Windows 路径，发布版使用相对路径 `Data`。
- `Client.Main/appsettings.json`：主机/端口、协议版本、客户端版本/序列号、图形（尺寸/全屏/UI 虚拟分辨率）、日志级别。
- 环境相关路径与凭据仅保留在本地，不得提交专有资源。

## 构建、运行与发布
- 首次还原工具：`dotnet tool restore`。
- 构建平台项目（Windows 必须传递 MonoGame 框架属性）：
  - DX11：`dotnet build ./MuWinDX/MuWinDX.csproj -c Debug -p:MonoGameFramework=MonoGame.Framework.WindowsDX`
  - OpenGL：`dotnet build ./MuWinGL/MuWinGL.csproj -c Debug -p:MonoGameFramework=MonoGame.Framework.DesktopGL`
  - Linux/macOS：`dotnet build ./MuLinux/MuLinux.csproj -c Debug` / `dotnet build ./MuMac/MuMac.csproj -c Debug`
- 运行示例：
  - DX11：`dotnet run --project ./MuWinDX/MuWinDX.csproj -f net10.0-windows -c Debug -p:MonoGameFramework=MonoGame.Framework.WindowsDX`
  - GL：`dotnet run --project ./MuWinGL/MuWinGL.csproj -f net10.0-windows -c Debug -p:MonoGameFramework=MonoGame.Framework.DesktopGL`
  - Linux：`dotnet run --project ./MuLinux/MuLinux.csproj -f net10.0 -c Debug`
- 发布：`dotnet publish <head>.csproj -c Release -r <rid> [-p:MonoGameFramework=...]`。

## 编码风格与模式
- C# 14（.NET 10），4 空格缩进，Allman 大括号；类型/方法使用 `PascalCase`，局部变量/字段使用 `camelCase`，异步方法以 `Async` 结尾。
- 遵循场景与数据包处理器模式；处理器返回 `Task`，优先使用 async/await。
- UI 修改必须通过 `MuGame.ScheduleOnMainThread` 封送到主线程。
- 各平台项目的 DX/GL 引用保持隔离，不要混用包。
- 使用数据库/配置管理 ID 与元数据，避免硬编码。

## 线程与调度
- MonoGame 渲染/更新在主线程；网络在后台异步执行。
- 任何影响渲染的 UI/场景/状态修改都使用 `MuGame.ScheduleOnMainThread`。
- `TaskScheduler` 执行帧预算；使用优先级入队以避免卡顿。

## 状态管理
- `CharacterState` 是玩家属性、背包、技能的唯一数据源；事件用于传播更新。
- `ScopeManager` 通过掩码 ID 管理视野内对象；使用提供的添加/更新/移除辅助方法。
- `PartyManager` 与 `ServerInfo` 处理队伍数据与服务端元数据。

## 场景流程
- `LoadScene` 启动/加载 → `LoginScene`/`ServerConfigScene` 处理凭据/服务器 → `SelectCharacterScene` → `GameScene`（游戏内编排）。
- 测试场景（`TestScene`、`TestAnimationScene`）可用于实验。

## 图形与性能开关
- `Constants` 控制渲染缩放、MSAA、动态光照、地形 GPU 光照、缓冲池、垂直同步与画质标志。
- 光照默认值（太阳方向/强度）与调试标志随构建配置变化（Debug 开启调试面板并禁用背景音乐）。
- Android 默认降低画质以提升性能。

## 日志与诊断
- 在 `appsettings.json` 中配置日志级别；诊断网络问题时可将对应命名空间设为 `Trace`。
- 添加高开销任务时使用调度器优先级，避免帧停顿。

## 测试与验证
- 目前尚无自动化测试套件；最低要求是构建并运行受影响的平台项目，然后冒烟验证登录/场景切换/渲染/移动，并在 PR 中记录命令。
- 添加测试时优先使用确定性测试夹具，而非连接真实服务端。

## 贡献指南
- 提交：使用简洁的现在时摘要（参考历史记录，如“bonfire improvements - sparks and smoke”）；将相关改动分组提交。
- PR：说明意图、受影响平台、执行的命令；视觉改动附截图/录像；注明 `DataPath`/`appsettings` 预期，并说明已验证的后端（DX/GL）。
- 尊重既有模式（处理器、场景、调度）；控制改动范围。

## 常见陷阱
- Windows 上遗漏 `-p:MonoGameFramework=...` → 恢复错误的 MonoGame 包与着色器。
- `DataPath` 错误 → 资源缺失/黑屏。
- 从网络线程更新 UI → 崩溃；必须封送。
- 跨项目混用 DX/GL 引用 → 还原/构建冲突。
- 未设置优先级就入队重任务 → 掉帧。
- 禁止提交专有 MU 数据或密钥。

## 提交 PR 前的快速检查清单
- 配置本地 `DataPath` 与 `appsettings.json`。
- 使用正确的 `MonoGameFramework` 构建/运行对应平台项目。
- 通过 `MuGame.ScheduleOnMainThread` 封送 UI/状态修改。
- 使用 `[PacketHandler]` 添加/调整返回 `Task` 的数据包处理器。
- 在数据库/配置中更新或查找 ID，避免硬编码。
- 为 PR 描述记录执行过的命令；UI 改动附上可视结果。

## 工作流（AI 助手）
对于非平凡改动：
- 先进行方案构思。
- 在实现前编写计划。
- 优先采用小而可验证的步骤。

如果存在相关 Codex 技能，请使用它们。
