# 原生变量和表达式

适用于原生 JSON 路线和 Axure RP 9.0.0.3665。变量、动作、条件和表达式都保存在 RP 中，可以在交互面板里编辑。

## 数据来源

- 项目级 `variables` 是 `{"name":"ItemCount","value":"0"}` 这样的数组。名称以英文字母或下划线开头，其余字符可用字母、数字和下划线。默认值和动作值写成字符串。
- 动作或单条比较可以声明 `locals`。`{"name":"Choice","target":"options","property":"selectedOption"}` 从本页列表读取选中项。`property` 省略或写 `text` 时读取元件文本或输入值。
- 用 `[[...]]` 括住表达式。字符串外可以混写文字，如 `共[[ItemCount]]项`。注意 Axure 的 `+` 可能对数字字符串执行加法，连接字符串用 `.concat(...)`。
- 字符串相等、数值相等和大小写处理需要分别测试。需要严格匹配任意字符串时，可用等长检查和 `indexOf`；需要忽略大小写时先调用 `toLowerCase()`。

## 分支和动作

`condition` 可写单条比较或递归的 `all` / `any`，支持 `eq`、`ne`、`gt`、`ge`、`lt`、`le`。每条比较声明自己用到的局部变量。

```json
{
  "condition": {
    "left": "[[Query.length]]",
    "op": "ge",
    "right": "2",
    "locals": [{"name":"Query","target":"search"}]
  },
  "actions": [
    {"type":"enable","target":"apply"},
    {"type":"setText","target":"status","value":"可以应用"}
  ]
}
```

同一 IF 组的用例按顺序匹配。想在主分支执行后再判断，就用 `newIf: true` 开下一组。需要多处运行同一段短操作时，可用 `fireClick` 调用命名元件的点击事件。定时任务用面板重复切换和 `panelStateChanged`，到期后用 `setState` 的 `stop` 停止重复。

构建时会用本机 Axure 解析器检查值和条件中的表达式。预览仍需点通涉及的分支，验证浏览器时区、实际元件值、交互顺序和条件边界。表达式函数见[Axure变量](https://docs.axure.com/axure-rp/reference/variables/)和[Axure表达式](https://docs.axure.com/axure-rp/reference/math-functions-expressions/)。
