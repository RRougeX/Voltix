# Voltix

Voltix is a lightweight Windows 11 tray hardware monitor built with C# WinForms on .NET 8. It uses `LibreHardwareMonitorLib` to read CPU, GPU, voltage, fan, and power sensors every second.

Repository: <https://github.com/RRougeX/Voltix.git>

## Features

- System tray icon with left-click flyout
- Right-click tray menu with `Open Dashboard`, `Settings`, and `Exit`
- Settings window with startup and optional hover flyout
- Desktop shortcut creation from Settings
- Dark minimal popup panel
- Dashboard window for longer sensor lists
- CPU temperature summary and per-core readings when exposed by hardware
- GPU temperature, voltages, fan speeds, and power draw
- Administrator elevation through `app.manifest`
- 1-second refresh cadence with UI updates only when a panel is visible
- Includes full and letter-mark logo assets under `Assets/`

## Privacy and Safety

Voltix does not include any cloud sync, analytics, account system, or built-in telemetry.

- Hardware data is read locally on your PC.
- Settings are stored locally in `%AppData%\Voltix\settings.json`.
- The optional sensor debug export writes `voltix-sensors.txt` to your Desktop only when you choose that action.
- The app does not upload sensor data anywhere.
- The repository does not need API keys, tokens, passwords, or personal config files to build.

What this means for a public GitHub repo:

- The source code in this repo is safe to publish as long as you do not manually add local build output or personal files.
- `bin/`, `obj/`, `.vs/`, `.vscode/`, `release/`, `buildcheck/`, logs, and exported sensor dumps are ignored by `.gitignore`.

## Requirements

- Windows 11
- To use a GitHub release: download the release zip and run `Voltix.exe`
- To build from source: install Visual Studio 2022 with the `.NET desktop development` workload, or install the standalone .NET 8 SDK
- .NET 8 is only required for developers building from source

Download .NET 8 from Microsoft: <https://dotnet.microsoft.com/download/dotnet/8.0>

If Visual Studio says the target framework is missing, install the .NET 8 SDK, restart Visual Studio, then reopen `voltixApp.sln`.

## Run a Release Build

1. Download `Voltix-win-x64.zip` from GitHub Releases.
2. Extract the zip.
3. Run `Voltix.exe`.
4. Accept the Windows UAC prompt.
5. Look for the Voltix icon in the system tray.

The release build is self-contained, so users do not need to install .NET.

## Run in Visual Studio

1. Install Visual Studio 2022 with the `.NET desktop development` workload.
2. Install the .NET 8 SDK if Visual Studio does not already include it.
3. Open `voltixApp.sln` or `Voltix.csproj` in Visual Studio.
4. Restore NuGet packages when prompted.
5. Confirm `app.manifest` is included and requests administrator elevation.
6. Press `F5`. Windows will show a UAC prompt because hardware sensor access is best with elevated privileges.
7. Look for the Voltix icon in the Windows system tray.
8. Right-click the tray icon and open `Settings` to enable or disable launch at Windows sign-in.

## Run from the command line

The `dotnet` command requires the .NET 8 SDK.

```powershell
dotnet restore .\Voltix.csproj
dotnet build .\Voltix.csproj
dotnet run --project .\Voltix.csproj
```

## Before Your First Push

Recommended quick check before publishing the repo:

```powershell
git status --short
```

You should only see source files, assets, and docs you intentionally want in the repo. You should not see personal files, logs, `bin/`, `obj/`, `.vs/`, `release/`, or exported sensor dumps.

## Publish

For a GitHub release that does not require users to install .NET separately, run:

```powershell
powershell -ExecutionPolicy Bypass -File .\Publish-Release.ps1
```

This creates:

- `release\Voltix-win-x64\Voltix.exe`
- `release\Voltix-win-x64.zip`

Upload `release\Voltix-win-x64.zip` to GitHub Releases.

You can also run the underlying publish command manually:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

The release script embeds the app assets and publishes a single-file Windows executable.

## Known Limitations

- If sensor sections show `n/a`, the hardware, driver, or firmware may not expose that sensor through LibreHardwareMonitor.
- Running elevated is required for many motherboard, fan, voltage, and CPU temperature sensors.
- Some systems, especially certain Ryzen configurations, may expose a CPU temperature sensor that still reports `0` through LibreHardwareMonitor. In those cases Voltix shows that the CPU reading is unavailable rather than faking a value.

## Startup behavior

Voltix uses a Windows scheduled task named `Voltix` for startup because the app requests administrator privileges. The setting can be toggled from the tray menu with `Settings`.

## Windows Defender or SmartScreen

Local builds and unsigned GitHub release builds may trigger Windows Defender or SmartScreen warnings because Voltix is a new, unsigned app that requests administrator privileges for hardware sensor access. For public releases, code signing is the proper long-term fix. During development, run from source or use your own published build only if you trust the code.

## License

This repository includes a custom source-available license in [LICENSE](LICENSE).

That means people can view the code, but they do not automatically have permission to reuse, redistribute, or rebrand Voltix in other projects.
