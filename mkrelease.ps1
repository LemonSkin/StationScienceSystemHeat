# Builds the mod and packs it into release\StationScienceSystemHeat-<version>.zip
# The version comes from the DLL: set <Version> in the .csproj to change it.

$ErrorActionPreference = 'Stop'
$name = 'StationScienceSystemHeat'

dotnet build "$PSScriptRoot\$name\$name.csproj" -c Release --nologo
if ($LASTEXITCODE -ne 0) { throw 'build failed' }

$version = [Reflection.AssemblyName]::GetAssemblyName("$PSScriptRoot\$name.dll").Version.ToString(3)
$zip = "$PSScriptRoot\release\$name-$version.zip"
New-Item -ItemType Directory -Force -Path "$PSScriptRoot\release" | Out-Null
if (Test-Path -LiteralPath $zip) { Remove-Item -LiteralPath $zip }

# Compress-Archive can write backslashes in entry names, which breaks unzip on Linux and Mac
Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
$archive = [IO.Compression.ZipFile]::Open($zip, 'Create')
try {
	foreach ($file in "$name.dll", "$name.cfg", 'README.md', 'LICENSE') {
		[IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, "$PSScriptRoot\$file", "GameData/$name/$file") | Out-Null
	}
} finally {
	$archive.Dispose()
}
Write-Host "generated $zip"
