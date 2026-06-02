$ErrorActionPreference = "Stop"

$msbuild = "D:\VS2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe"
$solution = "D:\PrintX\src\PrintX.sln"
$adminOutput = "D:\PrintX\src\PrintXAdmin\bin\Debug"
$adminExe = Join-Path $adminOutput "PrintXAdmin.exe"
$coreDll = Join-Path $adminOutput "PrintXCore.dll"

& $msbuild $solution /t:Build /p:Configuration=Debug /p:Platform=x86 /m /nologo
if ($LASTEXITCODE -ne 0) {
    throw "Solution build failed."
}

$exeExists = Test-Path $adminExe
$coreExists = Test-Path $coreDll

$launchSuccess = $false
$processId = $null

if ($exeExists -and $coreExists) {
    $process = Start-Process -FilePath $adminExe -PassThru
    $processId = $process.Id
    Start-Sleep -Seconds 3
    $launchSuccess = -not $process.HasExited
    if ($launchSuccess) {
        Stop-Process -Id $process.Id -Force
    }
}

[pscustomobject]@{
    build_success = $true
    printex_admin_exists = $exeExists
    printex_core_present = $coreExists
    launch_success = $launchSuccess
    process_id = $processId
}
