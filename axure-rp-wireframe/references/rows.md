# Extract a native repeater from a short, uniform HTML sample

Use this only when several rendered rows are the same component with different text data. Decide on a representative interaction before conversion. Keep individual groups for independent forms, heterogeneous layouts, merged cells, irregular heights or different row logic. Never infer business actions from labels.

## Scope

The optional rows.py pass reads the **original** spec.json and sources.json from capture. It does not consume bound.json or a hand-edited candidate. For a combined project, apply this pass first on a slice, then merge the verified repeater in your project generator. Keep the original spec. Do not run a full list through capture when a few representative records plus a separately verified dataset suffice.

1. Include at least three unique row groups in the capture job. Each group must start with a full-sized background shape. Use one canvas, consecutive layers, equal boxes, equal vertical steps and identical styles. Row items must be static shapes, images or plain text. Image sources must match. The pass rejects existing events and external native references to these widgets. It cannot see business logic in the HTML. Review all original links before replacement.
2. Use the recipe in tests/rows.bind.json. rows gives group names in displayed order. columns maps zero-based template slots to valid dataset column names. If buttons is true, centered captions and fills are combined first. Count slots after merging. Only declare plain left-aligned text for data. The widest captured text box determines template width. Intersecting cells, undeclared differences and mixed styles are rejected. Author a custom repeater when there are optional fields or meaningful per-row layout differences.
3. bindings maps a slot to a checked caption and native event array. A target like @status resolves to a unique external capture group with one widget. Use [[Item.Title]] for a row value and a stable key column for operations on records. Test identical-looking rows with different keys where appropriate. Repeat interactions out of order. Verify scrolling and values after filtering or repagination if implemented.

## Regression sample

Use a fresh work folder. Stop on failure. Requires the same setup as HTML capture and the native build.

```powershell
$r="$skill/scripts"
$t="$skill/tests"
node "$r/capture.cjs" "$t/rows.json" work
python -B "$r/rows.py" work "$t/rows.bind.json" native.json
python -B "$t/rows_negative.py" work
& "$r/check_spec.ps1" -SpecPath work/native.json -Portable
& "$r/build_axure_rp.ps1" -SpecPath work/native.json -OutRp work/demo.rp -PreviewDir work/export
node "$r/preview.cjs" work work/export "$t/rows.checks.json" work/native.json
python "$r/diff.py" work work/native.json
& "$r/build_axure_rp.ps1" -SpecPath work/native.json -ProbeRp work/demo.rp
```

The sample checks a row button and a separate label. The persistence probe edits the first cell of eligible top-level nonempty repeater datasets in a temporary copy, then checks every saved row and the template structure. It does not alter the source RP. Repeaters inside panels are structurally checked without claiming the same data edit. This is separate from manually editing the file in the Axure GUI.
