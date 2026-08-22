# MotoMinder - Build a Microsoft Store MSIX for Partner Center submission.
#
# Usage:
#   .\run-store.ps1                       # x64, version 1.0.0.0
#   .\run-store.ps1 -Rid win10-arm64      # produce ARM64 package
#   .\run-store.ps1 -Version "1.0.1.0"    # explicit 4-part Store version
#
# Produces an unsigned .msix under MotoMinder\bin\Release\<tfm>\<rid>\AppPackages\
# Partner Center re-signs the uploaded package, so the build must stay unsigned.
#
# Uses the local %USERPROFILE% toolchain via build-env.ps1 - no admin required.

[CmdletBinding()]
param(
    [ValidateSet("win-x64", "win-arm64")]
    [string]$Rid = "win-x64",

    # Store requires a 4-part version where the last octet is 0 (Store reserves
    # the revision component). Increment the third octet for each submission.
    [ValidatePattern("^\d+\.\d+\.\d+\.0$")]
    [string]$Version = "1.0.0.0",

    [switch]$OpenOutput
)

$ErrorActionPreference = "Stop"

$scriptRoot   = Split-Path -Parent $MyInvocation.MyCommand.Definition
$envScript    = Join-Path $scriptRoot "build-env.ps1"
$projectPath  = Join-Path $scriptRoot "MotoMinder.csproj"
$targetFwk    = "net9.0-windows10.0.19041.0"

if (-not (Test-Path $envScript))   { throw "build-env.ps1 not found at $envScript" }
if (-not (Test-Path $projectPath)) { throw "MotoMinder.csproj not found at $projectPath" }

Write-Host "Loading local build environment..." -ForegroundColor Cyan
. $envScript

# Decompose the requested Store version into ApplicationDisplayVersion (3-part)
# and ApplicationVersion (4th octet - must be 0 for Store).
$parts = $Version.Split(".")
$displayVersion = "$($parts[0]).$($parts[1]).$($parts[2])"
$revision       = [int]$parts[3]

$outputDir = Join-Path $scriptRoot "bin\Release\$targetFwk\$Rid\AppPackages"
if (Test-Path $outputDir) {
    Write-Host "Cleaning previous AppPackages output..." -ForegroundColor DarkGray
    Remove-Item $outputDir -Recurse -Force -ErrorAction SilentlyContinue
}

Write-Host "" -ForegroundColor Cyan
Write-Host "Building MotoMinder Store package" -ForegroundColor Cyan
Write-Host "  Configuration : Release" -ForegroundColor DarkGray
Write-Host "  Target        : $targetFwk / $Rid" -ForegroundColor DarkGray
Write-Host "  Store version : $displayVersion.$revision" -ForegroundColor DarkGray
Write-Host "  Package name  : 54443Isko.MotoMinder" -ForegroundColor DarkGray
Write-Host "  Publisher     : CN=74E62785-E875-44EA-8AF9-9E08A0B637E7" -ForegroundColor DarkGray
Write-Host "" -ForegroundColor Cyan

$publishArgs = @(
    "publish", $projectPath,
    "-f", $targetFwk,
    "-c", "Release",
    "--self-contained", "true",
    "-p:TargetFrameworks=$targetFwk",
    "-p:RuntimeIdentifier=$Rid",
    "-p:WindowsPackageType=MSIX",
    "-p:GenerateAppxPackageOnBuild=true",
    "-p:AppxPackageSigningEnabled=false",
    "-p:AppxAutoIncrementPackageRevision=False",
    "-p:AppxSymbolPackageEnabled=true",
    "-p:AppxBundle=Never",
    "-p:UapAppxPackageBuildMode=SideloadOnly",
    "-p:ApplicationDisplayVersion=$displayVersion",
    "-p:ApplicationVersion=$revision",
    "-clp:ErrorsOnly;Summary"
)

& dotnet @publishArgs
if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish failed with exit code $LASTEXITCODE"
}

# Locate the produced .msix / .msixbundle / .appxupload
$artifacts = Get-ChildItem -Path (Join-Path $scriptRoot "bin\Release") `
                           -Recurse -ErrorAction SilentlyContinue `
                           -Include *.msix, *.msixbundle, *.msixupload, *.appxupload |
             Sort-Object LastWriteTime -Descending

if (-not $artifacts) {
    throw "Build succeeded but no MSIX artifact was produced. Check $outputDir."
}

Write-Host ""
Write-Host "Store package artifacts:" -ForegroundColor Green
$artifacts | Select-Object -First 5 | ForEach-Object {
    $sizeKb = [Math]::Round($_.Length / 1KB, 1)
    Write-Host "  $($_.FullName)  ($sizeKb KB)" -ForegroundColor Green
}

Write-Host ""
Write-Host "Next steps:" -ForegroundColor Cyan
Write-Host "  1. Open https://partner.microsoft.com/dashboard" -ForegroundColor DarkGray
Write-Host "  2. Product > MotoMinder > Packages" -ForegroundColor DarkGray
Write-Host "  3. Upload the .msix above (unsigned - Store re-signs on delivery)" -ForegroundColor DarkGray
Write-Host "  4. Repeat this script with -Rid win-arm64 for ARM64 coverage" -ForegroundColor DarkGray

if ($OpenOutput) {
    $target = ($artifacts | Select-Object -First 1).Directory.FullName
    Start-Process explorer.exe $target
}
