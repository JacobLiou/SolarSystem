# docs/ — 工程知识地图

> 文档状态:active
> 适用边界:本目录是工程知识(Canonical Engineering Knowledge)的权威位置;临时工作状态放 `.agent/`(不入库)
> 可执行结论:①写文档前先查下表定位;②新增文档必带元数据头、先结论后论证、同步本索引、修订留痕
> 下次复查:2027-03-17
> 关联任务:无

工程知识应形成可追溯链,而不是让 Agent 从代码反向猜测系统意图:

**Intent → Requirement → Specification → Architecture → Design → Task → Code → Verification**

| 目录 | 回答的问题 | 当前状态 |
|---|---|---|
| [intention/](intention/Intension.md) | WHY:为什么做、边界、优先级 | ✅ [Intension.md](intention/Intension.md) |
| [prd/](prd/README.md) | WHAT:产品需求 | ✅ [V1-PRD.md](prd/V1-PRD.md) |
| [spec/](spec/README.md) | CONTRACT:精确、可验证的行为 | ✅ [data-and-behavior-contract.md](spec/data-and-behavior-contract.md) |
| [architecture/](architecture/README.md) | SYSTEM:结构与模块边界 | ✅ [modules-and-dataflow.md](architecture/modules-and-dataflow.md) |
| [design/](design/README.md) | HOW:实现设计 | ✅ [sun-and-starfield.md](design/sun-and-starfield.md)、[orbit-and-trail-effects.md](design/orbit-and-trail-effects.md) |
| [context/](context/README.md) | 背景与外部事实 | 空 |
| [verification/](verification/README.md) | PROVE:验证策略与证据 | 空 |

规则细则见 [AGENTS.md](../AGENTS.md) 第 2、8 节。

## 修订记录

| 日期 | 变更 |
|---|---|
| 2026-12-17 | 初版:建工程知识地图 |
