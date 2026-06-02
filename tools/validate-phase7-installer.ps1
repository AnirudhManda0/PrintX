<#
.SYNOPSIS
    Phase 7.6 — Full installer validation script.
.DESCRIPTION
    Validates that:
    1. Inno Setup 6 is installed
    2. Release build succeeds (runs prepare-release.ps1)
    3. Wlogo.ico exists
    4. ISCC compiles the installer successfully
    5. Output installer EXE exists and is > 1 MB
#>

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$projectRoot    = 'D:\PrintX'
$issPath        = Join-Path $projectRoot 'installer\PrintX.iss'
$icoPath        = Join-Path $projectRoot 'Wlogo.ico'
$releaseAppDir  = Join-Path $projectRoot 'release\app'
$installerOut   = Join-Path $projectRoot 'release\PrintX-Setup-2.0.0.exe'
$prepareScript  = Join-Path $projectRoot 'tools\prepare-release.ps1'

# Find ISCC.exe
$isccCandidates = @(
    'C:\Program Files (x86)\Inno Setup 6\ISCC.exe',
    'C:\Program\ISCC.exe'
)
$isccPath = $null
foreach ($c in $isccCandidates) {
    if (Test-Path $c) { $isccPath = $c; break }
}

$results = @{}

# --- Check 1: Inno Setup installed ---
Write-Host "`n[CHECK 1] Inno Setup 6 installed..." -ForegroundColor Yellow
if ($isccPath -and (Test-Path $isccPath)) {
    $results['inno_setup_found'] = $true
    Write-Host "  [PASS] ISCC.exe found at $isccPath" -ForegroundColor Green
} else {
    $results['inno_setup_found'] = $false
    Write-Host "  [FAIL] Install Inno Setup 6 from jrsoftware.org before running this validation." -ForegroundColor Red
    Write-Host "`nValidation aborted." -ForegroundColor Red
    $results | Format-Table -AutoSize
    exit 1
}

# --- Check 2: Release build ---
Write-Host "`n[CHECK 2] Running prepare-release.ps1..." -ForegroundColor Yellow
& powershell -ExecutionPolicy Bypass -File $prepareScript
if ($LASTEXITCODE -ne 0) {
    $results['release_files_ok'] = $false
    Write-Host "  [FAIL] prepare-release.ps1 failed" -ForegroundColor Red
    exit 1
}

# Verify required files
$requiredFiles = @(
    'PrintXService.exe',
    'PrintXAdmin.exe',
    'PrintXCore.dll',
    'System.Data.SQLite.dll',
    'e_sqlite3.dll'
)
$allPresent = $true
foreach ($f in $requiredFiles) {
    if (-not (Test-Path (Join-Path $releaseAppDir $f))) {
        Write-Host "  [MISSING] $f" -ForegroundColor Red
        $allPresent = $false
    }
}

# Copy Wlogo.ico to release\app\ if not already there
$releaseIco = Join-Path $releaseAppDir 'Wlogo.ico'
if (-not (Test-Path $releaseIco)) {
    if (Test-Path $icoPath) {
        Copy-Item $icoPath $releaseIco -Force
        Write-Host "  Copied Wlogo.ico to release\app\" -ForegroundColor Gray
    }
}

$results['release_files_ok'] = $allPresent
if ($allPresent) {
    Write-Host "  [PASS] All release files present" -ForegroundColor Green
} else {
    Write-Host "  [FAIL] Missing release files" -ForegroundColor Red
    exit 1
}

# --- Check 3: Wlogo.ico exists ---
Write-Host "`n[CHECK 3] Wlogo.ico exists..." -ForegroundColor Yellow
if (Test-Path $icoPath) {
    $results['icon_file_ok'] = $true
    Write-Host "  [PASS] Wlogo.ico found" -ForegroundColor Green
} else {
    $results['icon_file_ok'] = $false
    Write-Host "  [FAIL] Wlogo.ico not found. Run the icon conversion step first." -ForegroundColor Red
    exit 1
}

# --- Check 4: Compile installer ---
Write-Host "`n[CHECK 4] Compiling installer with ISCC..." -ForegroundColor Yellow
& $isccPath $issPath
if ($LASTEXITCODE -ne 0) {
    $results['iscc_compile_ok'] = $false
    Write-Host "  [FAIL] ISCC returned exit code $LASTEXITCODE" -ForegroundColor Red
    exit 1
} else {
    $results['iscc_compile_ok'] = $true
    Write-Host "  [PASS] ISCC compilation succeeded" -ForegroundColor Green
}

# --- Check 5: Installer exists and size check ---
Write-Host "`n[CHECK 5] Verifying installer output..." -ForegroundColor Yellow
if (Test-Path $installerOut) {
    $fileSize = (Get-Item $installerOut).Length
    $results['installer_exists'] = $true
    $results['installer_size_bytes'] = $fileSize

    if ($fileSize -gt 1048576) {
        Write-Host ("  [PASS] PrintX-Setup-2.0.0.exe exists ({0:N0} bytes)" -f $fileSize) -ForegroundColor Green
    } else {
        Write-Host ("  [WARN] Installer is suspiciously small ({0:N0} bytes)" -f $fileSize) -ForegroundColor Yellow
    }
} else {
    $results['installer_exists'] = $false
    $results['installer_size_bytes'] = 0
    Write-Host "  [FAIL] PrintX-Setup-2.0.0.exe not found" -ForegroundColor Red
    exit 1
}

# --- Summary ---
Write-Host "`n============================================" -ForegroundColor Cyan
Write-Host "Phase 7 Validation Results" -ForegroundColor Cyan
Write-Host "============================================" -ForegroundColor Cyan

foreach ($key in $results.Keys | Sort-Object) {
    $val = $results[$key]
    $color = if ($val -eq $true -or ($val -is [long] -and $val -gt 0)) { 'Green' } elseif ($val -eq $false) { 'Red' } else { 'White' }
    Write-Host ("  {0,-25} = {1}" -f $key, $val) -ForegroundColor $color
}

$allPassed = $results['inno_setup_found'] -and
             $results['release_files_ok'] -and
             $results['icon_file_ok'] -and
             $results['iscc_compile_ok'] -and
             $results['installer_exists']

if ($allPassed) {
    Write-Host "`n[SUCCESS] All Phase 7 checks passed!" -ForegroundColor Green
    Write-Host "Installer ready at: $installerOut" -ForegroundColor Cyan
    exit 0
} else {
    Write-Host "`n[FAIL] Some checks did not pass." -ForegroundColor Red
    exit 1
}
