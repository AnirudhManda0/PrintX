# PLAN

## Project

- New clean project root: `D:\PrintX`
- Product target: `PrintX`
- Final stack target: `C# + .NET Framework 4.8 + Windows Service + WinForms + SQLite`
- Legacy operating system target: `Windows 7 SP1`
- Main operating system target: `Windows 10`

## Why We Are Starting Fresh

The earlier Python project became cluttered over time because it had to solve several hard problems at once:

- Windows 7 packaging compatibility
- Python runtime and PyInstaller instability
- print spooler page counting edge cases
- color vs black-and-white detection ambiguity
- repeated UI layout iterations
- mixed build outputs and release folders

This new workspace is meant to avoid that clutter and keep the migration structured from day one.

## Current Problems We Are Trying To Solve

### 1. Windows 7 runtime reliability

The Python-based EXE path is fragile on Windows 7 because runtime packaging can fail with DLL and compatibility issues.

### 2. Print detection reliability

The current Python spooler monitor works in many cases, but color vs black-and-white detection is still driver-dependent and not reliable enough for final shop billing.

### 3. Deployment simplicity

The final product must install as a proper Windows application with a real installer, background service, and no Python dependency on the shop machine.

### 4. Long-term maintainability

We need a cleaner architecture where UI, monitoring, business logic, and persistence are clearly separated.

### 5. Current local build environment reality

The current machine has MSBuild available through Visual Studio Build Tools 2022, but it does not have the .NET Framework 4.8 Developer Pack reference assemblies installed in the normal reference-assembly location. A local `FrameworkPathOverride` workaround is currently required for command-line builds to succeed.

## Architecture We Are Going To Follow

### Solution layout

- `PrintXCore`
  - shared business layer
  - billing logic
  - SQLite access layer
  - settings/config models
  - print job and service record models
- `PrintXService`
  - Windows background service
  - WMI print job watcher
  - spooler/native fallback logic
  - single database writer
  - named pipe server for IPC
- `PrintXAdmin`
  - WinForms operator UI
  - dashboard
  - print log
  - services
  - reports
  - settings
  - named pipe client for live updates

### Data flow

- service watches printer jobs
- service classifies and bills the job
- service writes to SQLite
- admin UI reads from SQLite
- admin UI sends write commands back to service through named pipes

### Why this architecture

- better Windows 7 compatibility
- native Windows deployment model
- no HTTP server needed for local same-machine flow
- cleaner SQLite write discipline
- stronger production reliability

## Technical Decisions

- Framework: `.NET Framework 4.8`
- Language: `C#`
- UI: `WinForms`
- Background runtime: `Windows Service`
- Database: `SQLite`
- IPC: `Named Pipes`
- Installer: `Inno Setup`
- Platform target initially: `x86`

## Migration Strategy

### Phase 1
- create clean workspace
- create planning and memory documents
- copy Python project as read-only source reference
- validate folder cleanliness and reference isolation

### Phase 2
- create Visual Studio solution
- scaffold `PrintXCore`, `PrintXService`, `PrintXAdmin`
- configure all projects for `.NET Framework 4.8`
- configure all projects for `x86`
- validate build success
- log the local framework reference workaround

### Phase 3
- create basic models in `PrintXCore`
- create `Database.cs`
- create simple schema for `print_jobs`, `service_records`, and `settings`
- implement `AddPrintJob()` and `ListPrintJobs()`
- create `BillingEngine.cs`
- validate file creation, table creation, insert, select, and simple billing

### Phase 4
- Phase 4.1 foundation
  - implement Windows Service lifecycle
  - add worker thread and cancellation-based shutdown
  - set service working directory explicitly
  - validate database access from the service thread
  - validate dummy print-job insert from the service thread
- Phase 4.2 detection
  - add WMI watcher
  - build safe color detection strategy with ambiguity handling
  - persist review metadata for ambiguous jobs
  - validate watcher startup and clean shutdown
- Phase 4.3 fallback
  - add spooler/native fallback where required
  - compare WMI behavior versus real-printer driver behavior
  - decide when fallback should be enabled per printer family

### Phase 5
- completed
  - shell and navigation
  - dashboard
  - print log
  - services
  - reports
  - settings
  - temporary direct settings save debt explicitly left for Phase 6
- Phase 5 bug fixes completed
  - fixed stale database files causing `shop_name` column error on PrintXAdmin launch
  - audited and confirmed all schema migration logic in `Database.cs` is correct
  - added `--inject-test-job` console argument to `PrintXService` for pipeline testing without real/virtual printers
  - exposed `ProcessDetectedJob()` as internal method on `PrintXWindowsService`
  - created `D:\PrintX\tools\validate-phase5-bugfix.ps1`
  - all validation checks passed
- Phase 5.7 — Billable Services Catalog completed
  - added `CatalogService.cs` and `ServiceEntry.cs` models to `PrintXCore`
  - added `service_catalog` and `service_entries` tables with seed data (5 default Indian cyber cafe services)
  - added 8 CRUD/query methods to `Database.cs`
  - added `CatalogServiceDialog.cs` (Add/Edit dialog) to `PrintXAdmin`
  - added Catalog tab to `MainForm` with Quick Billing buttons, Manage Services grid, and Recent Entries grid
  - expanded dashboard KPIs from 5 to 7 columns (added Service Revenue Today and Service Revenue Month)
  - updated `DashboardSummary.cs` and `GetDashboardSummary()` for service revenue
  - created `D:\PrintX\tools\validate-phase5-7-catalog.ps1`
  - all 9 validation checks passed

- Phase 6 — Named-Pipe IPC completed
  - added `PipeCommand`, `PipeResponse`, `PipeCommandTypes`, `IPCSerializer` to `PrintXCore`
  - added `PipeServer` to `PrintXService`
  - added `PipeClient` to `PrintXAdmin`
  - replaced direct UI write operations (settings, service entries, catalog CRUD) with service commands
  - validated end-to-end pipe resilience and SQLite persistence

### Phase 7
- completed
  - Phase 7.1 — release build and output preparation
    - created `tools/prepare-release.ps1` automation script
    - build Release|x86, collect output to `release/app/`
  - Phase 7.2 — application icon from printx_image.png (replaced Wlogo.png)
    - created `tools/MakeIcon/MakeIcon.cs` converter
    - generated `Wlogo.ico` (16, 32, 48, 256) from printx_image.png
    - embedded icon in both EXEs via `<ApplicationIcon>`
    - updated AssemblyInfo.cs for version 2.0.0.0
  - Phase 7.3 — application properties and version info
    - updated `app.manifest` with supportedOS GUIDs (Win7–Win11)
    - added runtime icon loading to MainForm.cs
  - Phase 7.4 — Inno Setup installer script
    - created `installer/PrintX.iss`
    - service registration, shortcuts, data persistence
  - Phase 7.5 — Windows 7 prerequisite handling
    - bundled .NET 4.8 offline installer
    - registry-based .NET detection
    - Windows 7 KB prerequisite reference document
  - Phase 7.6 — full installer validation
    - created `tools/validate-phase7-installer.ps1`
    - all 6 checks passed
    - installer output: `release/PrintX-Setup-2.0.0.exe` (~124 MB)

### Phase 8
- package release outputs
- test on Windows 10
- test on Windows 7 SP1 environment
- test with real printers

## Build Workaround Note

A `Directory.Build.props` file exists under `D:\PrintX\src` to set `FrameworkPathOverride` to the local .NET 4.x runtime assembly path. This is a local build workaround only. The preferred final state is to install the proper .NET Framework 4.8 Developer Pack / Targeting Pack so the workaround can be removed later.

## Reference Isolation Rule

The `migration-reference` folder is strictly read-only reference material.

- it must never be executed
- it must never be imported into the new runtime
- it must never become part of the new build graph

## DTDR Rule

Before moving to the next phase, documentation must be updated first. No implementation step is considered complete until DTDR records are written.

## Immediate Next Step

Phase 7 (Installer Packaging) is complete. The installer EXE is ready at `D:\PrintX\release\PrintX-Setup-2.0.0.exe`. The next implementation step is Phase 8: real hardware testing — test the installer on clean Windows 10 and Windows 7 SP1 machines, validate print detection with real printers, and verify the full install/uninstall lifecycle.

