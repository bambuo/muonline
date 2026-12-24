# MuOnline Clone

<div align="center">

[![.NET Version](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/download/dotnet/10.0)
[![MonoGame](https://img.shields.io/badge/MonoGame-3.8+-E73C00?logo=nuget)](https://www.monogame.net/)
[![License](https://img.shields.io/badge/License-Educational-blue)](#license)
[![Build Status](https://github.com/xulek/muonline/workflows/Build%20and%20Publish/badge.svg)](https://github.com/xulek/muonline/actions)
[![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/xulek/muonline)

**基于 .NET 10 与 MonoGame 框架实现的跨平台 MuOnline 客户端。**

[功能特性](#-功能特性) • [快速开始](#-快速开始) • [构建项目](#-构建项目) • [架构概览](#-架构概览) • [参与贡献](#-参与贡献)

</div>

---

> **⚠️ 教育用途声明**
> 本项目仅用于**教育与研究目的**，旨在探索游戏客户端架构、网络协议，以及使用 .NET 与 MonoGame 进行跨平台开发。这是一个非商业的开源学习项目，用于演示逆向工程与游戏开发相关概念。

---

## 演示

https://youtu.be/_ekXCQI2byE

## Godot 客户端

使用已安装 **.NET SDK 10** 的 **Godot 4.8 .NET** 打开 [GodotClient/project.godot](GodotClient/project.godot)。将 `MU_DATA_ROOT` 设置为本地 Season 20（1.20.61）的 `Data` 目录，该目录应包含 `Player`、`Item`、`Local` 以及 `WorldN` 地形目录。默认路径为 `GodotClient/Data`。

```sh
dotnet build ./GodotClient/GodotClient.csproj -c Debug
MU_DATA_ROOT=/path/to/Data godot --path ./GodotClient
```

在登录界面中使用你的 Season 6 OpenMU 账号与 ConnectServer 地址。默认值为 `127.0.0.1:44405`。点击**离线演示**按钮会使用同一套本地资源打开示例角色列表与 Lorencia。使用 WASD 或方向键移动，按住 Shift 奔跑，按 I 打开背包，按 K 打开技能，按 B 打开商店，按 Esc 返回登录界面。

在线游戏中按 Enter 并提交 `/move Devias` 或 `/move Lorencia` 可使用 OpenMU 的传送命令。服务端会检查角色等级与 Zen。请确保数据根目录中保留目标地图所需地形文件，例如 Lorencia 对应 `World1`，Devias 对应 `World3`。场景准备完成后，HUD 会显示新地图与所在瓦片。

按 `Space` 进行普通攻击。在 `K` 技能窗口中选择技能即可绑定到 `Q`，按 `Q` 施放。目标型技能会选取范围内最近的目标，范围型技能沿主角当前朝向施放。

技能 `2, 3, 4, 5, 8, 9, 10, 12, 14, 17, 39, 41, 42, 43` 会加载原版 Season 20 的 `Effect` 纹理与 `Skill` BMD 模型，包括动画帧和原版音效。其他技能保留彩色程序化回退效果。

技能图标从原版 `Interface/newui_skill*.OZJ` 与 `newui_command.OZJ` 图集中切片（每格 20×28 像素），显示在技能窗口和 `Q` 快捷栏中。背包格子与商店条目会将每件道具的 `Local/item.bmd` 模型渲染为缓存的 64×64 缩略图；没有模型的物品继续显示按分组着色的编号占位。

装备与饰品渲染会解析 Season 6 外观标志（道具等级、卓越、远古、翅膀等级/类型以及左右手分组），同时读取已穿戴的背包槽位。+7/+9/+10 或带卓越/远古属性的护甲与武器使用移植的 `ItemMaterial` 发光与流光着色器；攻击时会绘制按道具品质变色的武器拖尾；左手会加载盾牌/副手武器，右手加载主武器。翅膀与披风挂在背部骨骼上并以 Alpha 混合渲染；暗黑领主披风会飘动，`Wing403` 会应用原客户端骨骼挂点的光晕与光标特效。辅助/宠物槽位物品与外观标志会加载经典的暗黑马、尤尼里亚、迪诺兰特以及黑/蓝/金/红芬里尔坐骑，各自拥有待机/奔跑/技能动画和对应的骑乘动作集。离线演示会装备 +13 卓越长剑、+9 护甲套装、远古头盔与翅膀用于视觉核对；设置 `MU_SPIKE_EQUIP_DEMO=0` 可关闭，设置 `MU_SPIKE_DEMO_WING_INDEX=416` 可预览 `Wing403`，设置 `MU_SPIKE_DEMO_MOUNT=12` 或 `MU_SPIKE_DEMO_PET_ITEM=4` 可预览骑乘角色。

辅助道具中的非骑乘跟随宠物也会被渲染，包括守护天使、撒旦（`helper01/02`）、恶魔、守护之灵、鲁道夫、熊猫、骷髅与独角兽。它们的缩放读取自 `Local/pet.bmd`，会在主人身边环绕、上下浮动；旧式发光贴图宠物使用加法混合；坐骑下马时它们仍保持显示。`MU_SPIKE_DEMO_PET_ITEM=0/1/64/67/106/123` 可分别预览各类跟随宠物。运行时会应用 `EncTerrain*.att` 中的地形 `SafeZone` 标志：进入安全区地块会隐藏坐骑，并将骑乘者切回地面待机/行走/奔跑动作；离开安全区后恢复坐骑与骑乘动作。现代 Season 20 翅膀模型会自动在同一背部骨骼锚点组合同名的 `*_core1` / `*_core2` 发光 BMD 叠层；模型内嵌的披风/翅膀发光纹理会通过标准 BMD 材质管线加载。

也可以使用鼠标操作。左键点击可行走地面会使用地形寻路移动过去；左键点击角色或怪物会选中目标，近距离目标立即攻击，远距离目标会先接近再攻击。右键点击战斗目标会对其施放当前绑定技能，右键点击地面会朝该位置瞄准范围技能。打开的 UI 面板会保留自己的鼠标输入。

静态场景使用地图的 `WorldN/EncTerrainN.obj` 摆放文件以及 `ObjectN` 中的 BMD 模型。仅有地形的资源包会生成植被与地形装饰。Lorencia 与 Devias 还会生成包含房屋、水井与路边灯笼的原版聚落。场景会随地图加载和卸载。

无头协议冒烟测试会在端口 44405 与 55901 上启动本地测试服务端；成功时退出码为 0。

```sh
MU_SPIKE_NET=1 godot --headless --path ./GodotClient
```

若要进行真实协议冒烟测试，请设置 `MU_SPIKE_LIVE=1` 以及 `MU_LOGIN_USERNAME`、`MU_LOGIN_PASSWORD`；如有需要，再设置 `MU_CONNECT_HOST` 与 `MU_CONNECT_PORT`。测试账号需要已有角色。

---

## 🎮 功能特性

- **🌐 跨平台支持** - Windows（OpenGL/DirectX）、Linux、macOS、Android 与 iOS
- **🎨 完整 3D 渲染** - 基于 MonoGame 的图形引擎，支持动态光照与特效
- **🎯 双图形后端** - 可在 OpenGL（兼容性更好）与 DirectX 11（性能更好）之间选择
- **📦 原版数据兼容** - 支持 Season 20（1.20.61）游戏数据文件
- **🔌 网络协议** - 实现 Season 6（S6）协议
- **🎯 支持多人游戏** - 完整的网络栈与数据包处理系统
- **🖼️ 自定义 UI 系统** - 使用虚拟坐标的分辨率无关 UI
- **🗺️ 地形渲染** - 基于高度图的地形，并支持可行走属性
- **🏃 角色动画** - BMD 骨骼动画系统
- **💡 实时光照** - 支持着色器的动态光照
- **⚡ 性能优化** - 多线程数据包处理与主线程调度

## 📋 前置要求

### 必需软件

| 组件 | 版本 | 下载链接 |
|------|------|----------|
| **.NET SDK** | 10.0+ | [下载](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) |
| **Git** | 最新版 | [下载](https://git-scm.com/downloads) |
| **MuOnline 数据** | Season 20（1.20.61） | [下载](https://full-wkr.mu.webzen.co.kr/muweb/full/MU_Red_1_20_61_Full.zip) |
| **S6 数据补丁** | Season 6 | [下载](https://drive.google.com/file/d/1vP1AfTDl5A22tmIJH5NzyofeFXw_Sut0/view?usp=sharing) |

### 各平台要求

<details>
<summary><b>⊞ Windows</b></summary>

- Windows 10/11（64 位）
- Visual Studio 2022（可选，用于 IDE 支持）

**图形后端选项：**
- **OpenGL（MuWinGL）** - 硬件兼容性更好，可在较旧 GPU 上运行
- **DirectX 11（MuWinDX）** - 在现代硬件上性能更好，仅限 Windows

**建议：**优先尝试 DirectX 以获得最佳性能。如果遇到图形问题或使用较旧硬件，再使用 OpenGL。
</details>

<details>
<summary><b>🐧 Linux</b></summary>

- 兼容大多数 x64 发行版
- 需要安装以下软件包：`libgdiplus`、`libopenal-dev`
```bash
# Ubuntu/Debian
sudo apt-get install libgdiplus libopenal-dev

# Fedora
sudo dnf install libgdiplus openal-soft-devel
```
</details>

<details>
<summary><b>🍎 macOS</b></summary>

- macOS 11.0+（Big Sur 或更高版本）
- Xcode Command Line Tools
```bash
xcode-select --install
```
</details>

<details>
<summary><b>📱 Android</b></summary>

- Android SDK（API Level 21+）
- Java Development Kit（JDK）11 或更高版本
</details>

<details>
<summary><b>📱 iOS</b></summary>

- 已安装 Xcode 的 macOS
- 有效的 Apple Developer 账号（用于真机部署）
- iOS 10.0+ 目标版本
</details>

## 🚀 快速开始

### 1️⃣ 克隆仓库

```bash
git clone https://github.com/xulek/muonline.git
cd muonline
```

### 2️⃣ 下载游戏数据

本客户端需要 **Season 20（1.20.61）** 客户端数据文件提供资源（模型、纹理、地图），但通信使用 **Season 6 协议**。

1. 下载：[MU Red 1.20.61 完整数据](https://full-wkr.mu.webzen.co.kr/muweb/full/MU_Red_1_20_61_Full.zip)
2. 将压缩包解压到本机某个目录
3. 记下 `Data` 文件夹的路径

### 3️⃣ 配置数据路径

打开 `Client.Main/Constants.cs`，修改第 25 行：

```csharp
// Windows
public static string DataPath = @"C:\Games\MU_Red_1_20_61_Full\Data";

// Linux/macOS
public static string DataPath = "/home/user/Games/MU_Red_1_20_61_Full/Data";
```

### 4️⃣ 配置服务器参数

编辑 `Client.Main/appsettings.json`：

```json
{
  "MuOnlineSettings": {
    "ConnectServerHost": "localhost",
    "ConnectServerPort": 44405,
    "ProtocolVersion": "Season6",
    "ClientVersion": "1.04d",
    "ClientSerial": "0123456789ABCDEF"
  }
}
```

### 5️⃣ 搭建服务端（推荐：OpenMU）

本客户端设计用于配合 **[OpenMU](https://github.com/MUnique/OpenMU)** 使用，这是一个开源的 MuOnline 服务端实现。

**使用 Docker 快速启动：**

```bash
# 下载并运行 OpenMU 服务端
curl -o docker-compose.yml https://raw.githubusercontent.com/MUnique/OpenMU/master/deploy/all-in-one/docker-compose.yml
docker-compose up -d
```

服务端启动后可通过 `localhost:44405` 连接（与客户端默认配置一致）。

**替代方案：**也可以连接任何兼容 Season 6 的 MuOnline 服务器。

### 6️⃣ 还原工具并构建

```bash
# 还原 .NET 工具
dotnet tool restore

# 构建解决方案（MuOnline.slnx 管理全部项目；若未安装移动端工作负载，
# 可直接构建下方的单个平台项目）
dotnet build MuOnline.slnx
```

### 7️⃣ 运行客户端

```bash
# Windows（DirectX 11 - 推荐）
dotnet run --project ./MuWinDX/MuWinDX.csproj -f net10.0-windows -c Debug -p:MonoGameFramework=MonoGame.Framework.WindowsDX

# Windows（OpenGL - 兼容性更好）
dotnet run --project ./MuWinGL/MuWinGL.csproj -f net10.0-windows -c Debug -p:MonoGameFramework=MonoGame.Framework.DesktopGL

# Linux
dotnet run --project ./MuLinux/MuLinux.csproj -f net10.0 -c Debug

# macOS
dotnet run --project ./MuMac/MuMac.csproj -f net10.0 -c Debug
```

## 🔨 构建项目

### 项目结构

```
muonline/
├── MuOnline.slnx          # .NET 10 解决方案（包含全部项目）
├── global.json           # 固定 .NET 10 SDK 功能带
├── Directory.Build.props # 集中式 net10.0 基准
├── Client.Core/          # 与引擎无关的共享游戏核心
├── Client.Data/          # 数据文件读取器（BMD、ATT、MAP、OZB 等）
├── Client.Main/          # 核心游戏引擎、网络、UI、游戏逻辑
├── Client.Editor/        # 资源编辑器工具
├── GodotClient/          # Godot 4.8 .NET 客户端
├── Tools/BmdTool/        # BMD 检查工具
├── MuWinGL/              # Windows OpenGL 可执行项目（MonoGame.Framework.DesktopGL）
├── MuWinDX/              # Windows DirectX 11 可执行项目（MonoGame.Framework.WindowsDX）
├── MuAndroid/            # Android 可执行项目
├── MuIos/                # iOS 可执行项目
├── MuLinux/              # Linux 可执行项目
└── MuMac/                # macOS 可执行项目
```

### 开发构建（按平台项目）

> 为避免移动端工作负载缺失并保证还原结果可预期，请一次只清理/构建一个平台项目。

```bash
# Windows DirectX（推荐）
dotnet clean MuWinDX/MuWinDX.csproj && dotnet build MuWinDX/MuWinDX.csproj -c Debug -p:MonoGameFramework=MonoGame.Framework.WindowsDX

# Windows OpenGL
dotnet clean MuWinGL/MuWinGL.csproj && dotnet build MuWinGL/MuWinGL.csproj -c Debug -p:MonoGameFramework=MonoGame.Framework.DesktopGL

# Linux
dotnet clean MuLinux/MuLinux.csproj && dotnet build MuLinux/MuLinux.csproj -c Debug

# macOS
dotnet clean MuMac/MuMac.csproj && dotnet build MuMac/MuMac.csproj -c Debug

# Android（需要安装 Android 工作负载）
dotnet workload restore
dotnet clean MuAndroid/MuAndroid.csproj && dotnet build MuAndroid/MuAndroid.csproj -c Debug

# iOS（需要 macOS + Xcode + iOS 工作负载）
dotnet workload restore
dotnet clean MuIos/MuIos.csproj && dotnet build MuIos/MuIos.csproj -c Debug
```

### 发布构建

构建产物会输出到 `bin/Release/` 目录。

#### Windows

```bash
# DirectX 11（现代硬件推荐）
dotnet publish ./MuWinDX/MuWinDX.csproj -c Release -r win-x64 -o publish-dx -p:MonoGameFramework=MonoGame.Framework.WindowsDX

# OpenGL（硬件兼容性更好）
dotnet publish ./MuWinGL/MuWinGL.csproj -c Release -r win-x64 -o publish-gl -p:MonoGameFramework=MonoGame.Framework.DesktopGL
```

GitHub Actions 工作流会在每次推送到 `main` 时自动构建**两种** Windows 版本（OpenGL 与 DirectX），并发布到 GitHub Pages。

#### Linux

```bash
dotnet publish ./MuLinux/MuLinux.csproj -f net10.0 -c Release -r linux-x64 --self-contained
```

#### macOS

```bash
dotnet publish ./MuMac/MuMac.csproj -f net10.0 -c Release
```

#### Android

```bash
dotnet publish ./MuAndroid/MuAndroid.csproj -f net10.0-android -c Release \
  -p:AndroidSdkDirectory="<path-to-android-sdk>" \
  -p:JavaSdkDirectory="<path-to-jdk-11>" \
  -p:AcceptAndroidSdkLicenses=True
```

#### iOS

```bash
# 需要安装 Xcode 并配置有效签名证书的 macOS
dotnet publish ./MuIos/MuIos.csproj -f net10.0-ios -c Release
```

## 🏗️ 架构概览

### 高层设计

本项目采用分层架构，保持各层职责清晰分离：

```
┌─────────────────────────────────────────────────────────┐
│                       平台层                             │
│  (MuWinGL/MuWinDX, MuLinux, MuMac, MuAndroid, MuIos)    │
└─────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────┐
│                  Client.Main（核心）                     │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐   │
│  │    场景      │  │    网络层    │  │    渲染      │   │
│  │ (登录/游戏)  │  │  (S6 协议)   │  │  (MonoGame)  │   │
│  └──────────────┘  └──────────────┘  └──────────────┘   │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐   │
│  │   游戏对象   │  │    UI 系统   │  │   世界系统   │   │
│  │  (玩家/NPC)  │  │ (GameControl)│  │   (地形)     │   │
│  └──────────────┘  └──────────────┘  └──────────────┘   │
└─────────────────────────────────────────────────────────┘
                           ↓
┌─────────────────────────────────────────────────────────┐
│              Client.Data（数据读取器）                   │
│      BMD • ATT • MAP • OZB • OZG • CWS • OBJS           │
└─────────────────────────────────────────────────────────┘
```

### 关键系统

#### 🎬 场景管理
- **模式：**有限状态机
- **实现：**`BaseScene` 基类及 `LoginScene`、`LoadScene`、`GameScene`
- **世界切换：**通过 `ChangeWorldAsync<T>()` 动态加载世界

#### 🌐 网络
- **架构：**面向服务，基于特性路由
- **协议：**Season 6（C1/C3 数据包结构）
- **组件：**
  - `PacketRouter` - 双模式路由（ConnectServer/GameServer）
  - `[PacketHandler]` - 基于特性的处理器注册
  - 服务层 - `LoginService`、`CharacterService`、`ConnectServerService`
- **线程安全：**异步数据包处理配合主线程调度

#### 🎮 游戏对象
- **继承结构：**`WorldObject` → `PlayerObject`、`MonsterObject`、`NPCObject`、`DroppedItemObject`
- **管理：**`ScopeManager` 负责对象可见性与生命周期
- **动画：**BMD 骨骼动画系统

#### 🖼️ UI 系统
- **模式：**分层组件模型
- **基类：**`GameControl`，带生命周期方法
- **缩放：**通过 `UiScaler` 实现虚拟分辨率（1280×720）
- **事件：**Click、Focus、Blur、SizeChanged

#### ⚡ 线程模型
- **主线程：**MonoGame 渲染与 UI 更新
- **网络线程：**异步数据包处理
- **线程封送：**使用 `MuGame.ScheduleOnMainThread(Action)` 保证线程安全
- **任务调度器：**带背压控制的优先级队列

## 📁 文件格式支持

| 格式 | 描述 | 用途 |
|------|------|------|
| **BMD** | 3D 模型与骨骼动画 | 角色、怪物、道具、NPC |
| **ATT** | 地形可行走属性 | 碰撞检测、寻路 |
| **MAP** | 地形高度图数据 | 3D 地形渲染 |
| **OZB/OZG** | 压缩纹理格式 | 模型与 UI 纹理 |
| **CWS** | 摄像机行走/平移脚本 | 过场镜头运动 |
| **OBJS** | 对象摆放数据 | 地图装饰与静态对象 |

## 🔧 配置

### Constants.cs（Client.Main/Constants.cs:25）

Debug 与 Release 构建使用不同配置：

**Debug 设置：**
- `SHOW_DEBUG_PANEL: true` - 显示 FPS、位置、网络统计
- `UNLIMITED_FPS: true` - 为测试禁用垂直同步
- `DataPath` - 数据文件的绝对路径

**Release 设置：**
- `SHOW_DEBUG_PANEL: false`
- `DataPath` - 相对于可执行文件位置

**渲染选项：**
- `RENDER_SCALE: 2.0` - 超采样倍率
- `ENABLE_DYNAMIC_LIGHTING_SHADER: true` - 基于 GPU 的动态光照
- `MSAA_ENABLED: false` - 多重采样抗锯齿（会影响性能）

### appsettings.json（Client.Main/appsettings.json）

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Client.Main.Networking": "Trace"
    }
  },
  "MuOnlineSettings": {
    "ConnectServerHost": "localhost",
    "ConnectServerPort": 44405,
    "ProtocolVersion": "Season6",
    "ClientVersion": "1.04d",
    "ClientSerial": "0123456789ABCDEF",
    "Graphics": {
      "Width": 1280,
      "Height": 720,
      "IsFullScreen": false,
      "UiVirtualWidth": 1280,
      "UiVirtualHeight": 720
    }
  }
}
```

## 🎨 图形后端对比

### Windows：OpenGL 与 DirectX 11

| 特性 | OpenGL（MuWinGL） | DirectX 11（MuWinDX） |
|------|-------------------|------------------------|
| **性能** | 良好 | 优秀（现代 GPU） |
| **兼容性** | 优秀（较旧硬件） | 仅 Windows 10/11 |
| **着色器模型** | 3.0（vs_3_0/ps_3_0） | 4.0（vs_4_0/ps_4_0） |
| **画面质量** | 一致 | 一致 |
| **跨平台** | 是（与 Linux/macOS 相同） | 仅 Windows |
| **稳定性** | 非常稳定 | 稳定（已修复 GPU 同步问题） |

### 何时选择 OpenGL（MuWinGL）
- ✅ 较旧 GPU 或集成显卡
- ✅ 需要与 Linux/macOS 完全一致的渲染效果
- ✅ 使用 DirectX 时遇到显卡驱动问题
- ✅ 需要更好的虚拟化/远程桌面兼容性

### 何时选择 DirectX（MuWinDX）
- ✅ 现代独立显卡（NVIDIA/AMD）
- ✅ 希望在 Windows 上获得最佳性能
- ✅ 已安装最新显卡驱动
- ✅ 支持 DirectX 11 的 Windows 10/11

### 技术说明

两个版本产生**完全一致的视觉效果**，但使用不同的渲染路径：

**着色器兼容性：**
- 所有着色器都通过条件编译（`#if OPENGL`）同时支持两种后端
- DirectX 版本包含 GPU 缓冲区同步修复
- 显式顶点声明确保内存布局正确

**已修复问题（DirectX）：**
- ✅ 缓冲池中的 GPU/CPU 竞争条件（目前 DirectX 已禁用缓冲池）
- ✅ C# 与 HLSL 着色器之间的顶点步长不匹配
- ✅ UI 渲染中的异步模型加载死锁
- ✅ 阴影渲染伪影

## 🐛 故障排查

<details>
<summary><b>❌ 出现“Data path not found”错误</b></summary>

**解决方案：**确保 `Client.Main/Constants.cs` 中的 MU 数据文件路径正确。

```csharp
public static string DataPath = @"C:\Games\MU_Red_1_20_61_Full\Data";
```

确认该路径存在，并包含 `Data/Player.bmd`、`Data/Item` 等文件/目录。
</details>

<details>
<summary><b>❌ 无法连接服务器</b></summary>

**解决方案：**检查以下项目：
1. 服务端正在运行（OpenMU 可通过 `docker ps` 查看运行中的容器）
2. `appsettings.json` 中的主机/端口正确
3. 防火墙未拦截端口 44405
4. 协议版本与服务端一致（Season6）
</details>

<details>
<summary><b>❌ 黑屏 / 图形未加载</b></summary>

**解决方案：**
1. 确认数据文件完整（必要时重新解压）
2. 检查 `Constants.cs` 中的着色器设置：
   ```csharp
   public const bool ENABLE_DYNAMIC_LIGHTING_SHADER = true;
   ```
3. 更新显卡驱动
4. 尝试在 Constants.cs 中禁用 MSAA
5. **如果使用 DirectX：**改为尝试 OpenGL 版本（MuWinGL）
</details>

<details>
<summary><b>❌ DirectX：画面异常、物体闪烁或“爆炸”</b></summary>

**解决方案：**
这些问题已在最新版本中修复。如果仍然出现：

1. 从 GitHub **更新到最新版本**
2. **清理后重新构建：**
   ```bash
   dotnet clean ./MuWinDX/MuWinDX.csproj
   dotnet build ./MuWinDX/MuWinDX.csproj -p:MonoGameFramework=MonoGame.Framework.WindowsDX
   ```
3. **改用 OpenGL 版本**作为回退：
   ```bash
   dotnet run --project ./MuWinGL/MuWinGL.csproj -f net10.0-windows -c Debug -p:MonoGameFramework=MonoGame.Framework.DesktopGL
   ```

**已修复内容：**
- 动态缓冲池中的 GPU/CPU 竞争条件
- 自定义着色器中的顶点声明不匹配
- 背包渲染时的异步加载死锁
</details>

<details>
<summary><b>❌ DirectX：打开背包时客户端卡死</b></summary>

**解决方案：**
已在最新版本中修复。该问题是异步模型加载阻塞主线程导致的。

如果仍然卡死：
1. 更新到最新代码
2. 确认使用的是已修复的 `BmdPreviewRenderer.cs`（会检查 `modelTask.IsCompleted`）
3. 暂时切换到 OpenGL 版本
</details>

<details>
<summary><b>❌ Linux：“libopenal.so not found”</b></summary>

**解决方案：**
```bash
# Ubuntu/Debian
sudo apt-get install libopenal-dev libgdiplus

# Fedora
sudo dnf install openal-soft-devel libgdiplus
```
</details>

<details>
<summary><b>❌ 移动平台构建错误</b></summary>

**解决方案：**进行桌面端开发时可禁用移动端目标：
```bash
dotnet build /p:EnableMobileTargets=false
```
</details>

## 🤝 参与贡献

欢迎参与贡献！这是一个教育性质项目，鼓励学习与实验。

### 贡献指南

1. **Fork** 仓库
2. **创建**功能分支（`git checkout -b feature/amazing-feature`）
3. **提交**你的改动（`git commit -m 'Add amazing feature'`）
4. **推送**分支（`git push origin feature/amazing-feature`）
5. **发起** Pull Request

### 代码风格

- 遵循现有代码模式与架构
- 网络操作使用 `async/await`
- 通过 `MuGame.ScheduleOnMainThread()` 将 UI 更新封送到主线程
- 为公共 API 添加 XML 文档注释
- 遵循 [C# 编码约定](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)

### 报告问题

发现错误或有疑问？请在 GitHub 上[提交 Issue](https://github.com/xulek/muonline/issues)。

## 📚 其他资源

- **CLAUDE.md** - 完整的开发者文档
- **OpenMU 服务端** - https://github.com/MUnique/OpenMU
- **MonoGame 文档** - https://docs.monogame.net/
- **.NET 10.0 文档** - https://docs.microsoft.com/en-us/dotnet/

## 📄 许可证

本项目仅用于**教育与研究目的**。

### 重要法律说明

- 本项目是展示游戏客户端架构的**非商业**教育项目
- 仓库中的代码按原样提供，仅用于学习
- 作者不对本软件的错误使用承担责任

**协议实现说明：**Season 6 网络协议实现基于公开资料与逆向研究，仅用于教育目的。

**推荐用途：**
- 学习游戏客户端架构
- 研究网络协议设计
- 理解跨平台 .NET 开发
- 探索 MonoGame 框架能力
- 研究与教育项目

---

<div align="center">

**用 ❤️ 为游戏开发社区制作**

[⬆ 返回顶部](#muonline-clone)

</div>
