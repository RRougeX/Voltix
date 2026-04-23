param(
    [string]$Runtime = "win-x64"
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$publishRoot = Join-Path $root "release"
$publishDir = Join-Path $publishRoot "Voltix-$Runtime"
$zipPath = Join-Path $publishRoot "Voltix-$Runtime.zip"

New-Item -ItemType Directory -Force -Path $publishRoot | Out-Null

if (Test-Path -LiteralPath $publishDir) {
    Remove-Item -LiteralPath $publishDir -Recurse -Force
}

if (Test-Path -LiteralPath $zipPath) {
    Remove-Item -LiteralPath $zipPath -Force
}

dotnet publish (Join-Path $root "Voltix.csproj") `
    -c Release `
    -r $Runtime `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:DebugType=None `
    -p:DebugSymbols=false `
    -o $publishDir

Compress-Archive -Path (Join-Path $publishDir "*") -DestinationPath $zipPath

Write-Host "Published Voltix to: $publishDir"
Write-Host "Created GitHub release zip: $zipPath"
