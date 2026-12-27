# Fast structural checks. Works without Axure on PowerShell 7 and Windows PowerShell 5.1.
param([Parameter(Mandatory)][string]$SpecPath, [switch]$Portable)
$ErrorActionPreference = 'Stop'
$path = (Get-Item -LiteralPath $SpecPath).FullName
$base = Split-Path -Parent $path
$format = & (Join-Path $PSScriptRoot 'inspect_spec.ps1') -SpecPath $path -IncludeProject
if ($format.Format -ne 'native') { throw 'Use zee-rp to validate an rp/1 project.' }
$project = $format.Project
$problems = [Collections.Generic.List[string]]::new()
$pageIds = [Collections.Generic.HashSet[string]]::new()
$pageNames = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
$vars = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
$assets = [Collections.Generic.HashSet[string]]::new()
$count = 0
foreach ($v in $project.variables) {
    if (!$v.name -or !$vars.Add($v.name)) { $problems.Add("Missing or duplicate variable: $($v.name)") }
}
foreach ($p in $project.pages) {
    if ($p.parent -and !$pageIds.Contains($p.parent)) { $problems.Add("$($p.id): parent must be declared earlier: $($p.parent)") }
    if (!$p.id -or !$pageIds.Add($p.id) -or !$p.name -or !$pageNames.Add($p.name)) { $problems.Add("Missing or duplicate page id/name: $($p.id)") }
}
function Read-WidgetTree($items, $scope, $rowId) {
    $names = [Collections.Generic.HashSet[string]]::new()
    $lastGroup = $null
    $groupCounts = [Collections.Generic.Dictionary[string,int]]::new()
    foreach ($member in $items) {
        $key = $member.groupName
        if ($null -ne $key) {
            if ([string]::IsNullOrWhiteSpace($key) -or $rowId) { $problems.Add("$scope invalid group name or repeater group") }
            if ($groupCounts.ContainsKey($key)) {
                if ($key -cne $lastGroup) { $problems.Add("$scope noncontiguous group: $key") }
                $groupCounts[$key]++
            } else {
                $groupCounts[$key] = 1
                [void]$names.Add($key)
            }
        }
        $lastGroup = $key
    }
    foreach ($groupName in $groupCounts.Keys) {
        if ($groupCounts[$groupName] -lt 2) { $problems.Add("$scope group requires two members: $groupName") }
    }
    foreach ($item in $items) {
        $where = "$scope/$($item.id)"
        if (!$item.id -or !$ids.Add($item.id)) { $problems.Add("$where missing or duplicate widget id") }
        if (!$item.name -or !$names.Add($item.name)) { $problems.Add("$where missing or duplicate widget name") }
        if ($null -ne $item.rotation -and ([string]$item.rotation -notmatch '^-?\d+$' -or [double]$item.rotation -lt -360 -or [double]$item.rotation -gt 360)) { $problems.Add("$where rotation must be an integer from -360 to 360") }
        if ($item.width -le 0 -or $item.height -le 0) { $problems.Add("$where requires positive dimensions") }
        if ($item.type -cnotin 'text','shape','image','input','textarea','droplist','listbox','checkbox','radio','panel','repeater') { $problems.Add("$where unsupported widget type: $($item.type)") }
        if ($item.type -eq 'image') {
            $src = [string]$item.src
            if (!$src) { $problems.Add("$where missing src"); continue }
            $absolute = [IO.Path]::IsPathRooted($src) -or $src -match '^[a-zA-Z]:|^\\'
            $file = [IO.Path]::GetFullPath([IO.Path]::Combine($base, $src))
            if ($Portable -and ($absolute -or !$file.StartsWith($base.TrimEnd('\','/') + [IO.Path]::DirectorySeparatorChar,[StringComparison]::Ordinal))) {
                $problems.Add("$where use a relative asset inside the spec folder: $src")
            }
            if (![IO.File]::Exists($file)) { $problems.Add("$where missing image: $src") }
            [void]$assets.Add($file)
        }
        if ($item.events) { $sources.Add(@{At=$where; Events=$item.events; Row=$rowId}) }
        if ($item.type -eq 'panel') {
            if (!$item.states) { $problems.Add("$where needs panel states") }
            foreach ($state in $item.states) { Read-WidgetTree $state.widgets "$where/$($state.id)" $null }
        }
        if ($item.type -eq 'repeater') {
            $tables[$item.id] = $item.columns.Count
            foreach ($row in $item.rows) {
                if ($row.Count -ne $item.columns.Count) { $problems.Add("$where row width differs from column count") }
            }
            if (@($item.widgets | Where-Object { $_.events }).Count -or @($item.events | Where-Object { $_.eventType -eq 'item' }).Count) {
                Read-WidgetTree $item.widgets $where $item.id
            } else {
                $outer = $ids
                $ids = [Collections.Generic.HashSet[string]]::new()
                Read-WidgetTree $item.widgets $where $item.id
                $script:count += $ids.Count
                $ids = $outer
            }
        }
    }
}
foreach ($p in $project.pages) {
    if ($null -ne $p.widgets -and $p.widgets -isnot [array]) { $problems.Add("$($p.id) widgets must be an array") }
    $ids = [Collections.Generic.HashSet[string]]::new()
    $tables = [Collections.Generic.Dictionary[string,int]]::new()
    $sources = [Collections.Generic.List[object]]::new()
    $sources.Add(@{At=$p.id; Events=$p.events})
    Read-WidgetTree $p.widgets $p.id $null
    $count += $ids.Count
    foreach ($source in $sources) {
        foreach ($event in $source.Events) {
            foreach ($case in $event.cases) {
                foreach ($a in $case.actions) {
                    $at = "$($source.At)/$($event.eventType)/$($a.type)"
                    if ($a.type -ceq "resize") {
                        if ($a.width -le 0 -or $a.height -le 0 -or [int]$a.durationMs -lt 0 -or [int]$a.durationMs -gt 10000 -or $a.transition -or ($a.easing -and $a.easing -cnotin "Swing","Linear","EaseOutBounce","EaseOutElastic")) { $problems.Add("$at invalid resize") }
                        if (!$ids.Contains([string]$a.target)) { $problems.Add("$at unknown resize target") }
                        continue
                    }
                    if ($null -ne $a.transition -or $null -ne $a.durationMs) {
                        if ($a.transition -cnotin "Fade","SlideLeft","SlideRight","SlideUp","SlideDown" -or $a.type -cnotin "setState","show","hide","toggle" -or $a.state -eq "stop") { $problems.Add("$at unsupported transition") }
                        if ([string]$a.durationMs -notmatch "^[1-9][0-9]{0,4}$" -or [int]$a.durationMs -gt 10000 -or ($a.repeatMs -and [int]$a.repeatMs -le [int]$a.durationMs)) { $problems.Add("$at invalid animation timing") }
                    }
                    foreach ($axis in @("xExpr","yExpr")) {
                        if ($null -ne $a.$axis -and ($a.type -cne "moveTo" -or [string]::IsNullOrWhiteSpace($a.$axis))) { $problems.Add("$at invalid $axis") }
                    }
                    if ($a.type -cnotin 'link','show','hide','toggle','wait','setText','setOption','setVariable','enable','disable','fireClick','moveX','moveXY','moveTo','setState','repeaterFilter','removeRepeaterFilter','repeaterPage','check','uncheck','add','update','delete') { $problems.Add("$at unsupported action") }
                    if ($a.type -ceq 'wait') { continue }
                    $targets = $ids
                    if ($a.type -ceq 'link') { $targets = $pageIds }
                    if ($a.type -ceq 'setVariable') { $targets = $vars }
                    if (!$targets.Contains([string]$a.target)) { $problems.Add("$at unknown target: $($a.target)") }
                    if ($a.type -in 'add','update','delete') {
                        if (!$tables.ContainsKey([string]$a.target)) { $problems.Add("$at expected repeater"); continue }
                        if ($a.type -ne 'delete' -and $a.cells.Count -ne $tables[$a.target]) { $problems.Add("$at provide one cell per column") }
                        if ($a.type -ne 'add' -and !$a.value -and $source.Row -cne $a.target) { $problems.Add("$at missing rule outside the target row") }
                    }
                }
            }
        }
    }
}
if ($problems.Count) { throw ("$($problems.Count) validation issues (first 10)" + [Environment]::NewLine + (($problems | Select-Object -First 10) -join [Environment]::NewLine)) }
[pscustomobject]@{Format='native'; Pages=$pageIds.Count; Widgets=$count; Assets=$assets.Count; PortableCheck=[bool]$Portable}
