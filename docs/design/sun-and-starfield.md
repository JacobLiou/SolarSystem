# 深空星域与太阳光晕——实现设计(HOW)

> 文档状态:active
> 适用边界:TASK-003 交付的视觉 L1 实现方案与 theme.json 契约;行为契约见 [spec](../spec/data-and-behavior-contract.md) §6(占位渲染约定已被本文取代的部分以本文为准)
> 可执行结论:①所有视觉参数改 theme.json,不动 shader;②新视觉元素先在此登记方案再实现;③截图证据必须经 sRGB 转换
> 下次复查:2027-03-17
> 关联任务:TASK-003

## 一、调色板契约(`src/data/theme.json`)

换一份 theme.json 即换一套氛围(V2 主题化通路)。校验由 [ThemeCatalog](../../src/core/ThemeCatalog.cs) 执行,单元测试覆盖。

| 字段 | 类型 | 范围 | 消费方 |
|---|---|---|---|
| `background.top` / `bottom` | hex | `#RRGGBB` | 星域渐变 |
| `stars.colorHex` / `brightColorHex` | hex | `#RRGGBB` | 底星 / 亮星 |
| `stars.cellSizePx` | number | 16..128 | 星星网格粒度 |
| `stars.density` | number | 0.01..1.0 | 每格出星概率 |
| `stars.maxSizePx` | number | 0.5..4 | 最大星径 |
| `stars.twinkleSpeed` / `twinkleAmount` | number | 0.1..5 / 0..1 | 闪烁 |
| `sun.glowColorHex` | hex | `#RRGGBB` | 太阳光晕 |
| `sun.glowDiameterPx` | number | 64..1024 | 光晕 quad 直径 |
| `sun.pulsePeriodSec` / `pulseAmount` | number | 0.5..30 / 0..0.5 | 脉动呼吸 |
| `accent.primaryHex` / `secondaryHex` | hex | `#RRGGBB` | **TASK-004 轨道霓虹 / TASK-005 HUD**(已声明,待消费) |

`sun` 段缺失时回退默认值;其余段必填(报中文错误,禁止静默降级)。

## 二、星域方案

- **结构**:`CanvasLayer(layer=-10)` + 全屏 `ColorRect` + `starfield.gdshader`——屏幕固定,不随相机(远景星物理上无穷远)
- **算法**:网格哈希(固定种子 42,可复现)→ 双层星(细密底星 cell=44px + 稀疏亮星 cell×2.6)+ `1/d` 软光点 + `TIME` 正弦闪烁(每星相位由哈希决定)
- **底色**:垂直渐变 + 轻微暗角(中心略上移 y=0.42,构图重心)
- **参数化**:shader 全部 uniform,由 `StarfieldController.ApplyTheme` 注入

## 三、太阳方案

- **结构**:`SunNode(MeshInstance2D + QuadMesh)` + `sun_glow.gdshader`,`blend_add`(光是加出来的)
- **分层**:核心软边圆盘(planets.json 的 `sun.sizePx`)+ 三层指数衰减光晕(`×1.4 / ×3.2 / ×6.5` 核心半径)+ 脉动(只作用于光晕,核心稳定)
- **HDR**:核心输出 ×2.0(>1.0)触发 WorldEnvironment 的 glow(`glow_intensity=0.55`,`hdr_threshold=1.05`)——克制的泛光,不糊
- **前提**:`project.godot` 开 `viewport/hdr_2d=true`(Forward+ 下 2D 走线性 HDR 缓冲)

## 四、HDR 2D 与截图陷阱(重要)

`hdr_2d` 开启后,viewport 缓冲为**线性空间**:

- 窗口呈现时引擎做 linear→sRGB 转换 → **屏幕所见正确**
- `viewport.GetTexture().GetImage()` 拿到的是**线性数据** → 直接存 PNG 会偏暗

因此截图证据必须经 `ConvertLinearToSrgb`(Main.cs)转换。设置环境变量 `ORRERY_SCREENSHOT=<路径>` 运行,第 120 帧自动截图并退出。

## 五、调整指南

| 想要… | 改 theme.json |
|---|---|
| 星星更密 | `stars.density` ↑(0.01..1.0) |
| 星星更亮更大 | `stars.maxSizePx` ↑ / `brightColorHex` |
| 太阳光晕更狂野 | `sun.glowDiameterPx` ↑ / `pulseAmount` ↑ |
| 脉动更急促 | `sun.pulsePeriodSec` ↓ |
| 背景更蓝 | `background.top` 调蓝(当前 #070b16) |

## 修订记录

| 日期 | 变更 |
|---|---|
| 2026-12-17 | 初版(TASK-003 交付) |
