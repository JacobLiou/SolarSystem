# 数据与行为契约(Data & Behavior Contract)

> 文档状态:active
> 适用边界:TASK-002 交付的数据层、模拟层与相机行为的可验证契约;视觉特效(TASK-003/004)与 HUD(TASK-005)另行立约
> 可执行结论:①行星参数只认 `src/data/planets.json`,代码零硬编码;②压缩/轨道/时钟/相机行为以本文公式与常量为准,与代码冲突时先改本文再改代码;③每条契约映射到 tests/ 单元测试(见 §7)
> 下次复查:2027-03-17
> 关联任务:TASK-002

## 1. 行星数据契约(`src/data/planets.json`)

### 1.1 结构示例

```json
{
  "epoch": "2026-01-01T00:00:00Z",
  "distanceCompression": { "minPx": 100.0, "maxPx": 900.0 },
  "sun": { "name": "Sol", "nameZh": "太阳", "colorHex": "#ffcf7a", "sizePx": 26.0 },
  "planets": [
    { "name": "Mercury", "nameZh": "水星", "semiMajorAxisAu": 0.387, "periodDays": 87.969,
      "colorHex": "#9aa3b2", "sizePx": 4.0, "initialPhaseRad": 0.5 }
  ]
}
```

### 1.2 字段表

| 字段 | 类型 | 单位/格式 | 校验规则 |
|---|---|---|---|
| `epoch` | string | ISO 8601(UTC) | 必须可解析;仅用于显示换算(TASK-005 消费) |
| `distanceCompression.minPx` / `maxPx` | number | px | `0 < minPx < maxPx ≤ 2048` |
| `sun.name` / `sun.nameZh` | string | — | 非空 |
| `sun.colorHex` | string | `#RRGGBB` | 匹配 `^#[0-9A-Fa-f]{6}$` |
| `sun.sizePx` | number | px(半径) | `4 ≤ sizePx ≤ 64` |
| `planets[].name` / `nameZh` | string | — | 非空;`name` 全表唯一 |
| `planets[].semiMajorAxisAu` | number | AU | `> 0`;**列表按此字段严格升序** |
| `planets[].periodDays` | number | 天(公转周期) | `> 0` |
| `planets[].colorHex` | string | `#RRGGBB` | 匹配 `^#[0-9A-Fa-f]{6}$` |
| `planets[].sizePx` | number | px(半径) | `1 ≤ sizePx ≤ 50` |
| `planets[].initialPhaseRad` | number | rad | `0 ≤ 值 < 2π`;缺省 `0` |

### 1.3 错误处理

任何校验失败抛 `PlanetCatalogException`(中文信息,含行星名与字段名);文件缺失、JSON 反序列化失败同样抛出明确信息。**运行时禁止静默降级**(宁可崩溃也不要错误的宇宙)。

## 2. 距离压缩契约

- **锚点(动态)**:`minAu` = 目录中最小 `semiMajorAxisAu`,`maxAu` = 最大——换一份 json 即换一套锚点(V2 自定义星系直接复用)
- **公式**:`r(a) = minPx + (maxPx − minPx) × ln(a / minAu) / ln(maxAu / minAu)`
- **退化**:`maxAu == minAu`(单行星)→ `r = (minPx + maxPx) / 2`
- **越界**:`a` 超出锚点范围 → 先 clamp 到 `[minAu, maxAu]` 再计算
- **性质**:对 `a` 严格单调递增;`r(minAu) = minPx`、`r(maxAu) = maxPx`

## 3. 轨道计算契约

- **简化**:圆轨道(Intension Non-goal:不做开普勒全参数)
- **角度**:`θ(t) = initialPhaseRad + 2π × t / periodDays`,`t` = 自纪元起的模拟天数
- **方向**:屏幕**逆时针**(俯视北极的天文惯例;屏幕 Y 轴向下,故实现取 `y = −sin θ`)
- **位置**:`p = (r·cos θ, −r·sin θ)`,`r` 为 §2 压缩半径
- **非法输入**:`periodDays ≤ 0` → `ArgumentOutOfRangeException`

## 4. SimClock 契约

| 项 | 契约 |
|---|---|
| 状态 | `Days`:自纪元起的天数(double;可为负 = 纪元之前) |
| `Advance(Δ)` | `Δ ≥ 0`,否则抛 `ArgumentOutOfRangeException`;未暂停时 `Days += DaysPerSecond × Δ`;暂停时不变 |
| `DaysPerSecond` | 任意实数,默认 `10`;**负值 = 倒放(TASK-005 消费)**;`0` 合法(冻结) |
| `Paused` | `true` 时 `Advance` 不改变 `Days` |

## 5. 相机契约(TASK-002 版)

| 项 | 值 |
|---|---|
| 默认缩放 | `0.55`(1920×1080 窗口下完整覆盖 `maxPx = 900` 的轨道圈) |
| 缩放范围 | `[0.35, 4.0]` |
| 滚轮步进 | `×1.1`(滚轮上 = 放大);**以光标为锚点**(锚点下的世界坐标在缩放前后保持不动) |
| 平移 | 按住左键拖拽;相机反向移动 `Δscreen / zoom` |
| 点击与拖拽的歧义 | TASK-006 立约(移动阈值) |

## 6. TASK-002 占位渲染约定

行星 = 纯色圆点(`sizePx` 半径);轨道 = 半透明白细线;太阳 = 纯色圆盘——**无任何特效**。调色板、光晕、拖尾由 TASK-003/004 接管,本契约届时被视觉契约部分取代。

## 7. 契约 → 测试映射

| 契约 | 测试(tests/) |
|---|---|
| §1.2 字段校验、§1.3 错误处理 | `PlanetCatalogTests.Rejects_*` |
| §1.2 真实数据(8 行星、有序、唯一) | `PlanetCatalogTests.RealCatalog_*` |
| §2 压缩公式、单调性、退化 | `OrbitMathTests.Compress_*`、`PlanetCatalogTests.RealCatalog_CompressionIsMonotonic` |
| §3 角度公式、方向 | `OrbitMathTests.AngleAt_*`、`OrbitMathTests.OrbitPosition_*` |
| §4 时钟推进/暂停/倒放/非法输入 | `SimClockTests.*` |

## 修订记录

| 日期 | 变更 |
|---|---|
| 2026-12-17 | 初版(TASK-002 契约先行) |
