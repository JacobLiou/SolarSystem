# 行星与轨道光效——实现设计(HOW)

> 文档状态:active
> 适用边界:TASK-004 交付的视觉 L2 实现方案与 theme.json 扩展契约
> 可执行结论:①所有参数改 theme.json(planetGlow/orbits/trail 三段),不动代码;②新视觉元素先在此登记方案再实现;③像素级验证用"相机缩放修正后的世界坐标"定位采样点
> 下次复查:2027-03-17
> 关联任务:TASK-004

## 一、theme.json 扩展契约(三段,缺省回退默认值)

| 字段 | 范围 | 默认 | 作用 |
|---|---|---|---|
| `planetGlow.scale` | 1.5..8 | 3.0 | 光晕 quad 直径 = sizePx × scale × 2 |
| `planetGlow.intensity` | 0.1..3 | 0.8 | 光晕强度 |
| `orbits.baseAlpha` | 0.05..1 | 0.32 | 基础轨道线透明度 |
| `orbits.brightenWidthDeg` | 4..90 | 22 | 提亮弧段总宽度(度) |
| `orbits.brightenBoost` | 1..6 | 1.8 | 提亮倍率(>1 触发 HDR 微泛光) |
| `orbits.lineWidthPx` | 0.5..4 | 1.2 | 基础轨道线宽 |
| `trail.lengthDeg` | 5..120 | 32 | 拖尾弧长(度) |
| `trail.widthPx` | 0.5..5 | 1.6 | 拖尾线宽 |
| `trail.maxAlpha` | 0.1..1 | 0.75 | 拖尾贴近行星端的最大透明度 |

轨道颜色 = `accent.primaryHex`(霓虹青,声明于 TASK-003);拖尾颜色 = 各行星自己的 `colorHex`。

## 二、行星光晕

- `PlanetNode` 挂 `MeshInstance2D + QuadMesh` + `planet_glow.gdshader`(`blend_add`)
- 核心 = 软边圆盘(半径 `sizePx`,颜色即行星色,轻度过驱动 ×1.6 触发微泛光)
- 光晕 = 双层指数衰减(×1.6 / ×3.0 核心半径)——与太阳同语言但更收敛

## 三、发光轨道 + 局部提亮(能量感应)

- 基础:全圆 `DrawArc`(青色 × baseAlpha)
- 提亮段:以行星当前位置为中心的 ±(brightenWidthDeg/2) 弧段,颜色 = 青色 × brightenBoost(HDR>1 触发微泛光)
- **角度换算注意**:屏幕 Y 轴向下,`DrawArc` 的角度约定与天文学的 θ 相反——提亮段中心角 = `−θ`(Y 翻转)
- 每帧 `QueueRedraw`(提亮段随行星移动);8 行星 ×(128 + 24 点)≈ 1.2k 点/帧,开销可忽略

## 四、渐隐拖尾

- `DrawPolylineColors`(24 顶点)——**真·逐顶点透明度渐变**,非分层模拟
- 顶点 i 位于 `θ − lengthDeg×(1−t)`,颜色 alpha = `maxAlpha × t^1.5`(缓出曲线,近行星端亮)
- 颜色 = 行星本色(拖尾是行星"驶过"留下的,不是轨道色)

## 五、渲染顺序

CanvasItem 规则:父节点先画,子节点后画。结构:`SolarSystemView(_Draw:轨道+提亮+拖尾)` → 子 `SunNode`(index 0)→ 子 `PlanetNode ×8`——轨道在底、太阳次之、行星最上。

## 六、像素级验证方法(重要经验)

采样点必须做**相机缩放修正**:屏幕坐标 = 中心 + 世界坐标 × zoom(默认 0.55)。
TASK-004 实测:未修正的采样点全部落空,修正后地球/拖尾/提亮段全部命中。

## 修订记录

| 日期 | 变更 |
|---|---|
| 2026-12-17 | 初版(TASK-004 交付) |
