# 基础能力与实现路径

覆盖 Axure RP 常见入门内容，并把母版、中继器和自适应视图列为扩展项。提取具体任务的验收要求，用下表选择实现路径。

| 能力 | Agent 实现路径 | 验收 |
|---|---|---|
| 页面、画布和导航 | JSON 生成多页，`parent` 建立层级，`link` 建立原生跳转。用相邻视口对应的尺寸和语义页名。独立空目录或同页面的独立容器用编辑器整理。 | 复开查看页面树，点通入口、返回和二级页面。 |
| 形状、标签、图像及版式 | JSON 放置原生矩形、圆形、三角形等，设置文本、填充、描边、圆角；将图片嵌入 RP。用坐标、对齐和间距组织布局。线、流程连接线和钢笔自定义路径用编辑器完成，需保留连接关系时使用原生连接线。 | 确认在大纲能选择元件，文字可编辑，图片独立嵌入，层级、对齐和命中范围正确。 |
| 表格、列表及图表外观 | 固定表格、列表或图表用可编辑形状和文字按坐标布局。页面需要原生表格网格时用编辑器的表格元件，真实数据驱动的表格用中继器。 | 检查列头、对齐、边界和行操作，按要求验证选中、翻页及筛选。 |
| 表单控件 | JSON 支持原生输入框、多行文本、下拉、列表框、复选和单选组。可用失焦或文字变动触发校验，用条件和启禁用动作控制提交。错误提示可用独立标签和显隐动作。 | 真实输入、清空、切换选项、单选互斥和 Tab 顺序。 |
| 图层、分组和复用 | JSON 元件后定义者在上层。需原生分组时在编辑器中按区域分组并命名，跨页共享的页眉和导航用 RP9 母版。 | 查看大纲和层级，修改母版里一处文字后检查所有实例。 |
| 事件、用例和动作 | JSON 可执行链接、显示、隐藏、切换显隐、等待、面板切换和拖动。先明确触发事件、条件和动作顺序。表达式、条件组合及点击事件复用按[原生变量和表达式](expressions.md)配置，悬停样式可在编辑器补齐。 | 可见区域真实点击，确认操作目标正确。条件至少测一个成功和一个失败用例。 |
| 动态面板、弹层和切换 | JSON 生成多个命名状态。每状态各用自己的原点，重复显示的区域放在状态外。用显隐和切换状态实现常见弹层、Tab、折叠和分步。 | 复开确认每个状态都有正确子元件，测试进入、切换、关闭和复位。 |
| 原生轮播、滑动和拖动 | 页面载入触发重复切换，手动切换先停旧循环，再推进并重启。拖动把可移动对象放在小面板里，位置条件在释放时判断。二维拖动选 `moveXY`，长表单使用 `scrollY`。 | 至少验证一次完整循环、手动后完整间隔、左右滑动及拖动边界。 |
| 变量、数据交互及中继器 | JSON 中声明全局变量做跨页数据传递，局部变量用于动作和条件。[JSON 中继器](spec.md#中继器)生成数据列、行、项目模板、原生筛选和分页。行内和按规则增删改见[编辑示例](../tests/edit.json)。排序用编辑器补齐。 | 刷新或往返检查变量生命周期，验证空数据、无匹配、清除筛选、跨页和末页。 |
| 自适应、说明与交付 | 多设备任务在编辑器设自适应视图和断点，切换视图检查宽度和布局。按需添加页面说明、元件注释或流程图。先以本地 HTML 验收，按用户授权决定是否发布到外部。 | 逐一检查目标视口，比较导出 HTML 和 RP 中的实际版式与行为。 |

## 对照资料

- [入门与页面画布](https://docs.axure.com/axure-rp/reference/getting-started-video/) 和 [页面管理](https://docs.axure.com/axure-rp/reference/managing-pages/)
- [元件组织](https://docs.axure.com/axure-rp/reference/organizing-widgets/) 和 [分组](https://docs.axure.com/axure-rp/reference/widget-groups/)
- [表单输入](https://docs.axure.com/axure-rp/reference/text-fields-text-areas/) 和 [下拉选项](https://docs.axure.com/axure-rp/reference/droplists/)
- [事件、条件和动作](https://docs.axure.com/axure-rp/reference/events-cases-actions/) 和 [动态面板](https://docs.axure.com/axure-rp/reference/dynamic-panels/)
- [变量](https://docs.axure.com/axure-rp/reference/variables/) 和 [中继器](https://docs.axure.com/axure-rp/reference/repeaters/)
- [组件与母版](https://docs.axure.com/axure-rp/reference/creating-and-using-components/) 和 [自适应视图](https://docs.axure.com/axure-rp/reference/adaptive-views/)
- [HTML 导出配置](https://docs.axure.com/axure-rp/reference/customizing-html-output/)

官方在线资料会更新，安装版本的 UI 名称和功能以 Axure RP9 为准。现代文档中的 Components 对应 RP9 的 Masters 概念。

## 编辑器补齐步骤

- **原生分组与母版**。多选同一功能区的元件后分组并命名。跨页复用时建母版并替换各页重复区域，检查母版中的页面或元件引用在实例中是否仍有效。
- **变量与校验**。为需要跨页保留的数据建全局变量。由提交事件读取控件值，先处理空值和错误，再设置变量和跳转。目标页载入时读取变量。复测正常值、空值、更改后重提和返回。
- **高级中继器交互**。在数据表和项目模板已就绪后，用编辑器补齐排序或图片列。用不同类型及边界数据测试完整动作顺序。
- **自适应视图**。按要求设置基础视图和断点。在各视图分别调整位置、宽度和显隐。通过实际窗口宽度触发视图，逐个检查入口、Tab 顺序和弹层覆盖。
