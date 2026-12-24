Constants 快速参考
==================

配置值所在位置
--------------
- 文件：`Client.Main/Constants.cs`
- 默认值分三轮应用：
  1) 基础默认值（所有平台）
  2) Debug 覆盖（`#if DEBUG`）——开启调试面板、关闭音乐、设置 Windows 数据路径
  3) Android 覆盖（`#if ANDROID`）——为性能精简特效并降低渲染缩放

关键性能相关开关
----------------
- 渲染缩放：`RENDER_SCALE`（基础值 1.0，Android 0.75）。越低表示渲染像素越少（对帧率影响最大）。不通过配置文件加载；可在代码或暂停菜单中修改。
- 纹理过滤：`HIGH_QUALITY_TEXTURES`（基础值 true，Android false）。关闭后移除各向异性过滤，节省 GPU 时间。
- 草地：`DRAW_GRASS`（基础值 true，Android false）。禁用可减少过度绘制。
- 动态光照：`ENABLE_DYNAMIC_LIGHTS`（基础值 true，Android false）。禁用后移除地形/对象上的动态光源。
- 光照着色器：`ENABLE_DYNAMIC_LIGHTING_SHADER`、`ENABLE_TERRAIN_GPU_LIGHTING`（基础值 true，Android false）。禁用后切换为简化光照。
- 材质着色器：`ENABLE_ITEM_MATERIAL_SHADER`、`ENABLE_MONSTER_MATERIAL_SHADER`（基础值 true，Android false）。禁用后移除特殊的道具/怪物效果。
- 拖尾：`ENABLE_WEAPON_TRAIL`（基础值 true，Android false）。属于视觉效果，禁用可节省填充率。
- 集成显卡模式：`OPTIMIZE_FOR_INTEGRATED_GPU`（基础值 false，Android true）。使用更少的光源。
- MSAA：`MSAA_ENABLED`（基础值 false）。移动端保持关闭；开启会带来较大开销。
- 垂直同步/帧率：`DISABLE_VSYNC`（基础值 true）与 `UNLIMITED_FPS`（基础值 true）。如需限制帧率可开启垂直同步，追求最高性能则保持关闭。
- 合批优化：`ENABLE_BATCH_OPTIMIZED_SORTING`（基础值 true）。保持开启以节省绘制调用。

其他重要设置
------------
- 音频：`BACKGROUND_MUSIC`、`SOUND_EFFECTS` 及对应音量。
- UI：`SHOW_DEBUG_PANEL`、`DRAW_BOUNDING_BOXES`、`DRAW_BOUNDING_BOXES_INTERACTIVES`。
- 路径：`DataPath`（基础值：应用基础目录；Windows Debug：`C:\Games\MU_Red_1_20_61_Full\Data`），以及 `DataPathUrl`/`DefaultDataPathUrl`。
- 摄像机：偏航/俯仰、缩放及限制常量都定义在此处（一般无需修改）。

修改方式
--------
- 代码默认值：编辑 `Constants.cs`。
- 按构建配置覆盖：使用编译符号（`DEBUG`、`ANDROID`、`WINDOWS`）。
- 运行时调整：渲染缩放及许多开关已在暂停菜单中提供；其他配置修改后只能通过代码重新加载生效。
