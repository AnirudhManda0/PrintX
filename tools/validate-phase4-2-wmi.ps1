$ErrorActionPreference = "Stop"

$msbuild = "D:\VS2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe"
$serviceProject = "D:\PrintX\src\PrintXService\PrintXService.csproj"
$outputDirectory = "D:\PrintX\src\PrintXService\bin\Debug"
$serviceExe = Join-Path $outputDirectory "PrintXService.exe"
$databasePath = Join-Path $outputDirectory "data\printx.db"
$logPath = Join-Path $outputDirectory "logs\printx-service.log"
$powerShell32 = "C:\Windows\SysWOW64\WindowsPowerShell\v1.0\powershell.exe"

if (Test-Path $databasePath) {
    Remove-Item $databasePath -Force
}

if (Test-Path $logPath) {
    Remove-Item $logPath -Force
}

& $msbuild $serviceProject /t:Build /p:Configuration=Debug /p:Platform=x86 /nologo
if ($LASTEXITCODE -ne 0) {
    throw "PrintXService build failed."
}

& $serviceExe --console --duration-seconds 15
if ($LASTEXITCODE -ne 0) {
    throw "PrintXService console validation run failed."
}

$validationScript = @"
[Environment]::CurrentDirectory = '$outputDirectory'

`$databaseExists = [System.IO.File]::Exists('$databasePath')
`$logExists = [System.IO.File]::Exists('$logPath')
`$watcherStarted = `$false
`$rows = 0
`$needsReview = `$false

if (`$logExists) {
    `$watcherStarted = Select-String -Path '$logPath' -Pattern 'WMI watcher started' -SimpleMatch -Quiet
}

if (`$databaseExists) {
    Add-Type -Path '$(Join-Path $outputDirectory "PrintXCore.dll")'
    `$database = New-Object PrintXCore.Database('$databasePath')
    `$database.Initialize()
    `$items = `$database.ListPrintJobs()
    `$rows = `$items.Count
    `$needsReview = (`$items | Where-Object { `$_.NeedsReview } | Select-Object -First 1) -ne `$null
}

[pscustomobject]@{
    database_exists = `$databaseExists
    log_exists = `$logExists
    wmi_watcher_started = `$watcherStarted
    rows_in_database = `$rows
    any_needs_review_rows = `$needsReview
}
"@

& $powerShell32 -NoProfile -ExecutionPolicy Bypass -Command $validationScript
if ($LASTEXITCODE -ne 0) {
    throw "Phase 4.2 validation query failed."
}
