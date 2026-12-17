# TASK-002: 基础框架——数据驱动骨架、时间系统与轨道引擎

> 状态:done
> 目标:一个机制完整但无特效的太阳系仪——8 行星由数据文件驱动、按真实周期沿对数压缩轨道运动,相机可平移缩放
> 关联 ADR:[ADR-001](../decisions/ADR-001-godot-csharp-tech-stack.md)、[ADR-002](../decisions/ADR-002-2d-orrery-dark-scifi.md)、[ADR-003](../decisions/ADR-003-ship-nav-console-style.md)、[V1-PRD F1](../docs/prd/V1-PRD.md)

## 背景

TASK-001 完成环境与项目骨架。本任务是 V1 的**结构性地基**(用户裁决:第二步 = 基础框架,机制先于视觉):

- V2 造星系愿景要求数据驱动架构从第一行代码就成立(Intension 红线 3:行星数据禁止写死在代码)
- 后续所有视觉任务(F2..F5)都在这层骨架上**叠加**,不改结构
- 按 AGENTS.md 执行循环:契约先行(spec/architecture 先于代码)

## 交付物

### A. 工程文档(先于代码)

- [x] `docs/spec/data-and-behavior-contract.md`《数据与行为契约》:
  - `planets.json` schema(字段、单位、校验规则)
  - 距离压缩公式(近似对数,AU → px,含常量)
  - `SimClock` 行为:倍率范围、暂停、方向(倒放字段预留)
  - 相机行为:平移/缩放方式与范围
  - 轨道计算:角度公式、初始相位规则(固定种子,避免开局一列纵队)
- [x] `docs/architecture/modules-and-dataflow.md`《模块边界与数据流》:
  - 分层:数据层(json 加载)→ 模拟层(SimClock/OrbitMath)→ 渲染层(PlanetNode/OrbitRenderer)→ UI 层(HUD 占位)
  - 数据流:`data/planets.json → PlanetSpec[] → PlanetNode 位置更新 → 绘制`
  - V2 复用边界:哪些模块在 V2 直接复用/替换

### B. 实现

- [x] `src/data/planets.json`:8 大行星真实参数(名称、半长轴 AU、公转周期、颜色、显示尺寸),加载失败报错明确
- [x] 数据层:`PlanetSpec` 模型 + 加载器;**代码中零硬编码行星参数**(红线 3 首次落实)
- [x] 时间系统:`SimClock`(模拟天数、倍率默认 10 天/秒、暂停;倍率字段支持负值为倒放预留)
- [x] 轨道引擎:圆轨道 `角度 = 初相 + 2π × 模拟天数 / 周期`;距离 = 对数压缩
- [x] 相机:`Camera2D` 拖拽平移 + 滚轮缩放(范围限制,默认视野覆盖全部轨道)
- [x] 节点骨架(三层):`Main / Starfield(占位) / World(Camera + SolarSystem) / HUD(占位)`

## 验收标准(全部勾选才算 done)

- [x] `dotnet build src/SolarSystem.sln` 0 error 0 warning
- [x] 单元测试全绿(`dotnet test src/SolarSystem.sln`):**39/39**——数据加载(行星数 = 8、10 项字段校验拒绝用例)、压缩半径单调递增、角度公式抽查(含方向/负时间)、SimClock 推进/暂停/倒放/非法输入
- [x] 窗口运行:8 行星沿细轨道线运动,**水星肉眼可见地快于海王星**;拖拽平移、滚轮缩放可用(2026-12-17 用户走查通过)
- [x] 行星渲染为纯色圆点 + 细轨道线(无特效——特效属 TASK-003/004)
- [x] `Main.cs` runtime 自证打印保留;新增 SimClock 自检打印:`[SimClock] frame=300 day=22.1` / `frame=600 day=45.1`(headless 运动证明)
- [x] 文档 A 组两项完成且导航索引已同步(spec / architecture README、docs/README、根 README、AGENTS §1)

## 实现笔记

- 契约先行:[data-and-behavior-contract.md](../docs/spec/data-and-behavior-contract.md)(字段表/压缩公式/轨道/SimClock/相机/契约→测试映射)+ [modules-and-dataflow.md](../docs/architecture/modules-and-dataflow.md)(core 零 Godot 依赖、scripts 单向引用、tests 只依赖 core)
- 分层落地:`src/core`(PlanetSpec/SunSpec/PlanetCatalog/SimClock/OrbitMath,纯 C#)+ `src/scripts`(Main/CameraController/SolarSystemView/PlanetNode/Palette)
- 数据驱动:行星实例化完全来自 `src/data/planets.json`;静态骨架进 .tscn,重复实例进代码(Godot 惯用拆分)
- 相机:拖拽平移 + 以光标为锚点的滚轮缩放(范围 [0.35, 4.0],默认 0.55;窗口 1920×1080 覆盖全部轨道)
- 踩坑(已沉淀):手写 csproj 缺 `<Nullable>enable</Nullable>` 产生 11 个 CS8632;Godot SDK 不默认开 ImplicitUsings,core 纯 C# 类需显式 `using System;`
- 证据:dotnet build 0 警告 0 错误;39/39 测试;headless 运行打印(见验收标准)

## 修订记录

| 日期 | 变更 |
|---|---|
| 2026-12-17 | 建卡(V1 分解,用户确认基础框架为第二步) |
| 2026-12-17 | 结构重组适配:planets.json 落位 src/data/;数据自检从 headless 打印升级为 tests/ 单元测试 |
| 2026-12-17 | 实现 + 自动化验证完成(39/39 测试、build/import/headless 全绿);窗口走查待用户确认 |
| 2026-12-17 | 窗口走查通过,任务收官 |
