# Lab atlases cannot author music

Area: `AtlasFileModel`, `EncounterMusic`, `AtlasRuntimePopulator` (LokrLab)
Status: unresolved-tested

As of 2026-08-24: Encounter projects can pick a WAV or a vanilla
MasterAudio track (Phase 26). Atlas projects have no music field.
A Lab Owner atlas always keeps whatever vanilla (or a leaked
encounter cue) is already playing.

Feature request. Tracked as
[atlas-creator.md](../../roadmaps/started/atlas-creator.md) Phase 5.

Suggested fix: add an optional music cue on `AtlasFileModel` (project
`music/` WAV or vanilla track, same value shape as encounters). Apply
it in `AtlasRuntimePopulator.Populate` when the active atlas changes.
Empty means leave vanilla's atlas playlist alone.

Do not mark resolved until a Lab Owner atlas with an authored track
plays that track on the real atlas screen, and switching back to
vanilla restores the vanilla atlas music.

## Implemented (2026-09-14, LokrLab 0.12.276)

New `AtlasFileModel.Music` (Owner only, same cue-value shape as
`EncounterFileModel.Music`), with a Setup-inspector music field
(`AtlasNodes.DrawMusicField`) mirroring `EncounterNodes.DrawMusicField`'s
own dropdown-plus-Browse-WAV convention.

Reused `EncounterMusic` rather than building a second player, per this
issue's own suggested fix. New `EncounterMusic.ArmAtlas(folder, cue)`
plays the cue immediately and remembers it. The real bug this issue
called out — "a Lab Owner atlas always keeps whatever vanilla (or a
leaked encounter cue) is already playing" — was that
`OnVanillaPlaylistStarted`'s atlas-scene branch *unconditionally*
stopped Lab music and cleared watches every time vanilla (re)started
its own atlas playlist, which happens on every atlas load; any custom
cue we'd started would have been immediately stomped by vanilla's own
playlist-start hook. That branch now re-asserts the armed atlas cue
instead, when one is set, falling back to its old stop-and-let-vanilla-
play behavior when the atlas has no authored cue (or the vanilla atlas
itself is active). `AtlasRuntimePopulator.Populate` calls `ArmAtlas` on
every populate (scene load and switch-arrow cycle), resolving the
active atlas's own `AtlasFileModel.Music` via `AtlasCampaignRegistry.TryFind`
the same way bounds/background are already resolved per atlas in that
method.

Also stops a leaked encounter cue when the atlas loads — that stop is
[`campaign-lab-encounter-music-leaks-to-atlas.md`](../resolved/campaign-lab-encounter-music-leaks-to-atlas.md)
and already shipped independently of this issue.

## Unit tests (unresolved-tested)

Moved: 2026-09-14
Tests:
- LokrModding.Tests.Lab.AtlasFileModelTests.RoundTrip_PreservesOwnerBoundsAndDisplayOrder (now also covers `Music`)
- LokrModding.Tests.Lab.AtlasFileModelTests.EmptyRoundTrip_KeepsDefaults (now also asserts `Music` defaults empty)

These cover the schema round-trip only. The runtime playback path
(`EncounterMusic.ArmAtlas`/`OnVanillaPlaylistStarted`, MasterAudio- and
`ModAPI.Audio`-dependent) has no Unity-free unit test, consistent with
the rest of `EncounterMusic`. Still needs in-game confirm: author a
Music cue on an Owner atlas, confirm it plays on scene load, survives a
switch-arrow cycle away and back, and that switching to vanilla (or an
atlas with no cue) restores vanilla's own atlas playlist.
