# MotoMinder - Local build environment
# Dot-source this before building:  . .\build-env.ps1
# Everything points to %USERPROFILE% so admin access is never required.

$ErrorActionPreference = "Stop"

$env:DOTNET_ROOT       = Join-Path $env:USERPROFILE ".dotnet-local"
$env:DOTNET_CLI_HOME   = Join-Path $env:USERPROFILE ".dotnet"
$env:NUGET_PACKAGES    = Join-Path $env:USERPROFILE ".nuget\packages"
$env:JAVA_HOME         = Join-Path $env:USERPROFILE ".jdk\jdk-21.0.7+6"
$env:ANDROID_HOME      = Join-Path $env:USERPROFILE ".android-sdk"
$env:ANDROID_SDK_ROOT  = $env:ANDROID_HOME

# Disable telemetry + first-run splash noise on user profile
$env:DOTNET_CLI_TELEMETRY_OPTOUT     = "1"
$env:DOTNET_NOLOGO                   = "1"
$env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = "1"

# Put the local dotnet + JDK on PATH for this session (front of PATH wins)
$prepend = @(
    $env:DOTNET_ROOT
    (Join-Path $env:JAVA_HOME "bin")
    (Join-Path $env:ANDROID_HOME "platform-tools")
    (Join-Path $env:ANDROID_HOME "cmdline-tools\latest\bin")
) -join ";"
$env:PATH = "$prepend;$env:PATH"

Write-Host "MotoMinder build env ready:" -ForegroundColor Cyan
Write-Host ("  DOTNET_ROOT   = " + $env:DOTNET_ROOT)
Write-Host ("  JAVA_HOME     = " + $env:JAVA_HOME)
Write-Host ("  ANDROID_HOME  = " + $env:ANDROID_HOME)
Write-Host ("  NUGET_PACKAGES= " + $env:NUGET_PACKAGES)
Write-Host ("  dotnet        = " + (Get-Command dotnet).Source)
