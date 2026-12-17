# 模块边界与数据流(Modules & Data Flow)

> 文档状态:active
> 适用边界:TASK-002 交付的代码结构;视觉任务(TASK-003/004)在此结构上叠加,不改分层
> 可执行结论:①core 层零 Godot 依赖(可测试性根基);②scripts 单向引用 core;③换 json 即换星系(V2 通路)
> 下次复查:2027-03-17
> 关联任务:TASK-002、[数据与行为契约](../spec/data-and-behavior-contract.md)

## 1. 分层与依赖规则

| 层 | 代码位置 | Godot 依赖 | 职责 |
|---|---|---|---|
| 数据层 | `src/core`:PlanetSpec、SunSpec、PlanetCatalog | **零** | json 加载、校验、压缩参数 |
| 模拟层 | `src/core`:SimClock、OrbitMath | **零** | 时间推进、轨道数学 |
| 渲染层 | `src/scripts`:Main、SolarSystemView、PlanetNode、CameraController | Node2D / Camera2D | 场景组装、绘制、相机 |
| UI 层 | `src/scripts` + 场景占位节点(HUD) | CanvasLayer | TASK-005 填充 |

**依赖规则(红线级)**:`core` 不得引用 Godot;`scripts` 单向引用 `core`;`tests` 只依赖 `core`。
这是可测试性的根基——逻辑层单元测试无需引擎进程即可运行。

## 2. 数据流

```text
src/data/planets.json
    │ FileAccess.GetFileAsString(res://)
    ▼
PlanetCatalog.FromJson ──校验(spec §1)──▶ PlanetSpec[] + SunSpec + 压缩常量
    │ SolarSystemView._Ready(数据驱动实例化)
    ▼
PlanetNode × N(节点名 = spec.name)
    ▲
    │ 每帧:Main._Process(delta)
    │   ├─ SimClock.Advance(delta)        (spec §4)
    │   └─ SolarSystemView.UpdatePositions(SimClock.Days)
    │        └─ OrbitMath.AngleAt / OrbitPosition(spec §2/§3)
    ▼
PlanetNode.Position → 变换矩阵 → 渲染
```

绘制职责:`PlanetNode._Draw` 画行星圆点;`SolarSystemView._Draw` 画轨道圈与太阳(均无特效,spec §6)。

## 3. 节点骨架(三层)

```text
Main(Node2D + Main.cs)                 ← 帧循环编排
├── Starfield(Node2D)                  ← 占位,TASK-003 填充
├── World(Node2D)
│   ├── CameraRig(Camera2D + CameraController.cs)   ← 平移/缩放(spec §5)
│   └── SolarSystemView(Node2D)        ← 加载 json、实例化行星、画轨道
│       └── PlanetNode ×8(运行时由数据实例化,不进 .tscn)
└── HUD(CanvasLayer)                   ← 占位,TASK-005 填充
```

静态骨架进 `.tscn`,重复实例进代码——这是 Godot 惯用拆分,也是数据驱动的落点。

## 4. V2 复用边界(造星系愿景)

- **直接复用**:`core` 全部(换一份 json 即换一个星系)、`PlanetNode`/`SolarSystemView` 的实例化通路
- **替换/扩展**:HUD(编辑器 UI)、交互层(TASK-006)、数据来源(json → 用户编辑 + 持久化)
- 模拟与渲染骨架不动——这是 Intension「数据驱动红线」的架构兑现

## 修订记录

| 日期 | 变更 |
|---|---|
| 2026-12-17 | 初版(TASK-002 交付) |
