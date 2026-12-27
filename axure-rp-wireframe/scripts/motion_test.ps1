# End-to-end HTML -> bound native RP9 -> exported motion assertions.
[CmdletBinding()]
param([Parameter(Mandatory)][string]$OutDir, [string]$AxureDir)
$ErrorActionPreference = 'Stop'
$d = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutDir)
if (Test-Path -LiteralPath $d) { throw 'Choose a fresh output directory.' }
$tests = Join-Path (Split-Path -Parent $PSScriptRoot) 'tests'
& node "$PSScriptRoot/capture.cjs" "$tests/motion.json" $d
if ($LASTEXITCODE) { throw 'Capture failed' }
& python -B "$PSScriptRoot/bind.py" $d "$tests/motion.bind.json" bound.json
if ($LASTEXITCODE) { throw 'Binding failed' }
& "$PSScriptRoot/check_spec.ps1" -SpecPath "$d/bound.json" -Portable
& "$PSScriptRoot/build_axure_rp.ps1" -AxureDir $AxureDir -SpecPath "$d/bound.json" -OutRp "$d/motion.rp" -PreviewDir "$d/export"
& "$PSScriptRoot/build_axure_rp.ps1" -AxureDir $AxureDir -SpecPath "$d/bound.json" -ProbeRp "$d/motion.rp"
& node "$PSScriptRoot/preview.cjs" $d "$d/export" "$tests/motion.checks.json" "$d/bound.json"
if ($LASTEXITCODE) { throw 'Inspect preview.json and the failing frame' }
& python "$PSScriptRoot/rp.py" summary $d
if ($LASTEXITCODE) { throw 'Incomplete test report' }
