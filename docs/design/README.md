# design/ — 实现设计(HOW)

> 文档状态:active
> 适用边界:具体实现方案;与 spec 的区别——spec 管外部行为,design 管内部实现
> 可执行结论:随实现演进,每篇对应一个可落地模块
> 下次复查:2027-03-17
> 关联任务:无

具体实现方案,例如:

- 太阳光晕 shader 设计(径向渐变 + 脉动 + 日珥粒子)
- 轨道局部提亮的实现策略
- 行星拖尾(渐隐弧光)方案
- 性能预算与绘制策略

当前状态:✅ [sun-and-starfield.md](sun-and-starfield.md)(TASK-003)、[orbit-and-trail-effects.md](orbit-and-trail-effects.md)(TASK-004);踩坑沉淀见 [knowledge/technology](../../knowledge/technology/godot-2d-rendering-notes.md)。

## 修订记录

| 日期 | 变更 |
|---|---|
| 2026-12-17 | 初版占位 |
| 2026-12-17 | 收录首篇:《深空星域与太阳光晕》(TASK-003) |
| 2026-12-17 | 收录:《行星与轨道光效》(TASK-004) |
