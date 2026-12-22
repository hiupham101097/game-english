param([Parameter(Mandatory = $true)][string]$Folder)
$ErrorActionPreference = 'Stop'

$areas = @('Forest', 'Dungeon', 'Battlefield')
$stages = @('save', 'resume', 'completed')
foreach ($stage in $stages) {
    $rows = @(Import-Csv -LiteralPath (Join-Path $Folder "guardians-$stage.csv"))
    if ($rows.Count -ne 54) { throw "$stage has $($rows.Count) guardian cases instead of 54" }
    $before = $stages.IndexOf($stage)
    $after = [Math]::Min(2, $before + 1)
    $remaining = @{}
    foreach ($player in 1..3) {
        foreach ($level in 'A1','A2','B1','B2','C1','C2') {
            foreach ($area in $areas) {
                $remaining["$player/$level/$area"] = $true
            }
        }
    }
    foreach ($row in $rows) {
        $id = "$($row.player)/$($row.level)/$($row.area)"
        if (!$remaining.ContainsKey($id)) { throw "$stage has an unexpected or duplicate guardian case $id" }
        $remaining.Remove($id)
        $badges = @(0, ($areas.IndexOf($row.area) + 1), 3)[$before]
        if ($row.before -cne "$before" -or $row.after -cne "$after" -or $row.expectedBadges -cne "$badges") {
            throw "$stage has inconsistent progress for $id"
        }
    }
}
Write-Output 'Verified 54 guardian cases across three launches.'
