# TASK-004: 视觉 L2——行星光晕、发光轨道与拖尾

> 状态:in-progress(实现与自动化验证完成,窗口走查待用户确认)
> 目标:氛围灵魂三件套:行星光晕、轨道局部提亮(能量感应)、渐隐拖尾
> 关联 ADR:[ADR-002](../decisions/ADR-002-2d-orrery-dark-scifi.md)、[V1-PRD F3](../docs/prd/V1-PRD.md)

## 背景

Intension 氛围细节优先级前三项,叠加在 TASK-002 骨架与 TASK-003 调色板之上。

## 交付物

- [x] 行星光晕:与各自行星颜色一致的柔光(`planet_glow.gdshader`,blend_add,双层 falloff,核心微过驱动)
- [x] 发光轨道:霓虹青细线(accent.primary);行星当前位置附近轨道段**局部提亮**(×1.8 HDR 过驱动触发微泛光)
- [x] 拖尾:行星身后渐隐弧光(`DrawPolylineColors` 逐顶点透明度,t^1.5 缓出,行星本色)
- [x] [docs/design/orbit-and-trail-effects.md](../docs/design/orbit-and-trail-effects.md):theme 三段契约 + 方案 + 像素验证方法

## 验收标准(全部勾选才算 done)

- [x] `dotnet build src/SolarSystem.sln` 0 error;headless + 带窗口运行均无 shader 报错
- [x] 全部参数化(theme.json 新增 planetGlow/orbits/trail 三段,含缺省回退)
- [x] 单元测试全绿:**65/65**(新增 10 项:三段加载/默认值/非法值拒绝)
- [ ] 1080p 稳定流畅、轨道提亮随行星移动、拖尾渐隐平滑无跳变(肉眼走查)——待用户
- [x] 截图归档 [docs/verification/task-004-orbit-trail-effects.png](../docs/verification/task-004-orbit-trail-effects.png) + 像素级验证:地球 (79,187,255)≈#4db8ff、拖尾方向正确(身后 16° 蓝主导 (52,149,181),前方 16° 纯青无蓝)、海王星提亮段 (98,255,255)、青色像素 2439 采样点

## 实现笔记

- 渲染顺序:父(轨道+提亮+拖尾)→ 子(太阳 index 0 → 行星)——轨道在底、行星最上
- **角度换算**:屏幕 Y 向下,DrawArc 角度与天文 θ 相反,提亮段中心角 = `−θ`(design 笔记 §3)
- 每帧 QueueRedraw:提亮段与拖尾随行星移动;总开销 ~1.2k 顶点/帧,可忽略
- **像素验证经验**:采样点必须做相机缩放修正(屏幕 = 中心 + 世界 × zoom 0.55)——未修正时全部落空,已写入 design 笔记 §6
- 窗口级双路验证(吸取 TASK-003 教训):普通运行 10s+ 存活(frame 600)✓;截图路径 ✓

## 修订记录

| 日期 | 变更 |
|---|---|
| 2026-12-17 | 建卡(V1 分解) |
| 2026-12-17 | 实现 + 自动化验证完成(65/65 测试、窗口双路验证、像素级三重验证);窗口走查待用户 |