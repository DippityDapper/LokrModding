# SRDebugger MapCheats missing from Options after boot

Area: LokrPatch `VanillaCheatsPatch` (SRDebugger MapCheats registration)
Status: resolved

As of 2026-08-18 (LokrPatch 1.0.18): opening SRDebugger Options
(Ctrl+Shift+F3, either vanilla or the `GameInputPoll` fallback) never
showed the `MapCheats` category (`DarknessLevel`, `DarknessCounter`,
`ChallengeCheats`, `ToggleDebugPanel`). `LogOutput.log` confirmed
registration succeeded once at boot:

```
[Info   :LoKR Patch] Registered null-safe MapCheats in SRDebugger Options (DarknessLevel / DarknessCounter).
```

immediately followed by an unrelated SRDebugger internal crash:

```
[Error  : Unity Log] NullReferenceException
SRDebugger.Services.Implementation.SRDebugService..ctor ()
...
SRDebug.Init () / SRDebugger.AutoInitialize.OnLoad ()
```

SRDebugger's own `SRDebugService` constructor throws right after our
Harmony postfix on `OptionsServiceImpl`'s constructor runs (that ctor
is called from inside `SRDebugService`'s ctor). Its service manager
discards the failed instance and constructs a fresh `OptionsServiceImpl`
later, the one actually backing the panel when Options opens. When
Options was opened later, the log's category dump showed only
`_UserReporting` — no `MapCheats` — confirming the container never made
it onto the live instance:

```
[Info   :LoKR Patch] SRDebugger option categories: _UserReporting: ReportIssue, ReportIssueNative, ReportStatus, DebugUserName
```

`VanillaCheatsPatch` used a permanent `cheatOptionsRegistered` bool that
latched `true` on that first, doomed instance. The plugin already has
retry hooks for exactly this kind of situation (`OptionsCtorPatch`,
`SRDebuggerTriggerHelper.Start` postfix, the `ToggleSrDebuggerOptions`
hotkey path calling `EnsureCheatOptions`) — but the permanent flag made
every one of them a no-op after the first attempt.

Intended fix (LokrPatch 1.0.19): replace the bool with a
`registeredInstance` reference; only skip registration when the current
target `OptionsServiceImpl` is reference-equal to the one already
registered against. A later, different live instance (post boot-crash
retry) gets registered normally.

Reproduce: launch the game, open SRDebugger Options via Ctrl+Shift+F3
after reaching the map screen. `MapCheats` should be a visible category
alongside `_UserReporting`, with working `DarknessLevel` /
`DarknessCounter` fields.

Resolved: 2026-08-18

Resolution: Confirmed in-game (LokrPatch 1.0.19). `MapCheats` now shows
in SRDebugger Options alongside `_UserReporting` after reaching the map
screen.
