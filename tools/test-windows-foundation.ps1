param(
    [Parameter(Mandatory = $true)]
    [string]$EditorPath
)

$ErrorActionPreference = 'Stop'
$editor = (Resolve-Path -LiteralPath $EditorPath).Path
$project = Split-Path -Parent $PSScriptRoot
$run = Get-Date -Format 'yyyyMMdd-HHmmss-fff'
$logs = Join-Path $project "Logs/phase-1-windows-acceptance-$run"
$output = Join-Path $project "Builds/WindowsQA/$run"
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
foreach ($name in @('ENGLISH_FOUNDATION_PLAYER', 'ENGLISH_FOUNDATION_STAGE', 'ENGLISH_FOUNDATION_RESULTS', 'BEE_BUILD_THREADS')) {
    $environment[$name] = [Environment]::GetEnvironmentVariable($name)
}
$lock = [IO.File]::Open((Join-Path $project 'Logs/phase-1-windows-acceptance.lock'), 'OpenOrCreate', 'ReadWrite', 'None')
try {
    $env:ENGLISH_FOUNDATION_PLAYER = $exe
    $env:BEE_BUILD_THREADS = '2'
    Write-Output "Building the isolated Windows acceptance player. Logs: $logs"
    $buildExit = Invoke-Hidden $editor @('-batchmode', '-projectPath', "`"$project`"", '-buildTarget', 'StandaloneWindows64',
        '-runTests', '-testPlatform', 'StandaloneWindows64', '-testFilter', 'FoundationFlowTests',
        '-doNotReportTestResultsBackToEditor', '-logFile', "`"$buildLog`"") 600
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
        $playerExit = Invoke-Hidden $exe @('-batchmode', '-screen-fullscreen', '0', '-screen-width', '1152',
            '-screen-height', '648', '-logFile', "`"$playerLog`"") 90
        if (!(Test-Path -LiteralPath $env:ENGLISH_FOUNDATION_RESULTS -PathType Leaf)) {
            throw "The $stage player exited with code $playerExit without a test report. See $playerLog"
        }

        [xml]$report = Get-Content -LiteralPath $env:ENGLISH_FOUNDATION_RESULTS -Raw
        $tests = $report.SelectNodes('//test-case')
        if ($playerExit -ne 0 -or $tests.Count -ne 3 -or @($tests | Where-Object result -ne 'Passed').Count -ne 0) {
            throw "Expected three passing tests in $($env:ENGLISH_FOUNDATION_RESULTS)."
        }
        Write-Output "$stage passed ($($tests.Count)/$($tests.Count))."
    }
} finally {
    foreach ($name in $environment.Keys) {
        [Environment]::SetEnvironmentVariable($name, $environment[$name])
    }
    $lock.Dispose()
}

Write-Output "Windows acceptance reports: $logs"
