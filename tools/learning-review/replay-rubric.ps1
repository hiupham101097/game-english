param([string]$Report,[switch]$Strict,[switch]$Evidence,[string]$Markdown)
$ErrorActionPreference='Stop'
$root=Resolve-Path "$PSScriptRoot/../.."
$source=Get-Content "$root/Assets/_Project/Scripts/Game/RequiredIdeas.cs" -Raw -Encoding utf8
$source=$source.Substring(0,$source.IndexOf('    internal static class PlacementRubrics')).Replace('using UnityEngine;','')
# Compile the game's evidence checks, adapting only the Unity JSON reader and member visibility.
$source=$source.Replace("internal sealed class RequiredIdeas","public sealed class RequiredIdeas").Replace("internal static RequiredIdeas Parse","public static RequiredIdeas Parse").Replace("private sealed class Idea","public sealed class Idea").Replace("private readonly Idea[] ideas","public readonly Idea[] ideas")
$source+='internal static class JsonUtility {public static T FromJson<T>(string json) => System.Text.Json.JsonSerializer.Deserialize<T>(json,new System.Text.Json.JsonSerializerOptions{IncludeFields=true});}}'
if(!('EnglishAdventure.Presentation.RequiredIdeas' -as [type])){Add-Type -TypeDefinition $source -CompilerOptions '/nowarn:0649'}
$catalog=(Get-Content "$root/Assets/_Project/Resources/PlacementRubrics.json" -Raw|ConvertFrom-Json).tasks
# With no log path, use the checked-in recordings. No model or network is required.
$recorded = !$Report
if($recorded){
    if($Markdown){throw "Pass an inference report containing the prompts to generate Markdown."}
    $Report=Join-Path $PSScriptRoot 'recorded-idea-checks.json'
    $cases=(Get-Content $Report -Raw | ConvertFrom-Json).cases
    $Strict=$true
}else{
    $data=Get-Content $Report -Raw | ConvertFrom-Json
    $cases=$data.items
}
if(!$cases -or @($cases.id|Sort-Object -Unique).Count -ne $cases.Count){throw "Empty report or duplicate case IDs"}
$notes=[System.Collections.Generic.List[string]]::new()
$labels=@{met='Đạt';missing='Thiếu ý';conflict='Sai ý';unclear='Chưa đủ căn cứ'}
$correct=0;$matched=0;$count=0;$falseAccepts=0;$uncertain=0
foreach($sample in $cases){
    if($recorded){
        $criteria=$sample.criteria
        $raw=$sample.raw
    }else{
        if(!$sample.returned){throw "Missing model response $($sample.id)"}
        $task=$catalog|Where-Object id -eq $sample.taskId
        $criteria=$task.criteria
        $raw=@{items=$sample.returned}|ConvertTo-Json -Depth 6 -Compress
    }
    if(!$criteria -or !$raw -or $criteria.Count -ne $sample.expected.Count){throw "Invalid fixture $($sample.id)"}
    if ($Markdown) {
        $prompt=if($sample.prompt){$sample.prompt}else{$task.prompt}
        $notes.Add("### $($sample.id) · $($sample.taskId)`n`n$prompt`n`n> $($sample.response)`n")
    }
    $items=[EnglishAdventure.Presentation.RequiredIdeas]::Parse($raw,$sample.response,$criteria).ideas
    $actual=$items.status
    if($actual.Count -ne $sample.expected.Count){throw "Wrong length"}
    for($i=0;$i -lt $actual.Count;$i++){
        if($items[$i].quote -and !$sample.response.Contains($items[$i].quote)){throw "Evidence not found"}
        if($sample.evidence -and $sample.evidence[$i] -and $items[$i].quote -cne $sample.evidence[$i]){
            throw "Quote mapped to the wrong criterion at $($sample.id) #$($i+1)"
        }
        if($actual[$i] -in 'met','conflict' -and [string]::IsNullOrWhiteSpace($items[$i].quote)){throw "Missing quote at $($sample.id) #$i"}
        if($Evidence){Write-Output "$($sample.id) $($i+1) $($criteria[$i]) [$($actual[$i])] $($items[$i].quote)"}
        if($Markdown){
            $detail=if($items[$i].quote){" · `“$($items[$i].quote)`”"}elseif($items[$i].feedback){" · $($items[$i].feedback)"}else{""}
            $notes.Add("- $($criteria[$i]) — $($labels[$actual[$i]])$detail")
        }
        if($actual[$i] -ne $sample.expected[$i]){Write-Output "Mismatch $($sample.id) $($criteria[$i]) expected $($sample.expected[$i]), received $($actual[$i])"}
        if($actual[$i] -eq $sample.expected[$i]){$correct++}
        if($actual[$i] -eq 'unclear'){$uncertain++}
        $count++
    }
    $accept= !($actual -ne 'met')
    $expected= !($sample.expected -ne 'met')
    if($accept -and !$expected){$falseAccepts++}
    if($accept -eq $expected){$matched++}
    Write-Output "$($sample.id) $($actual -join ',')"
    $notes.Add('')
}
Write-Output "$correct/$count criteria, $matched/$($cases.Count) acceptance decisions, $falseAccepts false accepts, $uncertain uncertain"
if($falseAccepts -or ($Strict -and ($correct -ne $count -or !$count)) -or ($recorded -and ($count -ne 501 -or $cases.Count -ne 186))){throw "Rubric regression: $Report"}
if($Markdown){
    $notes.Insert(0,"Mô hình trước khi kiểm tra bằng chứng khớp $($data.correct)/$count ý. Sau kiểm tra khớp $correct/$count ý và $matched/$($cases.Count) quyết định đủ ý.`n")
    $notes | Set-Content -LiteralPath $Markdown -Encoding utf8NoBOM
}
