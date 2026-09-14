# PortraitPatches: MAP slot walks a hardcoded UI path

Area: LokrCharacterLoader (`Patches/PortraitPatches.cs`)
Status: resolved

As of 2026-08-14: the MAP portrait patch did
`transform.Find("Content").Find("IconMask").Find("ExoSkeletonPortrait")`
with no null checks. A prefab rename NREs. Pre-redesign audit L-04.

Resolved: 2026-08-25

Resolution: LokrCharacterLoader 1.1.30. `MapHeroBarPortraitComponent_SetHero_Patch`
uses `__instance.portraitData` and skip-and-logs if null. Confirmed
in-game 2026-08-25 (flat MAP portrait still shows; no `Find` NRE).
