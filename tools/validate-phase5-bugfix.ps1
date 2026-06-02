$ErrorActionPreference = "Stop"

$msbuild = "D:\VS2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe"
$solution = "D:\PrintX\src\PrintX.sln"
$serviceOutput = "D:\PrintX\src\PrintXService\bin\Debug"
$serviceExe = Join-Path $serviceOutput "PrintXService.exe"
$sqliteDll = Join-Path $serviceOutput "System.Data.SQLite.dll"
$serviceDbPath = Join-Path $serviceOutput "data\printx.db"
$adminOutput = "D:\PrintX\src\PrintXAdmin\bin\Debug"
$adminExe = Join-Path $adminOutput "PrintXAdmin.exe"
$ps32 = "C:\Windows\SysWOW64\WindowsPowerShell\v1.0\powershell.exe"

# -------------------------------------------------------
# Step 1: Delete all stale .db files
# -------------------------------------------------------
Write-Host "Step 1: Deleting stale .db files..."
$dbFiles = Get-ChildItem -Path "D:\PrintX\src", "D:\PrintX\tools" -Recurse -Filter "*.db" -Force -ErrorAction SilentlyContinue
foreach ($f in $dbFiles) {
    Remove-Item -Path $f.FullName -Force
    Write-Host "  Deleted: $($f.FullName)"
}
if ($dbFiles.Count -eq 0) {
    Write-Host "  No stale .db files found."
}

# -------------------------------------------------------
# Step 2: Build the full solution
# -------------------------------------------------------
Write-Host "Step 2: Building solution..."
& $msbuild $solution /t:Build /p:Configuration=Debug /p:Platform=x86 /m /nologo /restore
if ($LASTEXITCODE -ne 0) {
    throw "Solution build failed."
}
Write-Host "  Build succeeded."

# -------------------------------------------------------
# Step 3: Run service with --inject-test-job from 32-bit PS
# -------------------------------------------------------
Write-Host "Step 3: Running service with --inject-test-job (32-bit PowerShell)..."
$serviceRunScript = @"
try {
    `$proc = Start-Process -FilePath '$serviceExe' -ArgumentList '--console','--duration-seconds','10','--inject-test-job' -PassThru -NoNewWindow -Wait
    exit `$proc.ExitCode
} catch {
    Write-Error `$_.Exception.Message
    exit 1
}
"@
$tempScript = Join-Path $env:TEMP "printx-validate-service-run.ps1"
Set-Content -Path $tempScript -Value $serviceRunScript -Encoding UTF8
& $ps32 -NoProfile -ExecutionPolicy Bypass -File $tempScript
$serviceExitCode = $LASTEXITCODE
Write-Host "  Service exit code: $serviceExitCode"

# -------------------------------------------------------
# Step 4: Query database from 32-bit PowerShell
# -------------------------------------------------------
Write-Host "Step 4: Querying database..."
$queryScript = @"
try {
    Add-Type -Path '$sqliteDll'
    `$conn = New-Object System.Data.SQLite.SQLiteConnection("Data Source=$serviceDbPath;")
    `$conn.Open()

    # Count total rows
    `$cmd = `$conn.CreateCommand()
    `$cmd.CommandText = 'SELECT COUNT(*) FROM print_jobs'
    `$totalRows = [int]`$cmd.ExecuteScalar()

    # Find injected job
    `$cmd2 = `$conn.CreateCommand()
    `$cmd2.CommandText = "SELECT id, pages, total_cost, needs_review, detection_layer FROM print_jobs WHERE printer_name = 'TEST-VIRTUAL-PRINTER' LIMIT 1"
    `$reader = `$cmd2.ExecuteReader()

    `$found = `$false
    `$pages = 0
    `$cost = 0.0
    `$needsReview = -1
    `$detectionLayer = -1

    if (`$reader.Read()) {
        `$found = `$true
        `$pages = [int]`$reader['pages']
        `$cost = [double]`$reader['total_cost']
        `$needsReview = [int]`$reader['needs_review']
        `$detectionLayer = [int]`$reader['detection_layer']
    }
    `$reader.Close()
    `$conn.Close()

    # Output as structured text
    Write-Output "total_rows=`$totalRows"
    Write-Output "found=`$found"
    Write-Output "pages=`$pages"
    Write-Output "cost=`$cost"
    Write-Output "needs_review=`$needsReview"
    Write-Output "detection_layer=`$detectionLayer"
} catch {
    Write-Error `$_.Exception.Message
    exit 1
}
"@
$tempQueryScript = Join-Path $env:TEMP "printx-validate-query.ps1"
Set-Content -Path $tempQueryScript -Value $queryScript -Encoding UTF8
$queryOutput = & $ps32 -NoProfile -ExecutionPolicy Bypass -File $tempQueryScript
Write-Host "  Query output:"
$queryOutput | ForEach-Object { Write-Host "    $_" }

# Parse query output
$queryData = @{}
foreach ($line in $queryOutput) {
    if ($line -match '^(\w+)=(.*)$') {
        $queryData[$matches[1]] = $matches[2]
    }
}

$databaseExists = Test-Path $serviceDbPath
$totalRows = [int]($queryData["total_rows"])
$injectedJobFound = $queryData["found"] -eq "True"
$injectedJobPages = [int]($queryData["pages"])
$injectedJobCost = [double]($queryData["cost"])
$needsReviewValue = [int]($queryData["needs_review"])
$detectionLayerValue = [int]($queryData["detection_layer"])

# -------------------------------------------------------
# Step 5-8: Launch PrintXAdmin and verify no crash
# -------------------------------------------------------
Write-Host "Step 5: Launching PrintXAdmin..."
$adminProcess = Start-Process -FilePath $adminExe -PassThru
Start-Sleep -Seconds 3
$adminAlive = -not $adminProcess.HasExited
Write-Host "  PrintXAdmin alive after 3 seconds: $adminAlive"
if ($adminAlive) {
    Stop-Process -Id $adminProcess.Id -Force
}

# -------------------------------------------------------
# Step 9: Output structured result
# -------------------------------------------------------
Write-Host ""
Write-Host "===== VALIDATION RESULTS ====="

$result = [pscustomobject]@{
    build_success          = $true
    service_exit_code      = $serviceExitCode
    database_exists        = $databaseExists
    rows_in_database       = $totalRows
    injected_job_found     = $injectedJobFound
    injected_job_pages     = $injectedJobPages
    injected_job_cost      = $injectedJobCost
    injected_job_cost_ok   = ($injectedJobCost -gt 0)
    needs_review_recorded  = $needsReviewValue
    detection_layer_recorded = $detectionLayerValue
    detection_layer_valid  = ($detectionLayerValue -ge 1 -and $detectionLayerValue -le 3)
    admin_launch_success   = $adminAlive
}

$result | Format-List

# Final pass/fail
$allPassed = $result.build_success -and
    ($result.service_exit_code -eq 0) -and
    $result.database_exists -and
    ($result.rows_in_database -ge 1) -and
    $result.injected_job_found -and
    ($result.injected_job_pages -eq 3) -and
    $result.injected_job_cost_ok -and
    $result.detection_layer_valid -and
    $result.admin_launch_success

if ($allPassed) {
    Write-Host "ALL CHECKS PASSED" -ForegroundColor Green
} else {
    Write-Host "SOME CHECKS FAILED" -ForegroundColor Red
}
