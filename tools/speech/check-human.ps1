param([Parameter(Mandatory)][string]$Folder,[string]$Player)
$ErrorActionPreference='Stop'
if($Player){
    $dll=(Resolve-Path (Join-Path $Player 'EnglishAdventureWorld_Data/Managed/Assembly-CSharp.dll')).Path
    $type=[Reflection.Assembly]::LoadFile($dll).GetType('EnglishAdventure.Presentation.SpeechAcoustics',$true)
}else{
    $type=Add-Type -TypeDefinition (Get-Content "$PSScriptRoot/../../Assets/_Project/Scripts/Game/SpeechAcoustics.cs" -Raw) -PassThru|Where-Object Name -eq SpeechAcoustics
}
$measure=$type.GetMethod('Measure',[Reflection.BindingFlags]'Static,NonPublic')
$coach=$type.GetMethod('Coach',[Reflection.BindingFlags]'Static,NonPublic')
$blank=[byte[]]::new(32044)
[BitConverter]::GetBytes(16000).CopyTo($blank,24)
$blank[22]=1
$blank[34]=16
[Text.Encoding]::ASCII.GetBytes('data').CopyTo($blank,36)
foreach($mode in @('silent','clipped','noise')){
    if($mode -eq 'clipped'){for($i=44;$i -lt $blank.Length;$i+=2){$blank[$i]=255;$blank[$i+1]=127}}
    if($mode -eq 'noise'){[Random]::new(42).NextBytes($blank);$blank[22]=1;$blank[23]=0;$blank[34]=16;$blank[35]=0;[BitConverter]::GetBytes(16000).CopyTo($blank,24);[Text.Encoding]::ASCII.GetBytes('data').CopyTo($blank,36)}
    if($measure.Invoke($null,[object[]]@($blank,$true)) -ne 0){throw "Unsafe feedback on $mode audio"}
    if($coach.Invoke($null,[object[]]@($blank,''))){throw "Unexpected pitch feedback on $mode audio"}
}
$results=foreach($case in (Get-Content "$Folder/test.json" -Raw|ConvertFrom-Json)){
    $wav=[IO.File]::ReadAllBytes((Join-Path $Folder "$($case.name).wav"))
    $scores=$measure.Invoke($null,[object[]]@($wav,($case.kind -eq 1)))
    [pscustomobject]@{kind=$case.kind;name=$case.name;expected=$case.label;actual=$scores[$case.kind]}
}
if(!$results -or $results.Count -ne @($results.name|Sort-Object -Unique).Count){throw 'Missing or duplicate samples'}
$practice=$type.GetMethod('Practice',[Reflection.BindingFlags]'Static,NonPublic')
foreach($i in 0..7){
    $kind=if($i -lt 2){2}elseif($i -lt 6){1}else{0}
    $sample=$results|Where-Object kind -eq $kind|Select-Object -First 1
    if(!$sample){continue}
    $bytes=[IO.File]::ReadAllBytes((Join-Path $Folder "$($sample.name).wav"))
    $text=$practice.Invoke($null,[object[]]@($bytes,$i))
    if(!$text.Contains('không chấm nội dung')){throw "Missing practice feedback $i"}
}
$results|Export-Csv "$Folder/results.csv"
$results|Group-Object kind|ForEach-Object {
    $ok=@($_.Group|Where-Object {$_.actual -eq $_.expected}).Count
    $skip=@($_.Group|Where-Object actual -eq 0).Count
    "$($_.Name) $ok/$($_.Count) correct, $skip uncertain"
}
