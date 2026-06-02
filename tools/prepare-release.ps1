<#
.SYNOPSIS
    Builds PrintX Release|x86 and collects output files into D:\PrintX\release\app\
.DESCRIPTION
    Phase 7.1 — Release build and output preparation.
    1. Kills running PrintXAdmin and PrintXService
    2. Deletes and recreates D:\PrintX\release\app\
    3. Builds Release|x86 via MSBuild
    4. Copies all required files
    5. Creates empty data\ and logs\ subfolders
    6. Reports results and confirms all files exist
    7. Fails clearly if any required file is missing
#>

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$projectRoot   = 'D:\PrintX'
$solutionPath  = Join-Path $projectRoot 'src\PrintX.sln'
$releaseAppDir = Join-Path $projectRoot 'release\app'
$serviceBinDir = Join-Path $projectRoot 'src\PrintXService\bin\Release'
$adminBinDir   = Join-Path $projectRoot 'src\PrintXAdmin\bin\Release'

# --- Locate MSBuild ---
$msbuildPaths = @(
    "D:\VS2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe",
    "${env:ProgramFiles(x86)}\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe",
    "${env:ProgramFiles}\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe",
    "${env:ProgramFiles(x86)}\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe",
    "${env:ProgramFiles}\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe",
    "${env:ProgramFiles(x86)}\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe",
    "${env:ProgramFiles(x86)}\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe"
)

$msbuild = $null
foreach ($p in $msbuildPaths) {
    if (Test-Path $p) {
        $msbuild = $p
        break
    }
}
if (-not $msbuild) {
    Write-Host "[FAIL] MSBuild not found. Install Visual Studio Build Tools 2022." -ForegroundColor Red
    exit 1
}
Write-Host "[INFO] MSBuild located at: $msbuild" -ForegroundColor Cyan

# --- Step 1: Kill running processes ---
Write-Host "`n[STEP 1] Killing running PrintXAdmin and PrintXService processes..." -ForegroundColor Yellow
foreach ($procName in @('PrintXAdmin', 'PrintXService')) {
    $procs = Get-Process -Name $procName -ErrorAction SilentlyContinue
    if ($procs) {
        try {
            $procs | Stop-Process -Force -ErrorAction Stop
            Write-Host "  Killed $procName" -ForegroundColor Gray
        } catch {
            Write-Host "  Could not stop $procName (may require admin privileges)" -ForegroundColor Yellow
        }
    } else {
        Write-Host "  $procName not running" -ForegroundColor Gray
    }
}

# --- Step 2: Delete and recreate release\app\ ---
Write-Host "`n[STEP 2] Recreating $releaseAppDir..." -ForegroundColor Yellow
if (Test-Path $releaseAppDir) {
    Remove-Item -Path $releaseAppDir -Recurse -Force
}
New-Item -Path $releaseAppDir -ItemType Directory -Force | Out-Null
Write-Host "  Created $releaseAppDir" -ForegroundColor Gray

# --- Step 3: Build Release|x86 ---
Write-Host "`n[STEP 3] Building Release|x86..." -ForegroundColor Yellow

# Restore NuGet packages first
$nugetConfigDir = Join-Path $projectRoot 'src'
Push-Location $nugetConfigDir
try {
    & $msbuild $solutionPath /t:Restore /p:Configuration=Release /p:Platform=x86 /nologo /v:minimal
    if ($LASTEXITCODE -ne 0) {
        Write-Host "[FAIL] NuGet restore failed with exit code $LASTEXITCODE" -ForegroundColor Red
        exit 1
    }
} finally {
    Pop-Location
}

& $msbuild $solutionPath /t:Rebuild /p:Configuration=Release /p:Platform=x86 /nologo /v:minimal
if ($LASTEXITCODE -ne 0) {
    Write-Host "[FAIL] Build failed with exit code $LASTEXITCODE" -ForegroundColor Red
    exit 1
}
Write-Host "  Build succeeded" -ForegroundColor Green

# --- Step 4: Copy required files ---
Write-Host "`n[STEP 4] Copying files to $releaseAppDir..." -ForegroundColor Yellow

$requiredFiles = @(
    @{ Source = (Join-Path $serviceBinDir 'PrintXService.exe'); Name = 'PrintXService.exe' },
    @{ Source = (Join-Path $adminBinDir   'PrintXAdmin.exe');   Name = 'PrintXAdmin.exe'   },
    @{ Source = (Join-Path $serviceBinDir 'PrintXCore.dll');    Name = 'PrintXCore.dll'    },
    @{ Source = (Join-Path $serviceBinDir 'System.Data.SQLite.dll'); Name = 'System.Data.SQLite.dll' }
)

# Find e_sqlite3.dll — it may be in a subdirectory
$eSqliteCandidates = @(
    (Join-Path $serviceBinDir 'e_sqlite3.dll'),
    (Join-Path $serviceBinDir 'x86\e_sqlite3.dll'),
    (Join-Path $adminBinDir 'e_sqlite3.dll'),
    (Join-Path $adminBinDir 'x86\e_sqlite3.dll')
)

$eSqliteSource = $null
foreach ($candidate in $eSqliteCandidates) {
    if (Test-Path $candidate) {
        $eSqliteSource = $candidate
        break
    }
}

if (-not $eSqliteSource) {
    # Search recursively
    $found = Get-ChildItem -Path $serviceBinDir -Recurse -Filter 'e_sqlite3.dll' -ErrorAction SilentlyContinue | Select-Object -First 1
    if (-not $found) {
        $found = Get-ChildItem -Path $adminBinDir -Recurse -Filter 'e_sqlite3.dll' -ErrorAction SilentlyContinue | Select-Object -First 1
    }
    if ($found) {
        $eSqliteSource = $found.FullName
    }
}

if ($eSqliteSource) {
    $requiredFiles += @{ Source = $eSqliteSource; Name = 'e_sqlite3.dll' }
} else {
    Write-Host "[WARN] e_sqlite3.dll not found in build output. Will check after copy." -ForegroundColor Yellow
}

$allPresent = $true
foreach ($file in $requiredFiles) {
    if (Test-Path $file.Source) {
        Copy-Item -Path $file.Source -Destination (Join-Path $releaseAppDir $file.Name) -Force
        $size = (Get-Item (Join-Path $releaseAppDir $file.Name)).Length
        Write-Host ("  Copied {0} ({1:N0} bytes)" -f $file.Name, $size) -ForegroundColor Gray
    } else {
        Write-Host ("  [MISSING] {0} not found at {1}" -f $file.Name, $file.Source) -ForegroundColor Red
        $allPresent = $false
    }
}

# --- Step 5: Create empty data\ and logs\ subfolders ---
Write-Host "`n[STEP 5] Creating data\ and logs\ subfolders..." -ForegroundColor Yellow
New-Item -Path (Join-Path $releaseAppDir 'data')  -ItemType Directory -Force | Out-Null
New-Item -Path (Join-Path $releaseAppDir 'logs')  -ItemType Directory -Force | Out-Null
Write-Host "  Created data\" -ForegroundColor Gray
Write-Host "  Created logs\" -ForegroundColor Gray

# --- Step 6: Report ---
Write-Host "`n[STEP 6] Verifying all required files..." -ForegroundColor Yellow
$expectedFiles = @(
    'PrintXService.exe',
    'PrintXAdmin.exe',
    'PrintXCore.dll',
    'System.Data.SQLite.dll',
    'e_sqlite3.dll'
)

$missing = @()
foreach ($name in $expectedFiles) {
    $filePath = Join-Path $releaseAppDir $name
    if (Test-Path $filePath) {
        $size = (Get-Item $filePath).Length
        Write-Host ("  [OK] {0} ({1:N0} bytes)" -f $name, $size) -ForegroundColor Green
    } else {
        Write-Host ("  [MISSING] {0}" -f $name) -ForegroundColor Red
        $missing += $name
    }
}

if ($missing.Count -gt 0) {
    Write-Host "`n[FAIL] Missing files: $($missing -join ', ')" -ForegroundColor Red
    exit 1
}

Write-Host "`n[SUCCESS] All required files are present in $releaseAppDir" -ForegroundColor Green
Write-Host "Release preparation complete." -ForegroundColor Cyan
exit 0
