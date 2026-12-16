param([Parameter(Mandatory)][string]$SpecPath, [switch]$IncludeProject)
$ErrorActionPreference = 'Stop'
$file = Get-Item -LiteralPath $SpecPath
try {
    $spec = ConvertFrom-Json -InputObject (Get-Content -Raw -Encoding UTF8 -LiteralPath $file.FullName)
} catch {
    throw "Invalid JSON specification: $($_.Exception.Message)"
}
if ($spec -isnot [pscustomobject] -or $spec.pages -isnot [array] -or $spec.pages.Count -eq 0) {
    throw 'Expected a JSON project with a nonempty pages array.'
}
$language = $spec.PSObject.Properties['language']
$native = @($spec.pages | Where-Object { $_ -is [pscustomobject] -and $_.PSObject.Properties['widgets'] })
$zee = @($spec.pages | Where-Object { $_ -is [pscustomobject] -and $_.PSObject.Properties['root'] })
if ($language -and $language.Value -ceq 'rp/1' -and $native.Count -eq 0 -and $zee.Count -eq $spec.pages.Count) {
    $format = 'zee-rp'
    $entrypoint = 'zee.cmd check --spec <path>'
} elseif (!$language -and $zee.Count -eq 0 -and $spec.pages.Count -gt 0 -and
          @($spec.pages | Where-Object { !($_ -is [pscustomobject]) }).Count -eq 0) {
    $format = 'native'
    $entrypoint = 'build_axure_rp.ps1'
} else {
    throw 'Unknown or mixed specification. Native pages use widgets; zee-rp requires language "rp/1" and page root. Do not mix these formats.'
}
$result = [pscustomobject]@{
    Format = $format
    PageCount = $spec.pages.Count
    Entrypoint = $entrypoint
}
if ($IncludeProject) { $result | Add-Member -NotePropertyName Project -NotePropertyValue $spec }
$result
