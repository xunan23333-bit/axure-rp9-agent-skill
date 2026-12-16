[CmdletBinding()]
param([string]$AxureDir, [switch]$Json)
$ErrorActionPreference = 'Stop'
# Keep stdout machine readable. No compilation or application launch here.
$issues = [Collections.Generic.List[string]]::new()
$notes = [Collections.Generic.List[string]]::new()
$candidates = [Collections.Generic.List[string]]::new()
$required = '9.0.0.3665'
$compiler = $null
$selected = $null
$installed = $null
$source = 'auto'
$references = 'Core','Platform','Platform.Win32','Model','AxDoc','Generators','Component','Client','Client.Win32','System.ValueTuple','StringFunctionsParser','StringFunctions'
if ([Environment]::OSVersion.Platform -ne 'Win32NT') {
    $issues.Add('Native build/export requires Windows. Inspect specs here and build on Windows.')
} else {
    $compiler = Join-Path $env:windir 'Microsoft.NET/Framework/v4.0.30319/csc.exe'
    if (!(Test-Path -LiteralPath $compiler -PathType Leaf)) { $issues.Add('Missing x86 .NET Framework compiler: ' + $compiler) }
    if ($AxureDir) { $source = 'parameter'; $candidates.Add($AxureDir) }
    elseif ($env:AXURE_RP9_DIR) { $source = 'environment'; $candidates.Add($env:AXURE_RP9_DIR) }
    else {
        foreach ($base in 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion','HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion') {
            foreach ($app in Get-ItemProperty "$base\Uninstall\*" -ErrorAction SilentlyContinue) {
                if ($app.DisplayName -like 'Axure RP 9*' -and $app.InstallLocation) { $candidates.Add($app.InstallLocation) }
            }
        }
        foreach ($base in ${env:ProgramFiles(x86)}, $env:ProgramFiles) {
            if ($base) { $candidates.Add((Join-Path $base 'Axure\Axure RP 9')) }
        }
    }
    foreach ($dir in ($candidates | Select-Object -Unique)) {
        $exe = Get-Item -LiteralPath (Join-Path $dir 'AxureRP9.exe') -ErrorAction SilentlyContinue
        if (!$exe) { continue }
        $v = $exe.VersionInfo
        $installed = '{0}.{1}.{2}.{3}' -f $v.FileMajorPart,$v.FileMinorPart,$v.FileBuildPart,$v.FilePrivatePart
        if ($installed -ne $required) { $notes.Add("Found $installed in $dir"); continue }
        $selected = $exe.DirectoryName
        break
    }
    if (!$selected) {
        $issues.Add("Need Axure RP $required. Pass -AxureDir or set AXURE_RP9_DIR to its installation folder.")
    } else {
        foreach ($lib in $references) {
            if (!(Test-Path -LiteralPath (Join-Path $selected "$lib.dll") -PathType Leaf)) { $issues.Add("Missing $lib.dll") }
        }
        if (!(Test-Path -LiteralPath (Join-Path $selected 'Fonts') -PathType Container)) { $issues.Add('Missing Axure Fonts folder.') }
    }
    $tempPath = [IO.Path]::GetTempPath()
    if (!(Test-Path -LiteralPath $tempPath -PathType Container)) { $issues.Add('TEMP must be an existing writable local directory supporting junctions.') }
    if (!(Test-Path -LiteralPath (Join-Path $env:windir 'Fonts\msyh.ttc'))) { $notes.Add('Check Microsoft YaHei availability or choose fontName in the spec.') }
}
$result = [pscustomobject]@{
    Ready = ($issues.Count -eq 0); AxureDir = $selected; Source = $source
    Detected = $installed; Required = $required; Compiler = $compiler
    PowerShell = $PSVersionTable.PSVersion.ToString(); Issues = $issues.ToArray(); Notes = $notes.ToArray()
}
if ($Json) { $result | ConvertTo-Json -Depth 4 } else { $result }
