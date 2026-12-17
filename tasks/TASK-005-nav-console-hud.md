# TASK-005: 飞船导航台 HUD

> 状态:open
> 目标:整张图变成"船上的导航屏":四角取景框、扫描线、模拟日期、时间速度控制
> 关联 ADR:[ADR-003](../decisions/ADR-003-ship-nav-console-style.md)、[V1-PRD F4](../docs/prd/V1-PRD.md)

## 背景

ADR-003(飞船导航台)的叙事落地:角落就是仪表。消费 TASK-002 的 SimClock。

## 交付物

- [ ] 四角取景框 + 细微扫描线(克制,不干扰可读性——ADR-003 已记录的负面教训)
- [ ] 模拟日期显示(由 SimClock 驱动)
- [ ] 时间速度滑块:1 天/秒 → 1 年/秒;暂停;倒放(未决 #3,默认做)
- [ ] 等宽科技字体选型(记录到 knowledge/references/)
- [ ] spec 补充:HUD 行为契约(时间控制的精确行为与边界)

## 验收标准

- [ ] `dotnet build` 0 error
- [ ] 时间控制实际生效(走查:不同倍率下水星转速变化肉眼可辨)
- [ ] 日期显示与 SimClock 数值一致(headless 打印比对)
- [ ] 截图归档 `docs/verification/`

## 修订记录

| 日期 | 变更 |
|---|---|
| 2026-12-17 | 建卡(V1 分解) |
