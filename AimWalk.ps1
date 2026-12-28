param([switch]$Disable)
$ErrorActionPreference='Stop'
try {
    $proc=Get-Process -Name DP -ErrorAction Stop | Select-Object -First 1
    $exe=$proc.MainModule.FileName
    $hash=(Get-FileHash -LiteralPath $exe -Algorithm SHA256).Hash
    if($hash -ne 'DDDB03DF288A7B3D1E8C326D31ED0266AD86703B4B6BDBD8E12D6658B1B9305F'){
        throw "DP.exe version differs from the analyzed executable. No changes applied. SHA256: $hash"
    }
    Add-Type -Path (Join-Path $PSScriptRoot 'AimWalkInstaller.cs')
    $result=[AimWalkInstaller]::Run($proc.Id,$proc.MainModule.BaseAddress.ToInt64(),$proc.MainWindowHandle.ToInt64(),(Join-Path $PSScriptRoot 'AimWalkHook.bin'),$Disable.IsPresent)
    Write-Host $result -ForegroundColor Green
} catch { Write-Host $_ -ForegroundColor Red }
