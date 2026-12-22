param([Parameter(Mandatory)][string]$Folder,[string]$Player)
$ErrorActionPreference='Stop'
if($Player){
    $dll=(Resolve-Path (Join-Path $Player 'EnglishAdventureWorld_Data/Managed/Assembly-CSharp.dll')).Path
    $type=[Reflection.Assembly]::LoadFile($dll).GetType('EnglishAdventure.Presentation.SpeechAcoustics',$true)
}else{
    $type=Add-Type -TypeDefinition (Get-Content "$PSScriptRoot/../../Assets/_Project/Scripts/Game/SpeechAcoustics.cs" -Raw) -PassThru|Where-Object Name -eq SpeechAcoustics
}
$method=$type.GetMethod('Pauses',[Reflection.BindingFlags]'Static,NonPublic')
$coach=$type.GetMethod('Coach',[Reflection.BindingFlags]'Static,NonPublic')
$cases=@(Get-Content "$Folder/transfer/test.json" -Raw|ConvertFrom-Json|Where-Object kind -eq 0)
if($cases.Count -ne 25 -or !$cases[0].ms){throw 'Prepare the transfer set with timestamps first'}
$rows=foreach($group in ($cases|Group-Object source)){
    $wav=[IO.File]::ReadAllBytes("$Folder/holdout/$($group.Name).wav")
    $marks=$method.Invoke($null,(,$wav))
    $note=$coach.Invoke($null,@($wav,''))
    $shown=0
    for($i=0;$i -lt $marks.Length -and $shown -lt 2;$i+=2){
        if(!$marks[$i+1]){continue}
        $direction=if($marks[$i+1] -gt 0){'lên giọng'}else{'xuống giọng'}
        $seconds=($marks[$i]/1000.0).ToString('0.0')
        if(!$note.Contains("Trước chỗ ngắt ở $seconds giây · $direction.")){throw "Coach mismatch for $($group.Name)"}
        $shown++
    }
    if(([regex]::Matches($note,'Trước chỗ ngắt')).Count -ne $shown){throw 'Unexpected extra hint'}
    $remaining=[Collections.ArrayList]::new()
    $remaining.AddRange($group.Group)
    for($i=0;$i -lt $marks.Length;$i+=2){
        $time=$marks[$i]
        $nearest=$remaining|Sort-Object {[Math]::Abs($_.ms-$time)}|Select-Object -First 1
        $status='unmatched'
        if($nearest -and [Math]::Abs($nearest.ms-$time) -le 180){
            $remaining.Remove($nearest)
            $status=if(!$marks[$i+1]){'unclear'}elseif($marks[$i+1] -eq $nearest.label){'correct'}else{'wrong'}
        }else{$nearest=$null}
        [pscustomobject]@{source=$group.Name;reference=$nearest.ms;detected=$time;expected=$nearest.label;actual=$marks[$i+1];status=$status}
    }
    foreach($case in $remaining){
        [pscustomobject]@{source=$group.Name;reference=$case.ms;detected=$null;expected=$case.label;actual=$null;status='missed'}
    }
}
$rows|Export-Csv "$Folder/pauses.csv"
$rows|Group-Object status|ForEach-Object {"$($_.Name) $($_.Count)"}
if(@($rows|Where-Object status -eq correct).Count -lt 21 -or
    @($rows|Where-Object status -eq wrong).Count -gt 0 -or
    @($rows|Where-Object status -eq unmatched).Count -gt 6){throw 'Pause detection regression'}
