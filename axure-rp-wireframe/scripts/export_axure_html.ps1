param(
    [string]$AxureDir,
    [Parameter(Mandatory)][string]$RpPath,
    [Parameter(Mandatory)][string]$OutDir
)
$ErrorActionPreference = 'Stop'
$envInfo = & (Join-Path $PSScriptRoot 'doctor.ps1') -AxureDir $AxureDir
if (!$envInfo.Ready) { throw (($envInfo.Issues + $envInfo.Notes) -join ' ') }
$axure = $envInfo.AxureDir
$rp = (Resolve-Path -LiteralPath $RpPath).Path
$out = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutDir)
if (!(Test-Path -LiteralPath $rp -PathType Leaf) -or [IO.Path]::GetExtension($rp) -ine '.rp') { throw 'Expected an existing .rp file.' }
if (Test-Path -LiteralPath $out -PathType Leaf) { throw 'Expected a directory for HTML.' }
if ((Test-Path -LiteralPath $out) -and (Get-ChildItem -LiteralPath $out -Force | Select-Object -First 1)) {
    throw 'Choose a new or empty output directory.'
}
$compiler = $envInfo.Compiler
$temp = [IO.Path]::GetFullPath([IO.Path]::GetTempPath())
$work = Join-Path $temp ('axure-rp-export-' + [guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($work)
$fontLink = Join-Path $work 'Fonts'
$references = 'Core','Platform','Platform.Win32','Model','AxDoc','Generators','Component','Client','Client.Win32','System.ValueTuple'
try {
    New-Item -ItemType Junction -Path $fontLink -Target (Join-Path $axure 'Fonts') | Out-Null
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'ExportAxureHtml.cs') -Destination (Join-Path $work 'ExportAxureHtml.cs')
    Push-Location -LiteralPath $work
    try {
        & $compiler /nologo /codepage:65001 /platform:x86 /out:ExportAxureHtml.exe /r:System.Windows.Forms.dll @(
            $references | ForEach-Object { '/r:' + (Join-Path $axure "$_.dll") }
        ) ExportAxureHtml.cs
        if ($LASTEXITCODE -ne 0) { throw "Compilation failed ($LASTEXITCODE)." }
        $session = Join-Path $PSScriptRoot 'native_session.ps1'
        & $session {
            if ((Test-Path -LiteralPath $out) -and (Get-ChildItem -LiteralPath $out -Force | Select-Object -First 1)) { throw 'Export output already exists.' }
            & .\ExportAxureHtml.exe $axure $rp $out
            if ($LASTEXITCODE -ne 0) { throw "Axure HTML export failed ($LASTEXITCODE)." }
        }
    } finally { Pop-Location }
} finally {
    if (Test-Path -LiteralPath $fontLink) { [IO.Directory]::Delete($fontLink) }
    if ((Split-Path -Parent $work).TrimEnd('\') -eq $temp.TrimEnd('\') -and
        (Split-Path -Leaf $work) -match '^axure-rp-export-[a-f0-9]{32}$') {
        Remove-Item -LiteralPath $work -Recurse -Force
    }
}
