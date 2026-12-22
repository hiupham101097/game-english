param(
    [Parameter(Mandatory)][string]$Folder,
    [string]$Player="$PSScriptRoot/../../Builds/Windows/BanTong",
    [string]$Output="$PSScriptRoot/../../Logs"
)
$ErrorActionPreference='Stop'
$groups='pcm','holdout','unseen','transfer','fresh','fresh-phones'
$seen=@{}
$all=foreach($group in $groups){
    $dir=Join-Path $Folder $group
    & "$PSScriptRoot/check-human.ps1" -Folder $dir -Player $Player | Out-Host
    $report=Join-Path $Output "phase6-audio-v3-$group.csv"
    Copy-Item "$dir/results.csv" $report
    foreach($row in (Import-Csv $report)){
        if($seen.ContainsKey($row.name)){throw "Repeated clip $($row.name)"}
        $seen[$row.name]=$true
        $kind=switch($row.kind){
            '0' {if($group -eq 'transfer'){'split'}else{'end'}}
            '1' {'stress'}
            '2' {'sibilance'}
            default {throw 'Unknown acoustic task'}
        }
        [pscustomobject]@{task=$kind;correct=$row.actual -eq $row.expected;unknown=$row.actual -eq '0'}
    }
}
& "$PSScriptRoot/check-pauses.ps1" -Folder $Folder -Player $Player
Copy-Item "$Folder/pauses.csv" "$Output/phase6-audio-v3-pauses.csv"
$limits=@{split=@(25,25,0);end=@(20,20,0);stress=@(444,366,32);sibilance=@(191,164,21)}
foreach($kind in $limits.Keys){
    $samples=@($all|Where-Object task -eq $kind)
    $ok=@($samples|Where-Object correct).Count
    $unknown=@($samples|Where-Object unknown).Count
    $wrong=$samples.Count-$ok-$unknown
    "$kind $ok/$($samples.Count) correct, $wrong wrong, $unknown unclear"
    $total,$minimum,$maxErrors=$limits[$kind]
    if($samples.Count -ne $total -or $ok -lt $minimum -or $wrong -gt $maxErrors){
        throw "Regression on $kind"
    }
}
