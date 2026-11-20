param(
    [Parameter(Mandatory)][string]$AxureDir,
    [Parameter(Mandatory)][string]$RpPath,
    [Parameter(Mandatory)][string]$OutDir
)
$ErrorActionPreference = 'Stop'
$axure = (Resolve-Path -LiteralPath $AxureDir).Path
$rp = (Resolve-Path -LiteralPath $RpPath).Path
$out = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutDir)
$version = (Get-Item -LiteralPath (Join-Path $axure 'AxureRP9.exe')).VersionInfo
$build = '{0}.{1}.{2}.{3}' -f $version.FileMajorPart,$version.FileMinorPart,$version.FileBuildPart,$version.FilePrivatePart
if ($build -ne '9.0.0.3665') {
    throw "This helper supports Axure RP 9.0.0.3665. Detected $build. Export from the matching Axure editor."
}
if ((Test-Path -LiteralPath $out) -and (Get-ChildItem -LiteralPath $out -Force | Select-Object -First 1)) {
    throw 'Choose a new or empty output directory.'
}
$compiler = Join-Path $env:windir 'Microsoft.NET/Framework/v4.0.30319/csc.exe'
if (!(Test-Path -LiteralPath $compiler -PathType Leaf)) { throw 'The x86 .NET Framework C# compiler is unavailable.' }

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
        & $compiler /nologo /platform:x86 /out:ExportAxureHtml.exe /r:System.Windows.Forms.dll @(
            $references | ForEach-Object { '/r:' + (Join-Path $axure "$_.dll") }
        ) ExportAxureHtml.cs
        if ($LASTEXITCODE -ne 0) { throw "Compilation failed ($LASTEXITCODE)." }
        & .\ExportAxureHtml.exe $axure $rp $out
        if ($LASTEXITCODE -ne 0) { throw "Axure HTML export failed ($LASTEXITCODE)." }
    } finally { Pop-Location }
} finally {
    if (Test-Path -LiteralPath $fontLink) { [IO.Directory]::Delete($fontLink) }
    if ((Split-Path -Parent $work).TrimEnd('\') -eq $temp.TrimEnd('\') -and
        (Split-Path -Leaf $work) -match '^axure-rp-export-[a-f0-9]{32}$') {
        Remove-Item -LiteralPath $work -Recurse -Force
    }
}
