param(
    [Parameter(Mandatory = $true)]
    [string]$EditorPath,
    [string]$AcceptanceFolder,
    [string]$StagedRelease,
    [switch]$StageOnly,
    [switch]$IncludeSpeechAcceptance
)

$ErrorActionPreference = 'Stop'
$project = Split-Path -Parent $PSScriptRoot
$projectPrefix = $project.TrimEnd([IO.Path]::DirectorySeparatorChar) + [IO.Path]::DirectorySeparatorChar
$editor = (Resolve-Path -LiteralPath $EditorPath).Path
$stamp = Get-Date -Format 'yyyyMMdd-HHmmss-fff'
$logs = if ($StagedRelease) {
    (Resolve-Path -LiteralPath $StagedRelease).Path
} else {
    Join-Path $project "Logs/windows-total-$stamp"
}
$stagingWindows = Join-Path $logs 'Windows'
$candidate = Join-Path $stagingWindows 'BanTong'
$exe = Join-Path $candidate 'EnglishAdventureWorld.exe'
$archiveName = 'EnglishAdventureWorld-BanTong-Windows-x64.zip'
$candidateArchive = Join-Path $logs $archiveName
$models = Join-Path $project 'tools/.local-speech'
$speech = Join-Path $candidate 'EnglishAdventureWorld_Data/StreamingAssets/LocalSpeech'
$builds = Join-Path $project 'Builds'
$history = Join-Path $project "Logs/windows-release-history/$stamp"

function Assert-ProjectPath([string]$Path) {
    if (!([IO.Path]::GetFullPath($Path).StartsWith($projectPrefix, [StringComparison]::OrdinalIgnoreCase))) {
        throw "Path is outside the project: $Path"
    }
    $item = Get-Item -LiteralPath $Path -ErrorAction SilentlyContinue
    if ($item -and ($item.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
        throw "Path is a symbolic link or junction: $Path"
    }
}

$required = @('whisper/whisper-cli.exe', 'llama/llama-cli.exe', 'models/ggml-small.en-q5_1.bin',
    'models/qwen2.5-1.5b-instruct-q4_k_m.gguf', 'licenses/whisper.cpp.txt',
    'licenses/whisper-model.txt', 'licenses/llama.cpp.txt', 'licenses/qwen.txt')
foreach ($file in $required) {
    if (!(Test-Path -LiteralPath (Join-Path $models $file) -PathType Leaf)) {
        throw 'Run node tools/speech/setup-windows.mjs to prepare the local speech engines.'
    }
}

Assert-ProjectPath $logs
$buildLog = Join-Path $logs 'build.log'
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
if (!$StagedRelease) {
    New-Item -ItemType Directory -Path $candidate -Force | Out-Null
    unity build $project --editor-path $editor --target StandaloneWindows64 --output-path $exe --allow-dirty-build --no-tail --log-file $buildLog
    if ($LASTEXITCODE -ne 0 -or !(Test-Path -LiteralPath $exe -PathType Leaf)) {
        throw "The Windows build did not finish. See $buildLog."
    }

    New-Item -ItemType Directory -Path $speech -Force | Out-Null
    foreach ($part in @('whisper', 'llama', 'licenses')) {
        Copy-Item -LiteralPath (Join-Path $models $part) -Destination $speech -Recurse
    }
    $speechModels = New-Item -ItemType Directory -Path (Join-Path $speech 'models')
    foreach ($file in $required | Where-Object { $_ -like 'models/*' }) {
        Copy-Item -LiteralPath (Join-Path $models $file) -Destination $speechModels.FullName
    }

    if ((Get-Content (Join-Path $candidate 'EnglishAdventureWorld_Data/app.info') -Last 1) -ne 'English Adventure World') { throw 'Wrong release product name.' }
    $startupLog = Join-Path $logs 'startup.log'
    $player = Start-Process -FilePath $exe -ArgumentList '-batchmode', '-screen-fullscreen', '0', '-logFile', ('"' + $startupLog + '"') -WindowStyle Hidden -PassThru
    try {
        $deadline = [DateTime]::UtcNow.AddSeconds(180)
        do {
            if ($player.HasExited) { throw "The player exited with code $($player.ExitCode)." }
            Start-Sleep -Milliseconds 500
            $log = if (Test-Path -LiteralPath $startupLog) { Get-Content -LiteralPath $startupLog -Raw } else { "" }
        } until (($log -match 'Direct3D' -and $log -match 'UnloadTime' -and $log -match 'Account screen ready') -or [DateTime]::UtcNow -ge $deadline)
        if ($log -notmatch 'Direct3D' -or $log -notmatch 'UnloadTime' -or $log -notmatch 'Account screen ready' -or $log -match 'NullReferenceException|MissingMethodException') {
            throw "The player did not initialize. See $startupLog."
        }
    } finally {
        if (!$player.HasExited) { Stop-Process -InputObject $player }
        $player.Dispose()
    }

    [IO.Compression.ZipFile]::CreateFromDirectory($candidate, $candidateArchive, [IO.Compression.CompressionLevel]::NoCompression, $false)
} else {
    if ((Get-Content (Join-Path $candidate 'EnglishAdventureWorld_Data/app.info') -Last 1) -ne 'English Adventure World') { throw 'Wrong release product name.' }
    $startupLog = Join-Path $logs 'startup.log'
    $startup = Get-Content -LiteralPath $startupLog -Raw
    if (!(Test-Path -LiteralPath $exe -PathType Leaf) -or
        (Get-Content -LiteralPath $buildLog -Raw) -notmatch 'Build Finished, Result: Success\.' -or
        $startup -notmatch 'Direct3D' -or $startup -notmatch 'UnloadTime' -or
        $startup -notmatch 'Account screen ready' -or $startup -match 'NullReferenceException|MissingMethodException') {
        throw "The staged build did not finish or start successfully. See $logs."
    }
}
$archive = [IO.Compression.ZipFile]::OpenRead($candidateArchive)
try {
    $entries = @{}
    foreach ($entry in $archive.Entries) { $entries[$entry.FullName.Replace('\', '/')] = $entry }
    $files = @(Get-ChildItem -LiteralPath $candidate -Recurse -File)
    foreach ($file in $files) {
        $relative = $file.FullName.Substring($candidate.Length + 1).Replace('\', '/')
        if (!$entries.ContainsKey($relative) -or $entries[$relative].Length -ne $file.Length) {
            throw "ZIP content differs at $relative."
        }
    }
    $verify = @('EnglishAdventureWorld.exe') + ($required | ForEach-Object {
        "EnglishAdventureWorld_Data/StreamingAssets/LocalSpeech/$_"
    })
    foreach ($relative in $verify) {
        $stream = $entries[$relative].Open()
        try {
            $digest = (Get-FileHash -InputStream $stream -Algorithm SHA256).Hash
            if ($digest -ne (Get-FileHash -LiteralPath (Join-Path $candidate $relative) -Algorithm SHA256).Hash) {
                throw "ZIP checksum differs at $relative."
            }
        } finally {
            $stream.Dispose()
        }
    }
} finally {
    $archive.Dispose()
}

if ($StageOnly) {
    Write-Output "Verified $($files.Count) staged files. Pending Windows acceptance: $logs"
    return
}
if ($AcceptanceFolder) {
    $deadline = [DateTime]::UtcNow.AddMinutes(8)
    foreach ($stage in @('save', 'resume', 'completed')) {
        $file = Join-Path $AcceptanceFolder "$stage.xml"
        while (!(Test-Path -LiteralPath $file -PathType Leaf)) {
            if ([DateTime]::UtcNow -ge $deadline) { throw "Missing Windows report: $file" }
            Start-Sleep -Seconds 5
        }
        [xml]$result = Get-Content -LiteralPath $file -Raw -Encoding UTF8
        $expected = if ($stage -eq 'save' -and $IncludeSpeechAcceptance) { 13 } else { 12 }
        if ($result.SelectNodes('//test-case[@result="Passed"]').Count -ne $expected -or
            $result.SelectNodes('//test-case[@result="Failed"]').Count -ne 0) {
            throw "The Windows report did not pass: $file"
        }
    }
    & (Join-Path $PSScriptRoot 'check-guardian-runs.ps1') -Folder $AcceptanceFolder
}

$publishedWindows = Join-Path $builds 'Windows'
Assert-ProjectPath $publishedWindows
New-Item -ItemType Directory -Path $publishedWindows, $history -Force | Out-Null
$moved = New-Object 'System.Collections.Generic.List[Object]'
function Move-Release([string]$From, [string]$To) {
    Assert-ProjectPath $From
    Assert-ProjectPath $To
    if (Test-Path -LiteralPath $To) { throw "Destination already exists: $To" }
    $directory = Test-Path -LiteralPath $From -PathType Container
    if ($directory) { [IO.Directory]::Move($From, $To) }
    else { [IO.File]::Move($From, $To) }
    $moved.Add(@{ From = $From; To = $To; Directory = $directory })
}

try {
    foreach ($old in @(Get-ChildItem -LiteralPath $builds -File -Filter 'EnglishAdventureWorld-*-Windows-x64.zip')) {
        Move-Release $old.FullName (Join-Path $history $old.Name)
    }
    $publishedGame = Join-Path $publishedWindows 'BanTong'
    if (Test-Path -LiteralPath $publishedGame) { Move-Release $publishedGame (Join-Path $history 'BanTong') }
    $oldQa = Join-Path $builds 'WindowsQA'
    if (Test-Path -LiteralPath $oldQa) { Move-Release $oldQa (Join-Path $history 'WindowsQA') }
    Move-Release $candidate $publishedGame
    Move-Release $candidateArchive (Join-Path $builds $archiveName)
} catch {
    for ($index = $moved.Count - 1; $index -ge 0; $index--) {
        $operation = $moved[$index]
        Assert-ProjectPath $operation.To
        Assert-ProjectPath $operation.From
        if ($operation.Directory) { [IO.Directory]::Move($operation.To, $operation.From) }
        else { [IO.File]::Move($operation.To, $operation.From) }
    }
    throw
}
Write-Output "Verified $($files.Count) files and started the Windows player."
Write-Output (Join-Path $builds 'Windows/BanTong/EnglishAdventureWorld.exe')
Get-FileHash -LiteralPath (Join-Path $builds $archiveName) -Algorithm SHA256
