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

& $serviceExe --console --duration-seconds 7
if ($LASTEXITCODE -ne 0) {
    throw "PrintXService console validation run failed."
}

$validationScript = @"
[Environment]::CurrentDirectory = '$outputDirectory'
Add-Type -Path '$(Join-Path $outputDirectory "PrintXCore.dll")'

`$database = New-Object PrintXCore.Database('$databasePath')
`$database.Initialize()
`$items = `$database.ListPrintJobs()
`$match = `$items | Where-Object { `$_.SourceJobKey -like 'service-foundation-*' } | Sort-Object Id -Descending | Select-Object -First 1

if (-not `$match) {
    throw 'No service-foundation print job was found.'
}

[pscustomobject]@{
    database_exists = [System.IO.File]::Exists('$databasePath')
    log_exists = [System.IO.File]::Exists('$logPath')
    rows_returned = `$items.Count
    dummy_id = `$match.Id
    dummy_printer = `$match.PrinterName
    dummy_pages = `$match.Pages
    dummy_cost = [string]`$match.TotalCost
}
"@

$result = & $powerShell32 -NoProfile -ExecutionPolicy Bypass -Command $validationScript
if ($LASTEXITCODE -ne 0) {
    throw "SQLite validation query failed."
}

$logTail = Get-Content $logPath | Select-Object -Last 6

Write-Host "Validation result:"
$result
Write-Host ""
Write-Host "Recent log lines:"
$logTail
