# validate-phase6-ipc.ps1 - Integration Validation for PrintX Phase 6

$ErrorActionPreference = 'Stop'

function Write-Step {
    param([string]$Message)
    Write-Host ""
    Write-Host ">>> $Message" -ForegroundColor Cyan
}

function Assert-Pass {
    param([string]$Check)
    Write-Host "[PASS] $Check" -ForegroundColor Green
}

function Assert-Fail {
    param([string]$Check)
    Write-Host "[FAIL] $Check" -ForegroundColor Red
    exit 1
}

$srcDir = "D:\PrintX\src"
$dbPath = "$srcDir\PrintXService\bin\Debug\data\printx.db"

Write-Step "1. Cleaning up stale processes and DBs"
Get-Process -Name PrintXService, PrintXAdmin -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 1
Remove-Item $dbPath -ErrorAction SilentlyContinue
Remove-Item "$srcDir\PrintXService\bin\Debug\logs\printx-service.log" -ErrorAction SilentlyContinue

Write-Step "2. Building Solution Debug|x86"
$msbuild = "D:\VS2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe"
& $msbuild $srcDir\PrintX.sln /t:Build /p:Configuration=Debug /p:Platform=x86 /nologo /v:minimal
if ($LASTEXITCODE -ne 0) { Assert-Fail "Build failed"; exit 1 }
Assert-Pass "Solution built successfully"

Write-Step "3. Starting PrintXService"
$serviceProc = Start-Process -FilePath "$srcDir\PrintXService\bin\Debug\PrintXService.exe" -ArgumentList "--console","--duration-seconds","40" -WindowStyle Hidden -PassThru
Start-Sleep -Seconds 5
if ($serviceProc.HasExited) { Assert-Fail "Service exited immediately"; exit 1 }
Assert-Pass "Service started"

Write-Step "4. Testing Pipe Client (PrintXAdmin)"
# We'll use 32-bit PowerShell to call the IPC via PrintXAdmin's PipeClient
$ps32 = "C:\Windows\SysWOW64\WindowsPowerShell\v1.0\powershell.exe"

$script = @"
`$ErrorActionPreference = 'Stop'
Add-Type -Path '$srcDir\PrintXCore\bin\Debug\PrintXCore.dll'
`$bytes = [System.IO.File]::ReadAllBytes('$srcDir\PrintXAdmin\bin\Debug\PrintXAdmin.exe')
[System.Reflection.Assembly]::Load(`$bytes) | Out-Null

`$client = New-Object PrintXAdmin.PipeClient

Write-Host "Sending PING..."
`$resp = `$client.Ping()
if (!`$resp.Success) { throw `"PING failed: `$(`$resp.Message)`" }

Write-Host "Sending SAVE_SETTINGS..."
`$settings = New-Object PrintXCore.Settings
`$settings.Id = 1
`$settings.ShopName = 'IPC Test Shop'
`$settings.BwPricePerPage = 1.5
`$settings.ColorPricePerPage = 5.0
`$resp = `$client.SaveSettings(`$settings)
if (!`$resp.Success) { throw `"SAVE_SETTINGS failed: `$(`$resp.Message)`" }

Write-Host "Sending ADD_CATALOG_SERVICE..."
`$cat = New-Object PrintXCore.CatalogService
`$cat.ServiceName = 'IPC Test Scan'
`$cat.DefaultPrice = 10.0
`$cat.IsActive = `$true
`$resp = `$client.AddCatalogService(`$cat)
if (!`$resp.Success) { throw `"ADD_CATALOG_SERVICE failed: `$(`$resp.Message)`" }

Write-Host "Sending RECORD_SERVICE_ENTRY..."
`$entry = New-Object PrintXCore.ServiceEntry
`$entry.CatalogServiceId = 1
`$entry.ServiceName = 'IPC Test Scan'
`$entry.AmountCharged = 10.0
`$entry.OperatorId = 'ADMIN'
`$entry.Notes = 'test'
`$entry.Timestamp = [DateTime]::Now
`$resp = `$client.RecordServiceEntry(`$entry)
if (!`$resp.Success) { throw `"RECORD_SERVICE_ENTRY failed: `$(`$resp.Message)`" }

Write-Host "IPC Tests Passed"
"@

& $ps32 -NoProfile -Command $script
if ($LASTEXITCODE -ne 0) {
    Assert-Fail "IPC Client tests failed"
} else {
    Assert-Pass "IPC Client tests passed"
}

Write-Step "5. Verifying DB Persistence via SQLite"
$verifyScript = @"
Add-Type -Path '$srcDir\PrintXCore\bin\Debug\System.Data.SQLite.dll'
`$connString = 'Data Source=$dbPath;Version=3;'
`$conn = New-Object System.Data.SQLite.SQLiteConnection(`$connString)
`$conn.Open()

`$cmd1 = New-Object System.Data.SQLite.SQLiteCommand('SELECT shop_name FROM settings WHERE id = 1', `$conn)
`$shopName = `$cmd1.ExecuteScalar()
if (`$shopName -ne 'IPC Test Shop') { throw 'Settings not persisted' }

`$cmd2 = New-Object System.Data.SQLite.SQLiteCommand('SELECT service_name FROM service_catalog WHERE service_name = ''IPC Test Scan''', `$conn)
`$catName = `$cmd2.ExecuteScalar()
if (`$catName -ne 'IPC Test Scan') { throw 'Catalog not persisted' }

`$cmd3 = New-Object System.Data.SQLite.SQLiteCommand('SELECT service_name FROM service_entries WHERE service_name = ''IPC Test Scan''', `$conn)
`$entryName = `$cmd3.ExecuteScalar()
if (`$entryName -ne 'IPC Test Scan') { throw 'Entry not persisted' }

`$conn.Close()
Write-Host "DB Check Passed"
"@

$tempVerify = "$env:TEMP\verify_db.ps1"
Set-Content -Path $tempVerify -Value $verifyScript
& $ps32 -NoProfile -ExecutionPolicy Bypass -File $tempVerify
if ($LASTEXITCODE -ne 0) {
    Assert-Fail "DB verification failed"
} else {
    Assert-Pass "DB verification passed"
}
Remove-Item $tempVerify -ErrorAction SilentlyContinue

Write-Step "6. Launching PrintXAdmin Smoke Test"
Start-Process -FilePath "$srcDir\PrintXAdmin\bin\Debug\PrintXAdmin.exe"
Start-Sleep -Seconds 3
Get-Process -Name PrintXAdmin -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Assert-Pass "PrintXAdmin launched successfully"

Write-Step "Validation Complete"
Write-Host "==========================="
Write-Host "PHASE 6 VALIDATION: PASSED" -ForegroundColor Green
Write-Host "==========================="
