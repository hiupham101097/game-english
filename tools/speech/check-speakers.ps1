param([Parameter(Mandatory)][string]$Folder)
$ErrorActionPreference='Stop'
# Capture the six features before the final projection, without altering the build.
$src=Get-Content "$PSScriptRoot/../../Assets/_Project/Scripts/Game/SpeechAcoustics.cs" -Raw
$src=$src.Replace('private struct Frame','public static double[] Features; private struct Frame')
$src=$src.Replace('double score=','Features=new[]{energyTime,pitchTime,pitchGap,accentTime,splitTime,peakGap}; double score=')
$type=Add-Type -TypeDefinition $src -PassThru|Where-Object Name -eq 'SpeechAcoustics'
$method=$type.GetMethod('Measure',[Reflection.BindingFlags]'Static,NonPublic')
$rows=foreach($set in 'pcm','holdout','unseen','transfer'){
    foreach($sample in (Get-Content "$Folder/$set/test.json" -Raw|ConvertFrom-Json)){
        if($sample.kind -ne 1){continue}
        $type::Features=$null
        $bytes=[IO.File]::ReadAllBytes("$Folder/$set/$($sample.name).wav")
        $null=$method.Invoke($null,[object[]]@($bytes,$true))
        $vector=$type::Features
        if(!$vector){continue}
        [pscustomobject]@{name=$sample.name;expected=$sample.label;f0=$vector[0];f1=$vector[1];f2=$vector[2];f3=$vector[3];f4=$vector[4];f5=$vector[5]}
    }
}
$rows|Export-Csv "$Folder/features.csv"
Write-Output "$($rows.Count) usable recordings out of 332"
python "$PSScriptRoot/validate-stress.py" "$Folder/features.csv"
if($LASTEXITCODE){throw 'Stress audit failed'}
