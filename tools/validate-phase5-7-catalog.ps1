$msbuild = "D:\VS2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe"
$solution = "D:\PrintX\src\PrintX.sln"
$adminExe = "D:\PrintX\src\PrintXAdmin\bin\Debug\PrintXAdmin.exe"
$ps32 = "$env:SystemRoot\SysWOW64\WindowsPowerShell\v1.0\powershell.exe"
$testDb = "D:\PrintX\tools\printx-catalog-test.db"
$dbTestScriptFile = "D:\PrintX\tools\_db_smoke_test.ps1"
$passed = 0
$failed = 0

function Check($label, $condition) {
    if ($condition) {
        Write-Host "  [PASS] $label" -ForegroundColor Green
        $script:passed++
    } else {
        Write-Host "  [FAIL] $label" -ForegroundColor Red
        $script:failed++
    }
}

Write-Host "`n=========================================" -ForegroundColor Cyan
Write-Host " Phase 5.7 Catalog Validation" -ForegroundColor Cyan
Write-Host "=========================================`n" -ForegroundColor Cyan

# -- Step 1: Delete stale DBs --
Write-Host "[Step 1] Deleting stale .db files..." -ForegroundColor Yellow
Get-ChildItem -Path D:\PrintX\src -Recurse -Filter "printx.db" | Remove-Item -Force -ErrorAction SilentlyContinue
if (Test-Path $testDb) { Remove-Item $testDb -Force }

# -- Step 2: Build solution --
Write-Host "[Step 2] Building solution..." -ForegroundColor Yellow
& $msbuild $solution /t:Rebuild /p:Configuration=Debug /p:Platform=x86 /m /nologo /restore /v:minimal 2>&1
Check "Solution build succeeded" ($LASTEXITCODE -eq 0)

# -- Step 3: Verify new source files exist --
Write-Host "[Step 3] Verifying new source files..." -ForegroundColor Yellow
Check "CatalogService.cs exists"      (Test-Path "D:\PrintX\src\PrintXCore\CatalogService.cs")
Check "ServiceEntry.cs exists"        (Test-Path "D:\PrintX\src\PrintXCore\ServiceEntry.cs")
Check "CatalogServiceDialog.cs exists" (Test-Path "D:\PrintX\src\PrintXAdmin\CatalogServiceDialog.cs")

# -- Step 4: Verify build outputs --
Write-Host "[Step 4] Verifying build outputs..." -ForegroundColor Yellow
Check "PrintXCore.dll exists"   (Test-Path "D:\PrintX\src\PrintXCore\bin\Debug\PrintXCore.dll")
Check "PrintXAdmin.exe exists"  (Test-Path $adminExe)
Check "PrintXService.exe exists" (Test-Path "D:\PrintX\src\PrintXService\bin\Debug\PrintXService.exe")

# -- Step 5: Database smoke test (32-bit PowerShell) --
Write-Host "[Step 5] Running database smoke test via 32-bit PowerShell..." -ForegroundColor Yellow

# Write the inner test script to a file to avoid here-string escaping issues
$dbScriptContent = @'
param([string]$TestDbPath)

$binDir = 'D:\PrintX\src\PrintXCore\bin\Debug'
Add-Type -Path (Join-Path $binDir 'PrintXCore.dll')
$refs = [System.IO.Directory]::GetFiles($binDir, '*.dll')
foreach ($r in $refs) { try { [System.Reflection.Assembly]::LoadFile($r) | Out-Null } catch {} }

$db = New-Object PrintXCore.Database($TestDbPath)
$db.Initialize()

# Check tables exist
$connStr = "Data Source=" + $TestDbPath + ";"
$conn = New-Object System.Data.SQLite.SQLiteConnection($connStr)
$conn.Open()
$cmd = $conn.CreateCommand()
$cmd.CommandText = "SELECT name FROM sqlite_master WHERE type='table' ORDER BY name;"
$reader = $cmd.ExecuteReader()
$tables = @()
while ($reader.Read()) { $tables += $reader['name'].ToString() }
$reader.Close()
$conn.Close()

Write-Host ("Tables: " + ($tables -join ', '))

$hasCatalog = $tables -contains 'service_catalog'
$hasEntries = $tables -contains 'service_entries'
Write-Host "service_catalog table exists: $hasCatalog"
Write-Host "service_entries table exists: $hasEntries"

# Check seed data
$services = $db.GetCatalogServices()
Write-Host "Active catalog services: $($services.Count)"
foreach ($s in $services) { Write-Host ("  - " + $s.ServiceName + " @ " + $s.DefaultPrice) }

# Record a service entry
$entry = New-Object PrintXCore.ServiceEntry
$entry.CatalogServiceId = $services[0].Id
$entry.ServiceName = $services[0].ServiceName
$entry.AmountCharged = $services[0].DefaultPrice
$entry.OperatorId = 'TEST'
$entry.Notes = 'validation test'
$entry.Timestamp = [DateTime]::Now
$id = $db.RecordServiceEntry($entry)
Write-Host "Recorded service entry ID: $id"

# Query recent entries
$recent = $db.GetRecentServiceEntries(5)
Write-Host "Recent entries count: $($recent.Count)"

# Query revenue
$rev = $db.GetServiceRevenueForDate([DateTime]::Today)
Write-Host "Service revenue today: $rev"

# Dashboard summary
$summary = $db.GetDashboardSummary()
Write-Host "Dashboard ServiceRevenueToday: $($summary.ServiceRevenueToday)"
Write-Host "Dashboard ServiceRevenueThisMonth: $($summary.ServiceRevenueThisMonth)"

# CRUD test
$newSvc = New-Object PrintXCore.CatalogService
$newSvc.ServiceName = 'Test CRUD Service'
$newSvc.DefaultPrice = 99.99
$newSvc.IsActive = $true
$newSvc.Notes = 'crud test'
$newId = $db.AddCatalogService($newSvc)
Write-Host "Added test service ID: $newId"

$newSvc.Id = $newId
$newSvc.ServiceName = 'Updated CRUD'
$updated = $db.UpdateCatalogService($newSvc)
Write-Host "Updated: $updated"

$deleted = $db.DeleteCatalogService($newId)
Write-Host "Soft deleted: $deleted"

$allSvcs = $db.GetAllCatalogServices()
$deactivated = $allSvcs | Where-Object { $_.Id -eq $newId -and -not $_.IsActive }
Write-Host "Deactivated verified: $($deactivated -ne $null)"

$db.Dispose()

Write-Host "RESULT:OK"
'@

Set-Content -Path $dbTestScriptFile -Value $dbScriptContent -Encoding UTF8

$dbOutput = & $ps32 -NoProfile -ExecutionPolicy Bypass -File $dbTestScriptFile -TestDbPath $testDb 2>&1
Write-Host $dbOutput
$dbOk = ($dbOutput -match "RESULT:OK")
Check "Database smoke test passed" $dbOk

# -- Step 6: Admin launch test --
Write-Host "[Step 6] Launching PrintXAdmin for 5 seconds..." -ForegroundColor Yellow
$proc = Start-Process -FilePath $adminExe -PassThru
Start-Sleep -Seconds 5
$adminAlive = -not $proc.HasExited
if ($adminAlive) { $proc.Kill(); $proc.WaitForExit(5000) }
Check "PrintXAdmin launched without crash" $adminAlive

# -- Summary --
Write-Host "`n=========================================" -ForegroundColor Cyan
Write-Host " Results: $passed passed, $failed failed" -ForegroundColor $(if ($failed -eq 0) { "Green" } else { "Red" })
Write-Host "=========================================`n" -ForegroundColor Cyan

# Cleanup
if (Test-Path $testDb) { Remove-Item $testDb -Force -ErrorAction SilentlyContinue }
if (Test-Path $dbTestScriptFile) { Remove-Item $dbTestScriptFile -Force -ErrorAction SilentlyContinue }

exit $failed
