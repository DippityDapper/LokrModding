# Combat never ends on a loss when the fight started via exploration aggro (not a manual trigger)

Area: `EncounterExploration` (pocket aggro/wake), vanilla AI/turn
resolution, `Stage.CheckFightEnd` / `EncounterExplorationFightEndPatch`
Status: resolved

As of 2026-08-21: user-reported repro pattern is specific and repeatable
across sessions --

- Fight started by the authored `Cinematic` trigger, then won or lost:
  combat ends correctly every time.
- Fight started purely by walking into `EncounterExploration`'s aggro
  range (no manual trigger at all), then lost (party wipe): combat does
  not end. The game becomes unresponsive with no crash and no exception
  logged.

The freeze correlated with `EncounterExploration` waking a pocket and
a newly-woken enemy unit's AI turn hitting a rooted/zero-walk-budget
state, then the log going fully silent (main-thread hang, not a
fight-end fence). Later campaign Lab fight-end work (victory/defeat
banners, exploration instant-win fence keyed off parked members) sat
on the same wake path.

Resolved: 2026-08-26

Resolution: Confirmed in-game by the user: an aggro-started loss no
longer soft-locks. No additional code change in this pass; the hang
stopped reproducing on current LokrLab (0.12.257+).
