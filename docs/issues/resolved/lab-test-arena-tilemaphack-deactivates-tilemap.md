# fighttesterempty's Tilemap self-disables during real gameplay, so painted terrain never renders

Area: `fighttesterempty`'s `TileTestController` component (vanilla,
shared by Sandbox and Adventure Play's Lab Encounter substitution
alike).
Status: resolved

As of 2026-08-19: a Lab-Encounter-substituted Adventure Play fight
loaded with combatants and props but no authored tilemap, even after
`EncounterTiles.ApplyAuthoredTiles` was confirmed being called. Root
cause, confirmed via decompiled source: `TileTestController.Awake()`
always calls `ConstrainMap(Application.isPlaying)`; when playing
(always true in a real build) and
`SROptions.Current.DefaultContainer.TilemapHack` is true (its class
default -- confirmed `= true` in `SROptionsDefaultContainer`, and
nothing in this suite ever set it), that method bakes the live Tilemap
into a static "TileMesh" GameObject and calls
`base.gameObject.SetActive(false)` on its own GameObject -- the same
GameObject `EncounterTiles.HasTilemap`/`FindTilemap` depend on being
active to find.

A first attempt disabled `TilemapHack` from
`AdventureQuestEncounterOverridePatch`'s own `EncounterDefinition.InitializeEncounter`
prefix -- too late: `LevelManager.CreateLevelFromFile` calls
`LoadLevelTemplates` (which `Instantiate`s the template, firing
`Awake` synchronously) several lines before it calls
`InitializeEncounter`, so the GameObject had already deactivated
itself.

Suggested fix: disable `TilemapHack` from a hook guaranteed to run
before the template is ever instantiated -- a prefix on
`LevelManager.Start()`, whose first statement is the
`CreateLevelFromFile()` call itself.

Resolved: 2026-08-19

Resolution: `DisableTilemapHackEarlyPatch`, a prefix on
`LevelManager.Start()`, disables `SROptions.Current.DefaultContainer.TilemapHack`
unconditionally (harmless no-op for real vanilla rooms, which never
carry `TileTestController`) before any template instantiates. Left
disabled for the rest of the process deliberately: Sandbox/Setup use
the exact same template and never set this either, so their own
"confirmed working" status was resting on whatever this toggle's
SRDebugger-persisted value happened to be, not on anything actually
guaranteeing it. Confirmed in-game (LokrLab 0.12.179): tilemap renders
correctly.
