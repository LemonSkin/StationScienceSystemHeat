# Builds the mod and installs it in KSP, using the KSPDIR set in the .csproj

$ErrorActionPreference = 'Stop'
$name = 'StationScienceSystemHeat'
$csproj = "$PSScriptRoot\$name\$name.csproj"

# a running game locks the DLL
if (Get-Process -Name 'KSP_x64' -ErrorAction SilentlyContinue) { throw 'KSP is running, close it first' }

$kspDir = ([xml](Get-Content -Raw -LiteralPath $csproj)).SelectSingleNode('//KSPDIR').InnerText
if (-not (Test-Path -LiteralPath "$kspDir\GameData")) { throw "$kspDir\GameData not found" }

dotnet build $csproj -c Release --nologo
if ($LASTEXITCODE -ne 0) { throw 'build failed' }

$dest = "$kspDir\GameData\$name"
New-Item -ItemType Directory -Force -Path $dest | Out-Null
Copy-Item -LiteralPath "$PSScriptRoot\$name.dll", "$PSScriptRoot\$name.cfg" -Destination $dest -Force
Write-Host "installed in $dest"
