$ErrorActionPreference = 'Stop'
$skill = Join-Path (Split-Path -Parent $PSScriptRoot) 'axure-rp-wireframe'
$check = Join-Path $skill 'scripts/check_spec.ps1'
& (Join-Path $skill 'scripts/selftest.ps1') -CheckOnly
$probe = & (Join-Path $skill 'scripts/doctor.ps1') -AxureDir (Join-Path $skill 'missing')
if ($probe.Ready -or !$probe.Issues.Count) { throw 'Explicit invalid installation must fail closed.' }
$dir = Join-Path ([IO.Path]::GetTempPath()) ('rp-check ' + [guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($dir)
$file = Join-Path $dir 'spec.json'
function Assert-Rejected($json, $message) {
    [IO.File]::WriteAllText($file, $json)
    try { & $check -SpecPath $file -Portable | Out-Null }
    catch {
        if ($_.Exception.Message -notmatch $message) { throw }
        return
    }
    throw "Expected rejection: $message"
}
try {
    $fixture = [IO.File]::ReadAllText((Join-Path $skill 'tests/edit.json'))
    Assert-Rejected ($fixture.Replace('"target": "rows"', '"target": "absent"')) 'unknown target'
    Assert-Rejected ($fixture.Replace('"id": "flag"', '"id": "rows"')) 'duplicate widget'
    Assert-Rejected ($fixture.Replace('"type": "moveXY"', '"type": "MoveXY"')) 'unsupported action'
    Assert-Rejected ($fixture.Replace('[[Item.Code == ''C'']]','')) 'missing rule'
    Assert-Rejected ($fixture.Replace('"id": "top"', '"id": "viewport"')) 'duplicate widget'
    $smoke = [IO.File]::ReadAllText((Join-Path $skill 'tests/smoke.json'))
    Assert-Rejected $smoke 'missing image'
    Assert-Rejected ($smoke.Replace('asset.png','../asset.png')) 'relative asset'
    Assert-Rejected '{"pages":[{"widgets":[]},{"root":{}}]}' 'mixed specification'
    Assert-Rejected '{"language":"rp/1","pages":[{"root":{}}]}' 'zee-rp'
    Write-Output 'Negative checks passed.'
} finally {
    if ([IO.File]::Exists($file)) { [IO.File]::Delete($file) }
    [IO.Directory]::Delete($dir)
}
