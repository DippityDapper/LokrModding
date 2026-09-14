# Exploration pocket wake did not play start music; hitting a parked enemy did not wake the pocket

Area: `EncounterExploration`, `EncounterMusic`, `EncounterPocketRules` (LokrLab)
Status: resolved

As of 2026-08-24: in an explorable Lab encounter, walking into a
pocket's aggro range starts the fight but does not play the music
authored on the trigger that would start that same combat. Stepping
on the painted trigger hex does play it. Phase 26 music is
trigger-hex only
([encounter-creator.md](../../roadmaps/started/encounter-creator.md)
Phase 26); `EncounterExploration` woke a pocket without calling
`EncounterMusic`.

Separately: parked enemies stay `NOT_IN_INITIATIVE_BAR` but remain
targetable, so a ranged hit could kill them without aggro and without
waking the rest of the pocket.

The reported design is that a pocket is a first-class node enemies and
triggers hook onto, so music (and other pocket-start behavior) is
defined once on the pocket. That is
[encounter-creator.md](../../roadmaps/started/encounter-creator.md)
Phase 28.

## Fix (LokrLab 0.12.258)

Schema v25 adds a `pockets` catalog. Combatants and triggers pick a
pocket from that list. Waking the pocket — aggro, trigger hex, or a
hit/damage on a parked member — is one path: unpark members, play the
pocket's music and cinematic.

Resolved: 2026-08-26

Resolution: Confirmed in-game: hitting a parked enemy starts combat
and plays the pocket's music and cinematic. Same `Wake` path as aggro
and trigger hex. A follow-up freeze when that cinematic starts mid-
attack is filed separately as
[`hit-wake-cinematic-freezes-attack-animation.md`](../resolved/hit-wake-cinematic-freezes-attack-animation.md).
LokrLab 0.12.259 moves music/cinematic authoring off triggers onto
the pocket only.
