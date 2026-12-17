# TASK-003: 视觉 L1——深空星域与太阳光晕

> 状态:done
> 目标:画面第一眼的"壁纸感":程序化星域 + 太阳多层脉动光晕 + 泛光,确立全项目调色板
> 关联 ADR:[ADR-002](../decisions/ADR-002-2d-orrery-dark-scifi.md)、[ADR-003](../decisions/ADR-003-ship-nav-console-style.md)、[V1-PRD F2](../docs/prd/V1-PRD.md)

## 背景

基础框架(TASK-002)就绪后的第一层视觉。本任务同时确立**全项目调色板**(颜色集中管理、数据驱动,禁止散落硬编码)。

## 交付物

- [x] 星域:程序化星星(固定种子 42,可复现)、双层星(细密底星 + 稀疏亮星)、微弱闪烁、深空渐变 + 暗角
- [x] 太阳:三层径向光晕 shader + 脉动呼吸(4.5s 周期)+ 泛光(hdr_2d + WorldEnvironment)
- [x] 调色板:`src/data/theme.json` 数据驱动(ThemeCatalog 校验 + 16 项单元测试);accent 青紫双色已声明供 TASK-004/005 消费
- [x] [docs/design/sun-and-starfield.md](../docs/design/sun-and-starfield.md):shader 方案 + theme.json 契约 + 调整指南

## 验收标准(全部勾选才算 done)

- [x] `dotnet build src/SolarSystem.sln` 0 error;窗口运行无 shader 报错(headless 语法检查 + 带窗口运行双重验证)
- [x] 星星数量/密度、太阳脉动频率可参数化调整(theme.json 全覆盖,不需要改 shader)
- [x] 1080p 窗口稳定流畅(2026-12-17 用户走查通过;含一次返工:窗口自灭 bug 修复后复验)
- [x] 截图归档 [docs/verification/task-003-starfield-and-sun.png](../docs/verification/task-003-starfield-and-sun.png)(sRGB 转换后)+ 像素级验证:太阳 (255,255,205)、光晕衰减 (148,82,38)→(44,45,48)、海军蓝背景、亮像素 2.3%

## 实现笔记

- 星域:CanvasLayer(-10) 屏幕固定 + 全屏 ColorRect + `starfield.gdshader`(网格哈希双层星、1/d 软光点、TIME 闪烁、渐变+暗角)——远景星不随相机,物理合理
- 太阳:`SunNode`(MeshInstance2D + QuadMesh)+ `sun_glow.gdshader`(blend_add,三层 exp falloff ×1.4/×3.2/×6.5,核心 HDR ×2 触发 glow,脉动只作用光晕)
- 泛光:`viewport/hdr_2d=true` + WorldEnvironment(glow_intensity 0.55 / hdr_threshold 1.05,克制)
- **截图陷阱**:hdr_2d 下 viewport GetImage 是线性数据,存 PNG 前必须 linear→sRGB 转换(见 Main.ConvertLinearToSrgb;窗口呈现本身正确)——详见 [godot-2d-rendering-notes.md](../knowledge/technology/godot-2d-rendering-notes.md)
- 视觉证据采集机制:`ORRERY_SCREENSHOT=<path>` 运行,第 120 帧截图退出
- 踩坑(已沉淀 knowledge):SCREEN_PIXELS 不在 fragment 内建;ImplicitUsings 与 Godot.FileAccess 歧义;引擎 import 噪音 `_p is null`
- 证据:dotnet build 0 错;55/55 测试;像素验证数据(见验收标准)

## 修订记录

| 日期 | 变更 |
|---|---|
| 2026-12-17 | 建卡(V1 分解) |
| 2026-12-17 | 实现 + 自动化验证完成(55/55 测试、shader 双重检查、截图像素验证);窗口走查待用户 |
| 2026-12-17 | **走查失败返工**:窗口 2 秒自灭——`OS.GetEnvironment` 未设置时返回 `""` 非 `null`,截图机制在 120 帧误触发退出;headless 验证掩盖此 bug(frame_post_draw 无头不触发)。已修复(IsNullOrEmpty 判空 + 截图异常捕获),两条路径(带/不带 env var)窗口级实测通过 |
| 2026-12-17 | 走查通过,任务收官 |