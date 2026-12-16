[CmdletBinding()]
param([string]$AxureDir, [string]$OutDir, [switch]$Browser, [switch]$CheckOnly)
$ErrorActionPreference = 'Stop'
if ($CheckOnly -and $Browser) { throw 'Use -Browser or -CheckOnly, not both.' }
$tests = Join-Path (Split-Path -Parent $PSScriptRoot) 'tests'
$cases = @('repeater','edit','smoke')
if (!$CheckOnly) {
    if (!$OutDir) { throw 'Provide a new -OutDir or use -CheckOnly.' }
    $OutDir = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutDir)
    if (Test-Path -LiteralPath $OutDir) { throw 'Use a new directory for selftest.' }
    $info = & (Join-Path $PSScriptRoot 'doctor.ps1') -AxureDir $AxureDir
    if (!$info.Ready) { throw (($info.Issues + $info.Notes) -join ' ') }
    $AxureDir = $info.AxureDir
    if ($Browser) { $null = Get-Command node -ErrorAction Stop }
}
foreach ($case in $cases) {
    $spec = Join-Path $tests "$case.json"
    $report = & (Join-Path $PSScriptRoot 'check_spec.ps1') -SpecPath $spec -Portable
    Write-Output "Checked $case ($($report.Pages) pages, $($report.Widgets) widgets)"
    if ($CheckOnly) { continue }
    $rp = Join-Path $OutDir "$case.rp"
    $html = Join-Path $OutDir $case
    & (Join-Path $PSScriptRoot 'build_axure_rp.ps1') -AxureDir $AxureDir -SpecPath $spec -OutRp $rp -PreviewDir $html
    if ($Browser) {
        & node (Join-Path $tests "$case.cjs") $html
        if ($LASTEXITCODE -ne 0) { throw "Browser test failed: $case" }
    }
}
if ($CheckOnly) { Write-Output 'Static checks only. No RP or browser test was run.' }
elseif (!$Browser) { Write-Output 'Build, reopen and export completed. Browser tests were not requested.' }
