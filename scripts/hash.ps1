[CmdletBinding()]
param(
    [string]$File = (Join-Path (Split-Path -Parent $PSScriptRoot) 'artifacts\portable\PES13Arena.Launcher.exe')
)

$ErrorActionPreference = 'Stop'
if (-not (Test-Path $File -PathType Leaf)) { throw "File not found: $File" }
$Hash = Get-FileHash -Path $File -Algorithm SHA256
$Line = "$($Hash.Hash.ToLowerInvariant())  $([IO.Path]::GetFileName($File))"
$HashFile = Join-Path (Split-Path -Parent $File) 'SHA256SUMS.txt'
Set-Content -Path $HashFile -Value $Line -Encoding utf8
Write-Host $Line -ForegroundColor Green
Write-Host "Saved: $HashFile"
