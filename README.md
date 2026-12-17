# 太阳系仪 (Solar Orrery)

> 文档状态:active
> 适用边界:面向人类读者的项目入口;Agent 请先读 [AGENTS.md](AGENTS.md)
> 可执行结论:①想了解项目读第 2 节;②想读懂这个仓库读第 3 节;③想动手先读 AGENTS.md 再看 tasks/
> 下次复查:2027-03-17
> 关联任务:TASK-001

一个 Windows 桌面端的 **2D 太阳系仪**:暗色科幻风格,俯视视角,追求壁纸级视觉艺术效果。
兴趣型创意项目,技术栈 Godot 4(.NET 版)+ C#。

## 当前状态

项目骨架就绪:[TASK-001](tasks/TASK-001-godot-env-setup.md) 已完成——
Godot 4.8-stable mono(.NET 10.0.15 运行时)已安装于 `WorkSpace\Tools\`,
`dotnet build` / 资源导入 / 主场景运行三重验证通过。

**基础框架已交付:[TASK-002](tasks/TASK-002-base-framework.md)(done)**——数据驱动行星、SimClock、对数压缩轨道、相机;65 项单元测试全绿。
**视觉 L1 已交付:[TASK-003](tasks/TASK-003-starfield-and-sun.md)(done)**——深空星域、太阳光晕+泛光、theme.json 调色板。
**视觉 L2 已交付:[TASK-004](tasks/TASK-004-orbit-visual-effects.md)**——行星光晕、霓虹轨道+局部提亮、
渐隐拖尾(窗口走查待确认)。
V1 分解见 [V1-PRD](docs/prd/V1-PRD.md),下一步:[TASK-005 飞船导航台 HUD](tasks/TASK-005-nav-console-hud.md)。

## 文档地图

| 我想… | 去哪 |
|---|---|
| 了解为什么做、边界、V2 愿景 | [docs/intention/Intension.md](docs/intention/Intension.md) |
| 查关键决策及其理由 | [decisions/](decisions/_TEMPLATE.md)([ADR-001](decisions/ADR-001-godot-csharp-tech-stack.md)、[ADR-002](decisions/ADR-002-2d-orrery-dark-scifi.md)) |
| 看当前要做什么 | [tasks/](tasks/) |
| 浏览全部工程文档 | [docs/README.md](docs/README.md) |
| 领域/技术/参考知识 | [knowledge/domain](knowledge/domain/README.md) · [technology](knowledge/technology/README.md) · [references](knowledge/references/README.md) |
| 动手写代码 | [AGENTS.md](AGENTS.md)(Agent 必读) |

## 仓库组织原则

本仓库遵循 AI Native Repository 组织方式:

> 仓库存放工程真理;决策留痕(ADR);任务驱动变更;临时上下文不入库;验证证明结果。

上游规范:《AI Native Repository最佳实践》(个人知识库,OneDrive:工程思考/11_AI和工程化)。

## 快速开始

前置:本机 .NET 10 SDK(TASK-001 已验证,无需额外运行时)。

**最简方式(双击或终端执行仓库根脚本):**

| 脚本 | 作用 |
|---|---|
| `run.cmd` | dotnet build(增量)+ 窗口运行;首次自动导入资源 |
| `test.cmd` | 单元测试(tests/) |

**编译说明**:C# 编译用 `dotnet build src/SolarSystem.sln`(输出到 `src/.godot/mono/temp/bin/Debug/`,Godot 启动时只加载该 dll)。**不存在 `godot build` 命令**——Godot 编辑器内部的 Build 按钮同样是调 MSBuild 编译这份 sln,效果等价。

**原始命令(与脚本等价):**

```bash
# 构建(游戏 + 测试)与单元测试
dotnet build src/SolarSystem.sln
dotnet test src/SolarSystem.sln

# 无头验证(不开窗口,应输出 "Solar Orrery online — runtime: .NET 10.x")
GODOT="C:/Users/menghl2/WorkSpace/Tools/Godot_v4.8-stable_mono_win64/Godot_v4.8-stable_mono_win64_console.exe"
"$GODOT" --headless --path src --quit

# 带窗口运行
"$GODOT" --path src
```

引擎事实与踩坑记录:[knowledge/technology/engine-install.md](knowledge/technology/engine-install.md)。

## 修订记录

| 日期 | 变更 |
|---|---|
| 2026-12-17 | 初版 |
| 2026-12-17 | TASK-001 完成:补快速开始,更新当前状态 |
| 2026-12-17 | V1 任务分解:新增 PRD 与 TASK-002..007 卡,下一步指向 TASK-002 |
| 2026-12-17 | 结构重组:src/ + tests/ 布局,快速开始命令更新 |
| 2026-12-17 | 新增 run.cmd / test.cmd 便捷入口;快速开始补编译说明(dotnet build,无 godot build) |
