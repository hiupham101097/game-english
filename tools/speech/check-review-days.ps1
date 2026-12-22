param([string]$Player = "$PSScriptRoot/../../Builds/Windows/BanTong")
$ErrorActionPreference='Stop'
$path=(Resolve-Path (Join-Path $Player 'EnglishAdventureWorld_Data/Managed/Assembly-CSharp.dll')).Path
$history=[Reflection.Assembly]::LoadFile($path).GetType('EnglishAdventure.Presentation.SkillHistory',$true)
$apply=$history.GetMethod('Apply',[Reflection.BindingFlags]'Instance,NonPublic')
# In-memory only. Never change system time or touch a learner profile.
foreach($day in 1,7,30){
    foreach($success in $true,$false){
        $row=[Activator]::CreateInstance($history,$true)
        $field=$history.GetField("day$day")
        $apply.Invoke($row,[object[]]@(100,$true,$true))
        $apply.Invoke($row,[object[]]@((100+$day),$true,$false))
        if($field.GetValue($row) -ne 0){throw 'Assisted attempt counted'}
        $apply.Invoke($row,[object[]]@((100+$day),$success,$true))
        $apply.Invoke($row,[object[]]@((100+$day),(!$success),$true))
        $expected=if($success){1}else{-1}
        if($field.GetValue($row) -ne $expected){throw "First result lost on day $day"}
    }
}
Write-Output 'Passed six simulated review-day checks'
