param(
    [string]$AxureDir,
    [Parameter(Mandatory)][string]$SpecPath,
    [Parameter(Mandatory,ParameterSetName="Build")][string]$OutRp, [Parameter(ParameterSetName="Build")][string]$PreviewDir,
    [Parameter(Mandatory,ParameterSetName="Probe")][string]$ProbeRp
)
$ErrorActionPreference = 'Stop'
$spec = (Resolve-Path -LiteralPath $SpecPath).Path
$format = & (Join-Path $PSScriptRoot 'inspect_spec.ps1') -SpecPath $spec
if ($format.Format -ne 'native') {
    throw 'This is a zee-rp rp/1 specification. Use zee.cmd check and generate, or rewrite it explicitly in the native JSON format.'
}
$envInfo = & (Join-Path $PSScriptRoot 'doctor.ps1') -AxureDir $AxureDir
if (!$envInfo.Ready) { throw (($envInfo.Issues + $envInfo.Notes) -join ' ') }
$axure = $envInfo.AxureDir
if ($ProbeRp) {
    $out = (Resolve-Path -LiteralPath $ProbeRp).Path
    $preview = "--probe"
} else {
$out = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutRp)
if ([IO.Path]::GetExtension($out) -ine '.rp' -or (Test-Path -LiteralPath $out)) {
    throw 'Choose a new output file with the .rp extension.'
}
$preview = ""
if ($PreviewDir) {
    $preview = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($PreviewDir)
    if ((Test-Path -LiteralPath $preview -PathType Leaf) -or $preview.TrimEnd('\') -eq $out) { throw "Choose a separate preview directory." }
    if ((Test-Path -LiteralPath $preview) -and (Get-ChildItem -LiteralPath $preview -Force | Select-Object -First 1)) {
        throw 'Choose a new or empty preview directory.'
    }
}
[void][IO.Directory]::CreateDirectory((Split-Path -Parent $out))
}
$compiler = $envInfo.Compiler
$temp = [IO.Path]::GetFullPath([IO.Path]::GetTempPath())
$work = Join-Path $temp ('axure-rp-build-' + [guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($work)
$fontLink = Join-Path $work 'Fonts'
$references = 'Core','Platform','Platform.Win32','Model','AxDoc','Generators','Component','Client','Client.Win32','System.ValueTuple','StringFunctionsParser','StringFunctions'
try {
    New-Item -ItemType Junction -Path $fontLink -Target (Join-Path $axure 'Fonts') | Out-Null
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'BuildAxureRp.cs') -Destination (Join-Path $work 'BuildAxureRp.cs')
    Push-Location -LiteralPath $work
    try {
        & $compiler /nologo /codepage:65001 /platform:x86 /out:BuildAxureRp.exe /r:System.Windows.Forms.dll /r:System.Web.Extensions.dll /r:System.Drawing.dll @(
            $references | ForEach-Object { '/r:' + (Join-Path $axure "$_.dll") }
        ) BuildAxureRp.cs
        if ($LASTEXITCODE -ne 0) { throw "Compilation failed ($LASTEXITCODE)." }
        $session = Join-Path $PSScriptRoot 'native_session.ps1'
        & $session {
            if (!$ProbeRp -and (Test-Path -LiteralPath $out)) { throw 'RP output already exists.' }
            if ($PreviewDir -and (Test-Path -LiteralPath $preview) -and (Get-ChildItem -LiteralPath $preview -Force | Select-Object -First 1)) { throw 'Preview output already exists.' }
            & .\BuildAxureRp.exe $axure $spec $out $preview
            if ($LASTEXITCODE -ne 0) { throw "Axure RP build failed ($LASTEXITCODE)." }
        }
    } finally { Pop-Location }
} finally {
    if (Test-Path -LiteralPath $fontLink) { [IO.Directory]::Delete($fontLink) }
    if ((Split-Path -Parent $work).TrimEnd('\') -eq $temp.TrimEnd('\') -and
        (Split-Path -Leaf $work) -match '^axure-rp-build-[a-f0-9]{32}$') {
        Remove-Item -LiteralPath $work -Recurse -Force
    }
}
