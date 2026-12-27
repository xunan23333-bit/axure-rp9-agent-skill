# Native interactions from an HTML reference

The capture is a layout and state extractor. It cannot translate arbitrary JavaScript, business rules or spring physics. Use simple RP9 actions and prove the exported behavior. Read only the relevant recipe. Use the same browser configuration as [HTML capture](html.md).

## Fast verification

Run `scripts/motion_test.ps1 -OutDir NEW_DIRECTORY` for the full reference, capture, binding, native build, persisted text probe and browser assertions. Run `scripts/selftest.ps1 -Browser -OutDir OTHER_DIRECTORY` separately for existing components. Use `tests/motion.json`, `motion.bind.json` and `motion.checks.json` as the minimal example. These tests need Windows RP9, Node + Playwright and Python.

## Reuse states

1. Select one changing area and its triggers. Define groups as unique CSS selectors in a capture page or its defaults. Group IDs are keys such as `{"card":"#card","next":"#next"}`. Each group must be rendered in the capture. Add another page ID for each needed state using click, hover or fill steps on the same reference. For an initially hidden panel, capture the visible version then specify hidden in the binding. Keep a separate screenshot of the actual initial reference for comparison.
2. For timing discovery, set traceMotion true on a job or page. It opts out of reduced motion. Inspect only sources.json → page → effects. Rows contain step number (0 = entry), target, CSS property/animation, CSS duration list and easing. The trace is capped at 100 start events. Multiple durations need matching to their CSS properties. Do not infer actual frame timing, Web Animations API, JavaScript tweens or full equivalence from this trace. Capture after motion settles.
3. Use a small binding file. Only the base IDs in pages are emitted. State values refer to captured page IDs. `on` maps external groups to native events and action arrays. `inside` maps a state ID to triggers inside that state. This is suitable for mutually exclusive controls, a switch, tabs or an icon toggle. Native JSON conditions and global data logic still belong in a project generator. Avoid wrapping an entire screen. Use the smallest region that preserves the original composition.
4. Layers must be contiguous, within one coordinate space and equal in size across states. Non-overlapping regions work best. The binder uses transparent hit areas for composite controls. Do not cover editable fields. Verify every click area after scrolling, including its edges. Triggers in other panel states will be inactive. Verify every state and return path. Unsupported controls stay unbound.

```powershell
node "$r/capture.cjs" job.json work
python -B "$r/bind.py" work bindings.json bound.json
& "$r/check_spec.ps1" -SpecPath work/bound.json -Portable
& "$r/build_axure_rp.ps1" -SpecPath work/bound.json -OutRp work/demo.rp -PreviewDir work/export
& "$r/build_axure_rp.ps1" -SpecPath work/bound.json -ProbeRp work/demo.rp
node "$r/preview.cjs" work work/export checks.json work/bound.json
python "$r/rp.py" summary work
python "$r/diff.py" work work/bound.json
```

Stop on failures. Run diff only for matching initial states. Use a new folder for each independent run. The final spec argument lets the verifier skip source-only states.

## Effects

- Events include mouseEnter, mouseLeave, mouseDown and mouseUp. Provide touch alternatives for critical controls. Use setState for state changes, show/hide for overlays. Optional transition is Fade, SlideLeft, SlideRight, SlideUp or SlideDown with durationMs 1–10000. For repeating transitions, repeatMs must exceed durationMs. No transition on stop. Verify a chosen direction in export. Keep fast input available when possible.
- Native resize takes target, positive integer width and height, optional durationMs and easing. Default Swing, alternatives Linear, EaseOutBounce and EaseOutElastic. It anchors at center. Check the exported widget supports resizing and has clearance. Only use this for local feedback, not full-screen zoom.
- Binder-only shorthand `{"type":"pulse","panel":"mark","state":"on","scale":1.25,"durationMs":220}` after a setState turns one unique image in the destination state into a grow / wait / restore sequence. Optional kind shape selects a single non-trigger shape. Scale must be above 1 and at most 2, duration 100–2000 ms. The generated actions are editable and use no runtime injection. Keep a separate, stable hit area. Verify repeated taps, final size, position and state. It approximates a spring.

## Testing

The verifier records executed steps, steps containing assertions, browser errors, initial possible overflow, broken images and bounded animation traces. An action alone is not an assertion. Summary separates visual-only exports from interactions. Test specific outcomes, not visibility of something that was already there.

- `{"hover":[100,80],"visible":"[data-label='Tip']"}` or `{"click":[90,30],"repeat":3,"interval":45,"hidden":"[data-label='Off']"}`. Hidden must match exactly one existing element. Use exact visible text, or target selector with textAt/inputValue. Input steps use sequential keys and Tab. Test paste and IME separately where relevant.
- Add `"motion":{"selector":"[data-label='Open']","property":"opacity","from":0,"to":1}` to a step with sufficient wait for settling. Supports opacity and bounding box values such as left or width. For a pulse, use from, peak, to, tolerance in pixels and optional center [x,y] with 1px drift allowance. The trace needs at least two distinct intermediate values and a matching final value. It detects jumps or a wrong property. It does not certify exact easing, duration or performance. A heavily loaded browser may miss frames. Review traces before changing thresholds.
- Inspect one representative result and any flagged areas. Retain evidence of untested paths. State which effects are exact, approximated, static or omitted.
