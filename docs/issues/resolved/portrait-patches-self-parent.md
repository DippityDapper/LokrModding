# PortraitPatches: ReplaceWithFlatImage parents a transform to itself

Area: LokrCharacterLoader (`Patches/PortraitPatches.cs`)
Status: resolved

As of 2026-08-14: `ReplaceWithFlatImage` ended with
`gameObject.transform.SetParent(gameObject.transform)`. That is a no-op
self-parent copied from the pre-BepInEx mod. Unity rejects parenting a
transform to itself. Pre-redesign audit L-06.

Resolved: 2026-08-25

Resolution: LokrCharacterLoader 1.1.30. `ReplaceWithFlatImage` no longer
calls `SetParent`. Confirmed in-game 2026-08-25 (flat MAP / challenge
portraits still show; no Unity self-parent error).
