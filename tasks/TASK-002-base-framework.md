# TASK-002: 基础框架——数据驱动骨架、时间系统与轨道引擎

> 状态:open
> 目标:一个机制完整但无特效的太阳系仪——8 行星由数据文件驱动、按真实周期沿对数压缩轨道运动,相机可平移缩放
> 关联 ADR:[ADR-001](../decisions/ADR-001-godot-csharp-tech-stack.md)、[ADR-002](../decisions/ADR-002-2d-orrery-dark-scifi.md)、[ADR-003](../decisions/ADR-003-ship-nav-console-style.md)、[V1-PRD F1](../docs/prd/V1-PRD.md)

## 背景

TASK-001 完成环境与项目骨架。本任务是 V1 的**结构性地基**(用户裁决:第二步 = 基础框架,机制先于视觉):

- V2 造星系愿景要求数据驱动架构从第一行代码就成立(Intension 红线 3:行星数据禁止写死在代码)
- 后续所有视觉任务(F2..F5)都在这层骨架上**叠加**,不改结构
- 按 AGENTS.md 执行循环:契约先行(spec/architecture 先于代码)

## 交付物

### A. 工程文档(先于代码)

- [ ] `docs/spec/data-and-behavior-contract.md`《数据与行为契约》:
  - `planets.json` schema(字段、单位、校验规则)
  - 距离压缩公式(近似对数,AU → px,含常量)
  - `SimClock` 行为:倍率范围、暂停、方向(倒放字段预留)
  - 相机行为:平移/缩放方式与范围
  - 轨道计算:角度公式、初始相位规则(固定种子,避免开局一列纵队)
- [ ] `docs/architecture/modules-and-dataflow.md`《模块边界与数据流》:
  - 分层:数据层(json 加载)→ 模拟层(SimClock/OrbitMath)→ 渲染层(PlanetNode/OrbitRenderer)→ UI 层(HUD 占位)
  - 数据流:`data/planets.json → PlanetSpec[] → PlanetNode 位置更新 → 绘制`
  - V2 复用边界:哪些模块在 V2 直接复用/替换

### B. 实现

- [ ] `src/data/planets.json`:8 大行星真实参数(名称、半长轴 AU、公转周期、颜色、显示尺寸),加载失败报错明确
- [ ] 数据层:`PlanetSpec` 模型 + 加载器;**代码中零硬编码行星参数**(红线 3 首次落实)
- [ ] 时间系统:`SimClock`(模拟天数、倍率默认 10 天/秒、暂停;倍率字段支持负值为倒放预留)
- [ ] 轨道引擎:圆轨道 `角度 = 初相 + 2π × 模拟天数 / 周期`;距离 = 对数压缩
- [ ] 相机:`Camera2D` 拖拽平移 + 滚轮缩放(范围限制,默认视野覆盖全部轨道)
- [ ] 节点骨架(三层):`Main / Starfield(占位) / World(Camera + SolarSystem) / HUD(占位)`

## 验收标准(全部勾选才算 done)

- [ ] `dotnet build src/SolarSystem.sln` 0 error 0 warning
- [ ] 单元测试全绿(`dotnet test src/SolarSystem.sln`):数据加载(行星数 = 8、字段校验)、压缩半径单调递增、指定模拟天数下角度抽查、SimClock 推进/暂停
- [ ] 窗口运行:8 行星沿细轨道线运动,**水星肉眼可见地快于海王星**;拖拽平移、滚轮缩放可用
- [ ] 行星渲染为纯色圆点 + 细轨道线(无特效——特效属 TASK-003/004)
- [ ] `Main.cs` runtime 自证打印保留;新增 SimClock 自检打印
- [ ] 文档 A 组两项完成且导航索引已同步

## 实现笔记(草案,精确值以 spec 为准)

- 距离压缩草案:`r = minPx + (maxPx − minPx) × ln(a/a_min) / ln(a_max/a_min)`;
  参考 1920×1080:minPx ≈ 100(水星),maxPx ≈ 900(海王星)
- 行星占位渲染用 `_Draw` 的 `DrawCircle`(纯代码绘制,资产零依赖,贴图属 V1.1 议题)
- 真实参数(供 json):水星 0.387AU/87.97d、金星 0.723/224.70、地球 1.000/365.26、火星 1.524/686.98、
  木星 5.203/4332.6、土星 9.537/10759、天王星 19.191/30688、海王星 30.069/60182
- SimClock 归零纪元建议 2026-01-01(显示用,TASK-005 的日期表盘直接消费)

## 修订记录

| 日期 | 变更 |
|---|---|
| 2026-12-17 | 建卡(V1 分解,用户确认基础框架为第二步) |
| 2026-12-17 | 结构重组适配:planets.json 落位 src/data/;数据自检从 headless 打印升级为 tests/ 单元测试 |
