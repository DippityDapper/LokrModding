# Campaign Lab encounter still shows the overridden room's Paralax foreground

Area: `EncounterForeground` (LokrLab)
Status: unresolved

As of 2026-08-26: a polaroid-started (real campaign) fight that
substitutes a Lab Encounter still shows the base-game room's Paralax
foreground (leaves, vines). That layer belongs to the inherited vanilla
encounter and should not render on the authored fight.

`EncounterForeground.Hide` only runs when `EmbeddedFightHost.IsActive`
or `AdventurePlay.IsActive`. Campaign Lab floors set
`EncounterEnvironment.AuthoredFloorLive` but never hide or destroy
Paralax. Embeds already hide it (`EncounterParalaxPatch`); this path
does not.

Suggested fix: when `AuthoredFloorLive` is set for a campaign Lab
substitution, hide or destroy the inherited `Paralax` root the same way
embeds do — the user asked for it gone in real gameplay, not merely
disabled for the Lab hole.

Do not mark resolved until a polaroid-started Lab-overridden fight
shows no vanilla Paralax foreground.

## Root cause found and fixed (2026-09-14, LokrLab 0.12.276)

`AdventureQuestEncounterOverridePatch` already called
`EncounterForeground.Hide()` at both of its own call sites (the
`Stage.CreateBoard` postfix and the `Stage.StartFight` prefix) —
the calls existed, but were a no-op every time: `Hide()`'s own guard
was `if (!EmbeddedFightHost.IsActive && !AdventurePlay.IsActive) return;`,
and neither flag is ever true for this real-campaign-substitution path
(it is, by definition, neither an embed nor Adventure Play). Fixed by
widening that guard to also proceed when
`EncounterEnvironment.AuthoredFloorLive` is true — the flag this exact
substitution path already sets via `EncounterEnvironment.Apply`, so the
existing calls now actually take effect. No new call site was added,
matching `EncounterEnvironment`'s own "each caller keeps the Hide() call
explicit at its own correct timing" convention.

Not yet confirmed in-game — next step is a polaroid-started real
campaign fight substituting a Lab Encounter and confirming no vanilla
Paralax foliage renders.
