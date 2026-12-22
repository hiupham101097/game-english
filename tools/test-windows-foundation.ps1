param(
    [Parameter(Mandatory = $true)]
    [string]$EditorPath
)

$ErrorActionPreference = 'Stop'
$editor = (Resolve-Path -LiteralPath $EditorPath).Path
$project = Split-Path -Parent $PSScriptRoot
$run = Get-Date -Format 'yyyyMMdd-HHmmss-fff'
$logs = Join-Path $project "Logs/phase-1-windows-acceptance-$run"
$output = Join-Path $logs 'Player'
$exe = Join-Path $output 'WindowsFoundationTests.exe'
New-Item -ItemType Directory -Path $logs, $output | Out-Null

function Invoke-Hidden([string]$Program, [string[]]$Arguments, [int]$TimeoutSeconds) {
    $process = Start-Process -FilePath $Program -ArgumentList $Arguments -WindowStyle Hidden -PassThru
    try {
        if (!$process.WaitForExit($TimeoutSeconds * 1000)) {
            Stop-Process -InputObject $process
            throw "Process timed out. Logs: $logs"
        }
        return $process.ExitCode
    } finally {
        $process.Dispose()
    }
}

$buildLog = Join-Path $logs 'build.log'
$environment = @{}
foreach ($name in @('ENGLISH_FOUNDATION_PLAYER', 'ENGLISH_FOUNDATION_STAGE', 'ENGLISH_FOUNDATION_RESULTS', 'ENGLISH_RECORDED_RUBRICS', 'BEE_BUILD_THREADS')) {
    $environment[$name] = [Environment]::GetEnvironmentVariable($name)
}
$lock = [IO.File]::Open((Join-Path $project 'Logs/phase-1-windows-acceptance.lock'), 'OpenOrCreate', 'ReadWrite', 'None')
try {
    $env:ENGLISH_RECORDED_RUBRICS = Join-Path $project 'tools/learning-review/recorded-idea-checks.json'
    $env:ENGLISH_FOUNDATION_PLAYER = $exe
    $env:BEE_BUILD_THREADS = '2'
    Write-Output "Building the isolated Windows acceptance player. Logs: $logs"
    try {
        $buildExit = Invoke-Hidden $editor @('-batchmode', '-projectPath', "`"$project`"", '-buildTarget', 'StandaloneWindows64',
            '-runTests', '-testPlatform', 'StandaloneWindows64', '-testFilter', 'FoundationFlowTests',
            '-doNotReportTestResultsBackToEditor', '-logFile', "`"$buildLog`"") 1500
    } finally {
        $settings = Join-Path $project 'ProjectSettings/ProjectSettings.asset'
        $yaml = [IO.File]::ReadAllText($settings)
        if ($yaml.Contains('productName: English Adventure World Phase 1 QA')) {
            [IO.File]::WriteAllText($settings, $yaml.Replace('productName: English Adventure World Phase 1 QA', 'productName: English Adventure World'))
        }
    }
    $buildReport = Get-Content -LiteralPath $buildLog -Raw
    # Unity can report no test callbacks when the Editor builds a player without launching it.
    $buildOnly = $buildExit -eq 3 -and $buildReport -match 'RunError\)\. No callbacks received\.'
    if (($buildExit -ne 0 -and !$buildOnly) -or $buildReport -notmatch 'Build Finished, Result: Success\.' -or
        !(Test-Path -LiteralPath $exe -PathType Leaf)) {
        throw "Unity did not finish building the test player (exit $buildExit). See $buildLog"
    }

    foreach ($stage in @('save', 'resume', 'completed')) {
        $env:ENGLISH_FOUNDATION_STAGE = $stage
        $env:ENGLISH_FOUNDATION_RESULTS = Join-Path $logs "$stage.xml"
        $playerLog = Join-Path $logs "$stage.log"
        $checksSpeech = $stage -eq 'save' -and $env:ENGLISH_SPEECH_QA_FIXTURES -and $env:ENGLISH_SPEECH_QA_ROOT
        $timeout = if ($checksSpeech) { 1100 } else { 420 }
        $playerExit = Invoke-Hidden $exe @('-batchmode', '-screen-fullscreen', '0', '-screen-width', '1152',
            '-screen-height', '648', '-logFile', "`"$playerLog`"") $timeout
        if (!(Test-Path -LiteralPath $env:ENGLISH_FOUNDATION_RESULTS -PathType Leaf)) {
            throw "The $stage player exited with code $playerExit without a test report. See $playerLog"
        }

        [xml]$report = Get-Content -LiteralPath $env:ENGLISH_FOUNDATION_RESULTS -Raw
        $tests = $report.SelectNodes('//test-case')
        $expected = if ($env:ENGLISH_STUDIO_QA_CONTENT) { 12 } else { 11 }
        if ($checksSpeech) { $expected += 1 }
        $passed = @($tests | Where-Object result -eq 'Passed')
        $failed = @($tests | Where-Object result -eq 'Failed')
        if ($playerExit -ne 0 -or $passed.Count -ne $expected -or $failed.Count -ne 0) {
            throw "Expected $expected passing tests in $($env:ENGLISH_FOUNDATION_RESULTS)."
        }
        Write-Output "$stage passed ($($passed.Count)/$expected)."
    }
    & (Join-Path $PSScriptRoot 'check-guardian-runs.ps1') -Folder $logs
} finally {
    foreach ($name in $environment.Keys) {
        [Environment]::SetEnvironmentVariable($name, $environment[$name])
    }
    $lock.Dispose()
}

Write-Output "Windows acceptance reports: $logs"
