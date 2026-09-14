# Atlas switch mid-unlock leaves the padlock looping

Area: `AtlasRuntimePopulator`, `AtlasRuntime.Shift` (LokrLab)
Status: unresolved

As of 2026-08-28 (LokrLab 0.12.268): swapping atlases during a polaroid
Unlocking clip, then swapping back, leaves the grey padlock on that
adventure looping (open shackle, never settles to Unlocked). Confirmed
in-game on vanilla after the same swap. Does not block starting or
playing the adventure.

Keep-alive (0.12.267) paused the looping clip so `FinishedUnlocking`
never fired. Force-complete on arrow switch (0.12.268:
`SetUnlockedState`, hide `AdventureLocked` / `AdventureUnlocking`,
`FinishedUnlocking`) did not stop the loop either. The `atlasSwitch`
gate has a unit test; the animator/canvas stop is Unity-only.

As of 2026-08-28 (LokrLab 0.12.272+): a mid-unlock swap also leaves the
adventure unselectable after swap-back. `Shift` changes
`CurrentAtlasId` first; `ForceCompleteUnlockingPolaroids` then
`FinishedUnlocking` -> `OnPolaroidFinishedUnlocking`, which hid baked
polaroids (`SetActive(false)`) and destroyed Lab clones because they
were "on the wrong atlas." Populate no longer restores baked polaroids.

**0.12.274**: polaroids and Owner backdrops stay parked. Force-complete
still finishes Unlocking (off-screen animator cull) but no longer hides
or destroys that polaroid. Unlock camera tweens only if the player is
still on that atlas.

Do not mark resolved until in-game confirm: swap during unlock, swap
back, the adventure is selectable.

History of the unlock cinematic lives in
[`atlas-polaroid-unlock-art-and-save-slot.md`](../unresolved-tested/atlas-polaroid-unlock-art-and-save-slot.md).

Suggested fix: find which GameObject still plays Unlocking after
`Populate(..., atlasSwitch: true)` (polaroid Animator vs a canvas that
is not a child of that polaroid) and stop or disable that instance on
switch only — leave a full unlock that is not interrupted alone.
