# Shared content runtime (encounters, adventures, atlases)

**Status:** Not started — research only. No code in this track.
**Raised:** 2026-08-24, from the comment-balloon report: Lab-embed
cinematics still hide balloons, but the same authored `comment` works
in a real campaign fight. The user asked whether Lab and vanilla
encounters, adventures, and atlases can share one runtime so a feature
is implemented once.
**Owner:** LokrLab suite (Encounter / Adventure / Atlas) plus any
vanilla-side patches that make those surfaces extensible.

This is an inventory and options doc, not a build plan. Closing a row
means a phase on the roadmap that owns that area, not a phase here.

Already-started sibling (encounters only):
[shared-encounter-runtime-api.md](shared-encounter-runtime-api.md)
(Sandbox / Adventure Play / campaign fight load). This doc is the
wider question: the same rule for adventures and atlases, and whether
vanilla itself should grow a mod-friendly hook instead of another
Lab-only path.

The balloon bug stays
[`cinematic-comment-balloon-not-visible.md`](../../issues/unresolved/cinematic-comment-balloon-not-visible.md).
Do not treat that issue as this research.

---

## What already exists

| Area | Shared today | Still split |
|---|---|---|
| Encounter board / tiles / props | `EncounterEnvironment.Apply` — [shared-encounter-runtime-api.md](shared-encounter-runtime-api.md) Phase 2 | Camera, hex input, HUD fit are embed-only by design |
| Encounter combatants | `EncounterCampaignSubstitution` | Spawn timing still differs (`InitializeEncounter` vs `StartFight`) |
| Encounter music / cinematics | One `EncounterMusic` / `EncounterCinematic` Arm/Tick | Comment balloons work in campaign, not Lab embed |
| Adventures | `AdventureQuestBuilder` builds Lab and ported-vanilla quests the same way | Polaroid start vs embedded Play still have separate map-prepare gates |
| Atlases | `AtlasCampaignRegistry` + `AtlasRuntimePopulator` | Vanilla baked polaroids vs Lab clones; no atlas music |

Standing rule: port vanilla Lua to C# on-touch, then call that C# from
every context. Do not add a second Lab interpreter.
See [custom-scripting-survey.md](custom-scripting-survey.md).

---

## Options to research (do not pick one in this filing)

1. **Widen Lab drivers** until campaign, Adventure Play, and Sandbox
   all call the same Arm/Tick/Apply. This is what the encounter API
   doc already does. Cheapest next step for one more missing gate.
2. **Patch vanilla to expose the hook**, then have Lab content use
   that hook. Prefer this when vanilla already has the feature
   (playlist music, `SelectAdventure`, fight-end victory/defeat) and
   Lab is reimplementing it.
3. **Accept a permanent split** only where the context is actually
   different (Sandbox hole camera vs fullscreen campaign). Document
   those in the encounter API doc's "Correctly context-specific"
   table — do not unify them.

A later pass should walk adventures and atlases the same way that
doc walked fights: one table of call sites, then "already shared /
context-specific / gap". Do not start that walk until someone is
ready to implement from it.

---

## Related issues filed 2026-08-24

These are the concrete splits that prompted the question. Each stays
its own issue; this doc only records that they share a shape.

- [`cinematic-comment-balloon-not-visible.md`](../../issues/unresolved/cinematic-comment-balloon-not-visible.md) — campaign yes, Lab embed no
- [`campaign-lab-encounter-tiles-load-late.md`](../../issues/resolved/campaign-lab-encounter-tiles-load-late.md)
- [`campaign-lab-encounter-music-leaks-to-atlas.md`](../../issues/resolved/campaign-lab-encounter-music-leaks-to-atlas.md)
- [`campaign-lab-encounter-skips-victory-defeat-screen.md`](../../issues/resolved/campaign-lab-encounter-skips-victory-defeat-screen.md)
- [`encounter-pocket-aggro-skips-trigger-music.md`](../../issues/resolved/encounter-pocket-aggro-skips-trigger-music.md)
- [`atlas-no-custom-music.md`](../../issues/unresolved-tested/atlas-no-custom-music.md)

---

## Cross-references

- [shared-encounter-runtime-api.md](shared-encounter-runtime-api.md) — fight-load inventory; Phases 1–3 done
- [encounter-creator.md](../started/encounter-creator.md) — Phases 26–29
- [adventure-creator.md](../started/adventure-creator.md)
- [atlas-creator.md](../started/atlas-creator.md) — Phase 5 music
- [custom-scripting-survey.md](custom-scripting-survey.md) — port-on-touch rule
- [extensions.md](extensions.md)
