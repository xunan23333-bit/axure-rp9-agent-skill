# JSON 规格

JSON 使用 UTF-8。数组有序，字段区分大小写。坐标和尺寸使用像素整数。填充、文字色、描边使用 CSS 十六进制颜色。规格与图片可放在同一工作目录。

## 项目与页面

| 对象 | 字段 |
|---|---|
| 项目 | `title` 字符串，`pages` 非空数组，可选 `variables` 全局变量数组 |
| 页面 | `id` 和 `name` 必填且唯一，`parent` 可选，填写更早声明的父页面 ID。`widgets` 元件数组，`events` 页面事件数组 |
| 页面底色 | 同时给出正整数 `width` 和 `height` 时生成一个可编辑的背景矩形。`background` 可选，默认白色。页面裁切与自适应视图在 Axure 编辑器中设置。 |

首个根页面为默认进入页。通过 `parent` 建立页面层级，页面在同级保持规格中的声明顺序。填写兼容 Windows 文件名的页面标题，便于导出 HTML。

## 元件

每个元件需有 `type`、`id`、`name`、`x`、`y`、`width`、`height`。宽高应为正数。ID 在页面内唯一，包括各动态面板状态内的元件，名称在同一画布或状态内唯一。启用背景矩形时保留名称 `Background`。数组先放底层，再放上层。`hidden` 和 `disabled` 可设初始可见性与禁用状态。

| 类型 | 其余字段 |
|---|---|
| `shape`、`text` | `text`、`fontSize`、`color`、`fill`、`stroke`、`radius`、`bold`、`center`。形状用 `shape` 指定，如 `Rectangle`、`Ellipse`、`TriangleUp`、`Diamond`，缺省为矩形。省略填充、描边可生成透明标签。 |
| `image` | `src` 为本地 PNG 或 JPEG，支持相对规格路径或绝对路径，素材嵌入 RP。`radius` 可选。按给定宽高放置，先在规格中保持所需比例。 |
| `input`、`textarea` | `text` 为初始值，`placeholder` 为提示。可选 `readOnly`、`fontName`、`fontSize`、`paddingX`、`alignment`（`left` 或 `center`）、`radius`、`bold`、`color`、`fill`、`stroke`。文本框也可以用 `inputType` 指定原生类型，如 `Password` 或 `Email`。 |
| `droplist`、`listbox` | `options` 为非空字符串数组，`selectedIndex` 为从 0 开始的初始选项索引。缺省选首项。 |
| `checkbox`、`radio` | `text` 为标签，`selected` 为初始状态。单选用 `radioGroup` 指定组名。 |
| `panel` | `states` 为有序非空状态数组。各状态使用唯一 `id`、`name` 及 `widgets`。首状态默认可见。状态内的位置采用面板局部坐标。 |
| `repeater` | 见下方的原生中继器规格。 |

## 中继器

`type: "repeater"` 创建竖排的原生中继器。`x`、`y` 是中继器在所在画布中的位置，`width`、`height` 是单行尺寸。`rowGap` 可设行间距，省略时为 0。`itemsPerPage` 为每页行数，省略或填写 0 时显示所有行。

- `columns` 为非空字符串数组。列名使用英文字母、数字和下划线，首字符使用英文字母或下划线，忽略大小写时唯一。保留 `index`、`isFirst`、`isLast`、`isEven` 和 `isOdd`。
- `rows` 为二维字符串数组。每行按 `columns` 的顺序填写，空单元格用 `""`，空数据集用 `[]`。
- `widgets` 为行模板。允许静态形状、文字和图片，坐标相对行左上角，元件范围在行内。给形状或文字填写与列名大小写一致的 `column`，生成的 Item Loaded 动作会写入该行单元格值。省略 `text` 时以列名作为编辑器中的占位文字。
- 翻页和筛选的触发元件放在行模板外。模板内交互、图片列、排序、横排和行更新可在编辑器里添加。

```json
{
  "type": "repeater", "id": "workshops", "name": "Workshop list",
  "x": 20, "y": 20, "width": 260, "height": 36, "rowGap": 8, "itemsPerPage": 2,
  "columns": ["Title", "Level"],
  "rows": [["Pottery", "Starter"], ["Weaving", "Advanced"], ["Printmaking", "Starter"]],
  "widgets": [
    {"type":"text","id":"title","name":"Workshop title","x":0,"y":0,"width":140,"height":36,"column":"Title"},
    {"type":"text","id":"level","name":"Workshop level","x":150,"y":0,"width":100,"height":36,"column":"Level"}
  ]
}
```

## 事件、条件和动作

`events` 为数组，每项含 `eventType` 和 `cases`。同一元件的同种事件写一次。每个 case 可有 `name`，必填非空 `actions` 数组。同一 IF 组中的多个 case 按顺序匹配，最后可放一个没有条件的分支。`newIf: true` 开启独立 IF 组。通用分支写 `condition`，格式见[原生变量和表达式](expressions.md)。

- 页面支持 `load`。元件一般可用 `click`、`load`。面板支持 `swipeLeft`、`swipeRight`、`drag`、`dragEnd`。
- 文字输入使用 `textChanged`、`focus`、`lostFocus`，面板切换后使用 `panelStateChanged`，下拉和列表框使用 `selectionChanged`，复选和单选使用 `selectedChanged`。
- 连续拖动的条件可写 `"withinX": {"x":192,"tolerance":2}`。它检查触发面板当前横坐标和目标的绝对差。不可同时填写 `condition`。

| 动作 `type` | 参数 |
|---|---|
| `link` | `target` 为目标页面 ID。 |
| `show`、`hide`、`toggle` | `target` 为本页元件 ID。 |
| `setText` | `target` 为形状、文字或输入元件 ID，`value` 为文字或表达式，可带 `locals`。 |
| `setOption` | `target` 为下拉列表或列表框 ID，`value` 为选项文字，可带表达式和 `locals`。 |
| `setVariable` | `target` 为已声明的全局变量名，`value` 可带表达式和 `locals`。 |
| `enable`、`disable` | `target` 为本页元件 ID。 |
| `fireClick` | 触发本页 `target` 元件的点击用例。保持调用链单向，避免无界递归。 |
| `wait` | `ms` 为正整数毫秒。 |
| `setState` | `target` 为本页面板 ID，`state` 为状态 ID 或保留值 `next`、`previous`、`stop`。前后切换时可选 `loop`、`repeatMs` 和 `delayFirst`。 |
| `moveX` | `target` 为本页需要随拖动横移的面板 ID。可同时给整数 `minX` 和 `maxX`，限制面板左缘可达的页面横坐标。嵌套面板需要计入父面板横坐标。 |
| `moveTo` | `target` 为面板 ID，`x`、`y` 为其画布内目标坐标，`animate` 可选。 |
| `repeaterPage` | `target` 为已开启分页的本页中继器，`page` 为 `first`、`previous`、`next` 或 `last`。 |
| `repeaterFilter` | `target` 为本页中继器，`filterName` 为筛选名，`value` 为布尔表达式，如 `[[Item.Level == 'Starter']]`。可带 `locals` 读取外部元件。设置 `replaceFilters: true` 时应用新筛选并清除其他筛选。 |
| `removeRepeaterFilter` | `target` 为本页中继器。填写 `filterName` 清除指定筛选，省略该字段清除全部筛选。 |

多个动作按数组顺序运行。手动打断循环时可依次设置 `stop`、指定状态或前后切换，再配置带 `repeatMs` 和 `delayFirst: true` 的循环动作。跨面板或嵌套交互需在导出后确认动作实际解析到了目标。

## 最小规格形状

```json
{
  "title": "Workspace",
  "pages": [
    {
      "id": "home",
      "name": "Home",
      "widgets": [
        {"type":"text","id":"title","name":"Heading","x":24,"y":24,"width":280,"height":36,"text":"Workspace","bold":true}
      ]
    }
  ]
}
```
