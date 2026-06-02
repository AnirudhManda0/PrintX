# CODEX

## Role Of This File

This file records how Codex should work inside the new PrintX rebuild workspace.

## Working Style

- keep the project structure clean
- avoid clutter and duplicate build folders
- preserve a strong separation between planning, implementation, and release output
- update documentation as implementation grows
- prefer stable and production-oriented choices over clever shortcuts

## DTDR Discipline (Mandatory)

Documentation is not optional.

For every completed step, bug, fix, validation result, or phase change:

- update `PROMPT.md`
- use the strict DTDR format
- record what worked and what failed
- do not move to the next phase before the record is written

Strict DTDR log format for `PROMPT.md`:

1. What was done
2. What was tested
3. What worked
4. What failed
5. Root cause of failure
6. Fix applied
7. Current status
8. Next step

## Architecture Guardrails

- `PrintXCore` holds shared business logic, data access, and models (including `CatalogService` and `ServiceEntry`)
- `PrintXService` owns print monitoring and database writes
- `PrintXAdmin` owns operator UI and reads data from the service/database layer
- `PrintXAdmin` also owns the Catalog tab (quick billing, service CRUD, recent entries)
- no direct uncontrolled writes from UI to SQLite (temporary Phase 5 debt for settings save and service entry recording; both must migrate to named-pipe IPC in Phase 6)
- use named pipes for local IPC

## Migration Guardrails

- old Python project is a reference only, not the new runtime base
- copy concepts carefully, not blindly
- validate every billing rule when porting
- validate every database field before migration
- keep Windows 7 compatibility in mind for every dependency choice
- the `migration-reference` folder must NEVER be executed or imported
- the `migration-reference` folder is strictly read-only documentation and code reference

## Local Build Discipline Note

If the local machine is missing the standard `.NET Framework 4.8` Developer Pack reference assemblies, a documented and explicit build workaround may be used, but it must be logged in DTDR and treated as temporary infrastructure debt, not as invisible behavior.

## Service Validation Discipline

- before registering the Windows Service with SCM, validate new service foundation logic through an explicit console-mode harness
- service startup work must return quickly and move long-running work onto a background thread
- service shutdown must use cooperative cancellation and bounded thread join time

## Release Guardrails

- release outputs should be predictable and minimal
- final deliverable should be installer-first, not source-first
- the shop machine should not need Python, pip, or Visual Studio

## Documentation Guardrails

- `PLAN.md` is the strategy file
- `PROMPT.md` is the running DTDR log
- `CODEX.md` is the implementation discipline file
- `Gemini.md` stores external ideas or architectural notes

## Current Direction

Codex should help build the new PrintX product as a clean C# migration with careful documentation, phase-by-phase validation, and no undocumented steps.
