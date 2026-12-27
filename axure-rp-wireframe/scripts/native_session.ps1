# RP9 initializes a shared per-user font log. Keep native calls in this
# Windows session sequential, even when different copies of the skill run.
param([Parameter(Mandatory)][scriptblock]$Operation)
$ErrorActionPreference = 'Stop'
$gate = [Threading.Mutex]::new($false, 'Local\AxureRP9AgentSkill_3665')
$held = $false
try {
    try {
        $held = $gate.WaitOne(0)
        if (!$held) {
            Write-Output 'Waiting for another local RP9 operation.'
            $held = $gate.WaitOne([TimeSpan]::FromMinutes(10))
        }
    } catch [Threading.AbandonedMutexException] {
        $held = $true
    }
    if (!$held) { throw 'Timed out waiting for the RP9 operation. Check other local builds.' }
    & $Operation
} finally {
    if ($held) { $gate.ReleaseMutex() }
    $gate.Dispose()
}
