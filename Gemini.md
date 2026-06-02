# Gemini

## Role Of This File

This file stores architectural recommendations and external AI-assisted planning that influenced the new PrintX rebuild.

## Adopted Direction

The adopted direction is to migrate the final product to:

- C#
- .NET Framework 4.8
- Windows Service
- WinForms
- SQLite
- Named pipes
- Inno Setup

## Why This Direction Was Chosen

- stronger Windows 7 support
- fewer packaging issues than Python + PyInstaller
- better background-service model for print monitoring
- clearer separation of service and UI
- better installer experience
- easier long-term maintainability for a Windows business application

## Hardened Architecture Summary

- `PrintXCore`
  - shared data models, config, billing, and SQLite access
- `PrintXService`
  - background monitoring, printer event detection, billing, DB writes, IPC server
- `PrintXAdmin`
  - desktop dashboard, logs, services, reports, settings, IPC client

## Print Detection Notes

Recommended strategy:

- WMI print job watcher as the main event source
- native spooler fallback for difficult printer drivers
- layered color detection strategy
- manual UI correction for ambiguous jobs

## WMI Behavior Notes

- `Win32_PrintJob` is usable as the first detection layer and can be watched through `__InstanceCreationEvent`
- `Color` is highly driver-dependent and cannot be trusted as the only billing signal
- `HostPrintQueue` may be present, but `Name` must still be treated as a fallback source for printer identity
- missing WMI fields should not stop the service; they should produce safe defaults plus `NeedsReview = true`
- a successful WMI startup validation does not guarantee that every printer driver will populate all fields consistently

## Environment Reality Note

The architectural direction is clear, but this local machine does not currently expose the normal `.NET Framework 4.8` Developer Pack reference-assembly installation. A temporary `FrameworkPathOverride` workaround is now in use so the scaffolded solution can compile locally.

## Practical x86 Validation Note

Because the solution is intentionally targeted to `x86`, local validation that loads SQLite-native assemblies should be executed from a 32-bit host process. On this machine, 32-bit PowerShell was used successfully for the Phase 3 database smoke test.

## Service Foundation Note

For development, it is useful to validate the Windows Service foundation through a console-mode entry path before installing the service into SCM. The service should set its working directory explicitly, initialize quickly in `OnStart()`, move long-running work to a background thread, and use cooperative cancellation in `OnStop()`.

## Windows 7 Notes

Windows 7 deployment requires a controlled prerequisite path:

- Windows 7 SP1
- servicing stack prerequisites
- SHA-2 support updates
- .NET Framework 4.8 offline runtime

## Important Caution

Even with the new stack, black-and-white vs color detection must still be validated on real printers. That remains a hardware/driver-dependent area.

## WinForms Notes

- WinForms remains a good fit for the admin console in this architecture because the UI can stay lightweight while the service owns monitoring and writes
- database reads should stay off the UI thread and marshal results back with `BeginInvoke`
- `TabPage.Enter` is a practical place to lazily load secondary screens such as Print Log, Services, Reports, Settings, and Catalog
- the Catalog tab uses dynamically generated `Button` controls inside a `FlowLayoutPanel` for quick billing; each button carries its `CatalogService` as `.Tag` and shows a Yes/No confirmation dialog before recording
- direct SQLite writes from the UI were accepted as temporary Phase 5 debt for settings save and service entry recording; Phase 6 removed this debt by migrating all write paths to named-pipe commands routed to the service
- the dashboard now has 7 KPI columns (Jobs Today, Pages Today, Revenue Today, Jobs This Month, Revenue This Month, Service Rev Today, Service Rev Month)
- `NamedPipeServerStream` provides robust exception-safe IPC, but requires strict loop disposal to avoid "All pipe instances are busy" exceptions
- JSON serialization for the IPC contract uses `System.Web.Extensions.JavaScriptSerializer` because it is built into .NET Framework 4.8 and avoids adding a Newtonsoft.Json dependency

## Installer Architecture Notes

- the installer is built with Inno Setup 6, which produces a single self-extracting EXE
- the installer bundles the .NET Framework 4.8 offline installer (~121 MB) for fully offline deployment
- .NET 4.8 presence is detected via the `HKLM\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full\Release` registry value (>= 528040)
- the .NET installer is only extracted to `{tmp}` if the registry check fails, keeping install fast when .NET is already present
- `PrintXService` is registered as a Windows Service using `sc.exe create` with `start= auto` for automatic startup
- the service is stopped and deleted before file replacement during reinstall/upgrade via `CurStepChanged(ssInstall)`
- `UninstallRun` entries use `RunOnceId` to prevent duplicate execution during uninstall
- the `data\` and `logs\` folders are created by the installer but NOT deleted during uninstall, preserving billing history
- a post-uninstall message box informs the operator that data files have been kept
- `MinVersion=6.1sp1` enforces Windows 7 SP1 as the minimum supported OS
- `DefaultDirName={commonpf32}\PrintX` forces installation into the 32-bit Program Files directory on all architectures
- the installer compiles to approximately 124 MB due to the bundled .NET prerequisite

## Windows 7 Prerequisite Chain Notes

- Windows 7 SP1 requires specific Windows Updates before .NET Framework 4.8 can be installed
- the required update chain in order: KB3020369 (servicing stack) → KB3125574 (convenience rollup) → KB4474419 (SHA-2 support) → KB4490628 (servicing stack for SHA-2)
- these updates cannot be bundled in the installer because they require reboots between each one
- if .NET 4.8 installation fails, the installer shows a clear message listing the required KBs
- a `WINDOWS7-PREREQS.txt` reference file is installed alongside the application for offline reference
- on Windows 10 and later, .NET 4.8 is typically already present and the prerequisite step is skipped entirely

## Named Pipe Security Notes

- when PrintXService runs as SYSTEM and creates a named pipe, the default ACL blocks normal-user processes from connecting
- `PipeServer.cs` must use the extended `NamedPipeServerStream` constructor with explicit `PipeSecurity` granting `PipeAccessRights.ReadWrite` to `BuiltinUsersSid`
- without this, PrintXAdmin (running as `asInvoker`) gets `UnauthorizedAccessException` ("Access to the path is denied")
- `PipeClient.cs` must catch `UnauthorizedAccessException` specifically to provide a clear user-facing error message

## Deployed Path Resolution Notes

- `Database.GetDefaultDatabasePath()` is the single source of truth for the database path: `AppDomain.CurrentDomain.BaseDirectory + "data\printx.db"`
- PrintXAdmin must NEVER call `database.Initialize()` — only PrintXService (running as SYSTEM) has write access to `C:\Program Files (x86)\PrintX\data\`
- all tab refresh methods must check `File.Exists(_databasePath)` before opening a connection — the DB may not exist if the service hasn't started yet
- `PrintXAdmin` startup must be non-blocking: status bar messages instead of error dialogs when the DB is missing or the service is not responding
