# MotoMinder

Cross-platform motorcycle maintenance scheduler built with **.NET MAUI 9**. No brand loyalty required — pick your bike, and MotoMinder loads its factory service schedule and warns you when oil, chain, brakes, valves, and coolant are due.

## Screenshots

| Garage dashboard | Bike detail |
| --- | --- |
| ![Garage](Garage.png) | ![Bike detail](DetailWithMV.png) |

| Add a vehicle | Health assessment |
| --- | --- |
| ![Add vehicle](AddVehicle.png) | ![Assessment](Assessment.png) |

| Log a service | Attach owner's manual |
| --- | --- |
| ![Log service](LogService.png) | ![Attach manual](AttachManual.png) |

| With motorcycle photo | About |
| --- | --- |
| ![With motorcycle view](WithMV.png) | ![About](About.png) |

## What's inside

- **Garage dashboard** — all your bikes with overdue / due-soon counters
- **Bike detail** — real-time schedule based on odometer and last service
- **Log service** — record what was done, when, at what km, and by whom
- **Owner's manual attachment** — pin a PDF/image manual per bike
- **Local SQLite** — everything lives on the device, nothing uploaded
- **Catalog** — curated intervals for popular Honda, Yamaha, Kawasaki, Suzuki, KTM, BMW, Ducati, Royal Enfield, Triumph, Aprilia, and Harley-Davidson models, with sane generic defaults for anything else
- **Custom SVG icon set** — every glyph in the UI is hand-drawn (no emojis)

## Zero-admin toolchain

Everything is under `%USERPROFILE%` — you do not need admin rights on this machine.

| Tool | Location |
| --- | --- |
| .NET 9 SDK | `%USERPROFILE%\.dotnet-local\` |
| MAUI workload | installed to the same SDK |
| JDK 21 | `%USERPROFILE%\.jdk\jdk-21.0.7+6` |
| Android SDK | `%USERPROFILE%\.android-sdk` |
| NuGet cache | `%USERPROFILE%\.nuget\packages` |

`build-env.ps1` in the repo root wires all of that into your PowerShell session.

## Quick start (helper scripts)

Three PowerShell wrappers sit in the repo root. Each one dot-sources `build-env.ps1` for you, so nothing global on the machine ever gets touched.

### `run-windows.ps1` — build & launch the Windows app

```powershell
.\run-windows.ps1                       # Debug build, then launch
.\run-windows.ps1 -Configuration Release
.\run-windows.ps1 -BuildOnly            # compile only
.\run-windows.ps1 -NoBuild              # relaunch the last-built .exe
```

### `run-android.ps1` — build, deploy & launch on a device / emulator

```powershell
.\run-android.ps1                       # first attached device, Debug
.\run-android.ps1 -List                 # show attached adb devices
.\run-android.ps1 -Device emulator-5554 # target a specific serial
.\run-android.ps1 -Configuration Release
.\run-android.ps1 -BuildOnly            # APK only, don't install
.\run-android.ps1 -InstallOnly          # install but don't launch
```

Requires USB debugging enabled on the phone (or a running emulator). The script fails fast with a clear message if `adb` can't see anything.

### `run-store.ps1` — build a Microsoft Store MSIX

```powershell
.\run-store.ps1                         # x64, version 1.0.0.0
.\run-store.ps1 -Rid win-arm64          # ARM64 package
.\run-store.ps1 -Version 1.0.1.0        # explicit 4-part Store version
.\run-store.ps1 -OpenOutput             # open the AppPackages folder when done
```

Produces an **unsigned** `.msix` under `MotoMinder\bin\Release\<tfm>\<rid>\AppPackages\` — Partner Center re-signs it on upload, so it must stay unsigned.

## Manual build (no helper scripts)

If you prefer raw `dotnet` commands, load the environment first:

```powershell
. .\build-env.ps1
```

That single dot-source sets `DOTNET_ROOT`, `JAVA_HOME`, `ANDROID_HOME`, `NUGET_PACKAGES`, and puts the local `dotnet.exe` first on `PATH`.

### Windows (unpackaged .exe)

```powershell
dotnet build MotoMinder\MotoMinder.csproj -f net9.0-windows10.0.19041.0 -c Debug
```

### Android APK

```powershell
dotnet build MotoMinder\MotoMinder.csproj -f net9.0-android -c Debug
```

### Run on Windows

```powershell
dotnet build MotoMinder\MotoMinder.csproj -f net9.0-windows10.0.19041.0 -c Debug -t:Run
```

### Run on connected Android device

Enable USB debugging on the device, then:

```powershell
& "$env:ANDROID_HOME\platform-tools\adb.exe" devices
dotnet build MotoMinder\MotoMinder.csproj -f net9.0-android -c Debug -t:Run
```

## Release / packaging (no admin)

### Windows self-contained folder

```powershell
dotnet publish MotoMinder\MotoMinder.csproj `
  -f net9.0-windows10.0.19041.0 `
  -c Release `
  -p:WindowsPackageType=None `
  -o .\publish\windows
```

Output goes to `.\publish\windows\MotoMinder.exe` — copy the folder to any Windows 10 1809+ machine, no installer needed.

### Microsoft Store submission

Use `run-store.ps1` (see [Quick start](#quick-start-helper-scripts) above). Upload the produced `.msix` to Partner Center → **Product → MotoMinder → Packages**. Repeat with `-Rid win-arm64` for ARM64 coverage.

### Signed Android APK

Create a keystore in your user profile (one-time):

```powershell
& "$env:JAVA_HOME\bin\keytool" -genkeypair -v `
  -keystore "$env:USERPROFILE\.android\motominder.keystore" `
  -alias motominder -keyalg RSA -keysize 2048 -validity 10000
```

Then publish:

```powershell
dotnet publish MotoMinder\MotoMinder.csproj `
  -f net9.0-android `
  -c Release `
  -p:AndroidPackageFormat=apk `
  -p:AndroidKeyStore=true `
  -p:AndroidSigningKeyStore="$env:USERPROFILE\.android\motominder.keystore" `
  -p:AndroidSigningKeyAlias=motominder `
  -p:AndroidSigningKeyPass=<yourPassword> `
  -p:AndroidSigningStorePass=<yourPassword> `
  -o .\publish\android
```

Sign-in prompts write to your `.android` directory — still zero admin.

## Project layout

```
.
├─ build-env.ps1          local %USERPROFILE% toolchain loader
├─ run-windows.ps1        build & launch Windows app
├─ run-android.ps1        build, deploy & launch Android app
├─ run-store.ps1          build unsigned MSIX for Partner Center
├─ global.json            pinned .NET SDK
├─ NuGet.config           NuGet feeds + local package cache
└─ MotoMinder/
   ├─ Converters/         IValueConverter implementations for XAML
   ├─ Models/             POCOs (Motorcycle, ServiceLog, MaintenanceRule, ScheduleItem, enums)
   ├─ Services/           MotoMinderDatabase, ScheduleService, MaintenanceCatalog
   ├─ ViewModels/         CommunityToolkit MVVM view models
   ├─ Views/              XAML pages (Garage, BikeDetail, AddBike, LogService, About)
   ├─ Resources/
   │  ├─ AppIcon/         custom appicon.svg + appiconfg.svg (foreground)
   │  ├─ Splash/          custom splash.svg with wordmark
   │  ├─ Images/          custom mm_*.svg icon set (16 glyphs)
   │  ├─ Fonts/           OpenSans regular + semibold
   │  └─ Styles/          Colors.xaml + Styles.xaml (MotoMinder theme)
   ├─ Platforms/          iOS / Android / MacCatalyst / Windows entry points
   ├─ AppShell.xaml       Tab navigation + route registration
   └─ MauiProgram.cs      DI wiring
```

## Data & disclaimers

Service intervals are curated from typical OEM manuals for popular markets and are meant as **guidance**. Always double-check with your bike's official owner's manual for the definitive intervals — regional variants, model-year revisions, and dealer bulletins can override anything shipped here.

## Roadmap ideas

- Push / local notifications when a service is overdue
- CSV export of service history
- Photo attachments per service log
- Metric ↔ imperial unit toggle
- Cloud backup (opt-in)
