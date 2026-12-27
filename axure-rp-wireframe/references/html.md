# HTML first • editable RP9

Use trusted local designs and synthetic records. Keep captured content, screenshots and indexes in the project, never in the skill. Capture runs page scripts and can perform real clicks. Avoid live transactions, credentials and sensitive content.

## Freeze and sample

For a new design, first make the HTML usable. Check hierarchy, typography, illustrations, space, contrast, scroll, transitions and error recovery on representative screens. Record the viewport and initial state of each reference. For approved HTML, start here without redesign. Choose a visually difficult screen, a form and a stateful view as applicable.

Requires Node with Playwright Chromium (optional RP_PLAYWRIGHT for module path, RP_BROWSER for executable), Python 3.10+ and Pillow for diff only. Use the same browser, fonts, scale 1 and seed for both views. Save a local job.json relative to the reference:

```json
{"url":"index.html","wait":800,"pages":[
 {"id":"home","name":"Home","width":390,"height":844,"hash":"home","ready":"main"},
 {"id":"detail","name":"Details","width":1280,"height":800,"steps":[{"click":"#details","wait":400}]}
]}
```

```powershell
$r="$skill/scripts"
node "$r/capture.cjs" job.json trial home
& "$r/check_spec.ps1" -SpecPath trial/spec.json -Portable
& "$r/build_axure_rp.ps1" -SpecPath trial/spec.json -OutRp trial/test.rp -PreviewDir trial/export
& "$r/build_axure_rp.ps1" -SpecPath trial/spec.json -ProbeRp trial/test.rp
node "$r/preview.cjs" trial trial/export
python "$r/diff.py" trial
```

Stop on any failed command. ProbeRp verifies saved structure, edits one nonempty native shape label on each eligible page in memory, saves a temporary copy and checks persisted text after reopening it. It does not change the source, test the GUI or verify every widget type. Inspect the eligible-page count. The probe also tests the first cell of nonempty top-level repeaters. Skip it only if neither editable shape text nor an eligible repeater is available. Use fresh directories. Omit trailing IDs to capture all. Give each page a unique ASCII identifier starting with a letter or underscore, and a unique export-safe name. A page may override url. A relative path is resolved against the job file. Keep the hash separate. Set ready to a visible selector and allow animations to settle. Use a local server for modules requiring HTTP.

## Rebuild

- spec.json is an editable first pass. sources.json maps IDs to DOM paths, hints, isolated artwork and possible actions. IDs depend on DOM order unless markup has unique IDs. Check identity before reapplying edits. Do not assume events, validation, responsive rules, accessibility or data flow have been translated.
- Per-page CSS selectors: root narrows traversal (viewport coordinates remain absolute), scroll selects the primary vertical container, ignore skips subtrees. overlay keeps a transparent sticky control above content. float instead scrolls it away with the content. Review the scrolled result. Multiple scrolling regions, clipping, rotated bounds, transforms, CSS-generated content, non-RGB colors, text shaping and stacking need inspection.
- Use decor for isolated graphical backgrounds including pseudo-elements, retaining real text and descendants as widgets. art explicitly treats a small element as a graphic. Images, icons and canvas/SVG drawings are assets, not editable vector internals. Never select forms, tables, full screens or controls as art. Rebuild interactive chart parts and changing labels natively. Password fields are blanked in the spec, but screenshots and other fields may contain data.
- Bind verified events in a separate generator/patch. Use [native schema](spec.md) for simple state changes, movement, input events and guards. Prefer small state panels. Capture alternative states via steps, extract only changed regions, preserve fixed controls and namespace repeated IDs. Mark every omitted control. Keep presentation and wiring separate so new captures do not erase edits.
- Verify native save/reopen, then browser interactions. Pass an optional third argument to preview.cjs after the export folder, a JSON file such as `{"home":[{"click":[80,90],"text":"Open"},{"fill":"input","value":"42","visible":"#result","shot":"updated"}]}`. Steps can scroll [x,y,dy], wait in ms, check exact visible text or a visible selector. Use user-like key events. Click-only steps do not prove a result. Test back, repeated actions, validation and states outside the first viewport. preview.json separately reports errors, broken images and potential overflow. Inspect flagged labels.
- diff.json ranks 96px tiles by mean maximum-channel absolute error. MAE averages RGB absolute errors on 0–255. changed_pct counts pixels where any channel differs by more than 32. Compare small.png pairs, then inspect suspect tiles at actual size. Never accept a score alone or infer animation, task completion, editing or quota usage from pixels. Only compare matching viewports and states.

## Keep context small

```powershell
python "$r/rp.py" index trial/spec.json idx
python "$r/rp.py" query idx --limit 4
python "$r/rp.py" query idx home Heading
python "$r/rp.py" query idx '@Filter'
python "$r/rp.py" patch trial/spec.json next/spec.json changes.json
python "$r/rp.py" subset next/spec.json slice/spec.json home
python "$r/rp.py" summary trial
```

The local index checks the source hash. Reindex in a fresh folder after edits. The default query returns page ID, name, widget, outbound, inbound and approximate variable counts. Page queries return matching IDs, type, name, local rectangle and event count. Variable lookup is lexical. The page hash in index.json names its JSON shard. Keep the original spec authoritative. Changes are shallow field replacements such as `[{"page":"home","id":"title","expect":{"text":"A"},"set":{"text":"B"}}]`. Include preconditions. Arrays replace entire arrays. Validate again before building.

Subset follows parent-page and outgoing link dependencies transitively and copies referenced local images. Cycles can include the whole project. For isolated visual work capture only changed IDs before wiring. Do not silently break real links. Retest shared variables, assets and affected inbound paths in the assembled project. Summary recognizes preview.json and result.json/结果.json with boolean ok or passed, flags unknown schemas and does not establish coverage. Archive raw logs locally. Handoff only changed IDs, observed checks, remaining differences and next action.

Run python tests/html_smoke.py NEW_FOLDER from the skill root for capture and incremental regression checks. Use a fresh output folder. These checks do not launch RP9.

For explicit state and trigger mappings, CSS effect traces, RP9 animation and stronger browser assertions, see [motion](motion.md). No source events are imported without a binding. For a single step, require an observable outcome before counting it toward interaction coverage.
