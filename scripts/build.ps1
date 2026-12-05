[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release'
)

$ErrorActionPreference = 'Stop'
$ProjectRoot = Split-Path -Parent $PSScriptRoot
$Solution = Join-Path $ProjectRoot 'PES13Arena.sln'

if ($env:OS -ne 'Windows_NT') {
    throw 'Build the WPF application on Windows. This script does not compile a Windows EXE on Linux.'
}
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'The .NET SDK and .NET Framework 4.8 targeting pack are required. Install Visual Studio 2022 with .NET Desktop Development, then run this script again.'
}

Write-Host 'Restoring PES13 Arena Launcher...' -ForegroundColor Cyan
dotnet restore $Solution
if ($LASTEXITCODE -ne 0) { throw 'dotnet restore failed.' }

Write-Host "Building $Configuration..." -ForegroundColor Cyan
dotnet build $Solution -c $Configuration --no-restore
if ($LASTEXITCODE -ne 0) { throw 'dotnet build failed.' }

Write-Host 'Build completed.' -ForegroundColor Green
