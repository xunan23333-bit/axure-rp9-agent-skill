param(
    [Parameter(Mandatory)][string]$AxureDir,
    [Parameter(Mandatory)][string]$SpecPath,
    [Parameter(Mandatory)][string]$OutRp, [string]$PreviewDir
)
$ErrorActionPreference = 'Stop'
$spec = (Resolve-Path -LiteralPath $SpecPath).Path
$format = & (Join-Path $PSScriptRoot 'inspect_spec.ps1') -SpecPath $spec
if ($format.Format -ne 'native') {
    throw 'This is a zee-rp rp/1 specification. Use zee.cmd check and generate, or rewrite it explicitly in the native JSON format.'
}
$axure = (Resolve-Path -LiteralPath $AxureDir).Path
$out = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutRp)
$version = (Get-Item -LiteralPath (Join-Path $axure 'AxureRP9.exe')).VersionInfo
$build = '{0}.{1}.{2}.{3}' -f $version.FileMajorPart,$version.FileMinorPart,$version.FileBuildPart,$version.FilePrivatePart
if ($build -ne '9.0.0.3665') {
    throw "This helper supports Axure RP 9.0.0.3665. Detected $build. Use the matching editor or an independently verified generator."
}
if ([IO.Path]::GetExtension($out) -ine '.rp' -or (Test-Path -LiteralPath $out)) {
    throw 'Choose a new output file with the .rp extension.'
}
$preview = ""
if ($PreviewDir) {
    $preview = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($PreviewDir)
    if ((Test-Path -LiteralPath $preview) -and (Get-ChildItem -LiteralPath $preview -Force | Select-Object -First 1)) {
        throw 'Choose a new or empty preview directory.'
    }
}
[void][IO.Directory]::CreateDirectory((Split-Path -Parent $out))
$compiler = Join-Path $env:windir 'Microsoft.NET/Framework/v4.0.30319/csc.exe'
if (!(Test-Path -LiteralPath $compiler -PathType Leaf)) { throw 'The x86 .NET Framework C# compiler is unavailable.' }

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
        & $compiler /nologo /platform:x86 /out:BuildAxureRp.exe /r:System.Windows.Forms.dll /r:System.Web.Extensions.dll /r:System.Drawing.dll @(
            $references | ForEach-Object { '/r:' + (Join-Path $axure "$_.dll") }
        ) BuildAxureRp.cs
        if ($LASTEXITCODE -ne 0) { throw "Compilation failed ($LASTEXITCODE)." }
        & .\BuildAxureRp.exe $axure $spec $out $preview
        if ($LASTEXITCODE -ne 0) { throw "Axure RP build failed ($LASTEXITCODE)." }
    } finally { Pop-Location }
} finally {
    if (Test-Path -LiteralPath $fontLink) { [IO.Directory]::Delete($fontLink) }
    if ((Split-Path -Parent $work).TrimEnd('\') -eq $temp.TrimEnd('\') -and
        (Split-Path -Leaf $work) -match '^axure-rp-build-[a-f0-9]{32}$') {
        Remove-Item -LiteralPath $work -Recurse -Force
    }
}
