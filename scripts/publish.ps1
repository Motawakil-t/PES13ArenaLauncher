[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'
$ProjectRoot = Split-Path -Parent $PSScriptRoot
$Project = Join-Path $ProjectRoot 'src\PES13Arena.Launcher\PES13Arena.Launcher.csproj'
$Output = Join-Path $ProjectRoot 'artifacts\portable'

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw '.NET SDK and Windows Desktop build tools are required.'
}
if ($env:OS -ne 'Windows_NT') {
    throw 'Build the WPF application on Windows. This script does not create a Windows EXE on Linux.'
}

Write-Host 'Building the .NET Framework 4.8 WPF application...' -ForegroundColor Cyan
dotnet build $Project -c $Configuration
if ($LASTEXITCODE -ne 0) { throw 'dotnet build failed.' }

$BuildOutput = Join-Path $ProjectRoot "src\PES13Arena.Launcher\bin\$Configuration\net48"
if (-not (Test-Path $BuildOutput)) { throw "Build output not found: $BuildOutput" }
if (Test-Path $Output) { Remove-Item $Output -Recurse -Force }
New-Item -ItemType Directory -Path $Output -Force | Out-Null
Get-ChildItem $BuildOutput -File | Where-Object { $_.Extension -ne '.pdb' } | Copy-Item -Destination $Output -Force

$Exe = Join-Path $Output 'PES13Arena.Launcher.exe'
if (-not (Test-Path $Exe)) { throw "Expected executable not found: $Exe" }
Write-Host "Portable folder created: $Output" -ForegroundColor Green
Write-Host 'Requires the Windows .NET Framework 4.8 runtime. No SmartScreen settings are changed.' -ForegroundColor Yellow
