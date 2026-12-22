param([string]$Player = "$PSScriptRoot/../../Builds/Windows/BanTong")
$ErrorActionPreference = 'Stop'
$dll = (Resolve-Path (Join-Path $Player 'EnglishAdventureWorld_Data/Managed/Assembly-CSharp.dll')).Path
$game = [Reflection.Assembly]::LoadFile($dll)
$rubric = $game.GetType('EnglishAdventure.Presentation.RequiredIdeas', $true)
$idea = $rubric.GetNestedType('Idea', [Reflection.BindingFlags]::NonPublic)
$method = $rubric.GetMethod('ReviewShortAnswer', [Reflection.BindingFlags]'Static,NonPublic')
# Feed misaligned quotes directly to the shipped evidence pass. This does not invoke Unity's JSON reader.
$checks = @(
    @('Our hike was postponed because of lightning.', 'We visited a gallery instead.'),
    @('The crossing was cancelled.', 'Instead, we drove home.'),
    @('Our train was delayed.', 'Then I called the hotel.'),
    @('The flight was cancelled because of ice.', '')
)
foreach ($pair in $checks) {
    $response = ($pair -join ' ').Trim()
    $items = [Array]::CreateInstance($idea, 2)
    for ($i=0; $i -lt 2; $i++) {
        $row = [Activator]::CreateInstance($idea, $true)
        $row.status = 'met'
        $row.quote = $pair[0]
        $items.SetValue($row, $i)
    }
    $criteria = [string[]]@('Describe how the plan changed','Describe what you did next')
    $method.Invoke($null, [object[]]@($response, $criteria, $items))
    $expected = if ($pair[1]) { 'met' } else { 'missing' }
    if ($items[0].quote -cne $pair[0] -or $items[1].status -ne $expected -or $items[1].quote -cne $pair[1]) {
        throw "Action evidence mismatch for '$response' in $dll"
    }
}
Write-Output "Verified $($checks.Count) action evidence checks in $dll"
