# 太阳系仪 (Solar Orrery)

> 文档状态:active
> 适用边界:面向人类读者的项目入口;Agent 请先读 [AGENTS.md](AGENTS.md)
> 可执行结论:①想了解项目读第 2 节;②想读懂这个仓库读第 3 节;③想动手先读 AGENTS.md 再看 tasks/
> 下次复查:2027-03-17
> 关联任务:TASK-001

一个 Windows 桌面端的 **2D 太阳系仪**:暗色科幻风格,俯视视角,追求壁纸级视觉艺术效果。
兴趣型创意项目,技术栈 Godot 4(.NET 版)+ C#。

## 当前状态

设计冻结(V1 目标画面已定,见 [Intension](docs/intention/Intension.md));实现未开始。
下一步:[TASK-001 引擎安装与项目骨架](tasks/TASK-001-godot-env-setup.md)。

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

待 TASK-001 完成后补充。

## 修订记录

| 日期 | 变更 |
|---|---|
| 2026-12-17 | 初版 |
