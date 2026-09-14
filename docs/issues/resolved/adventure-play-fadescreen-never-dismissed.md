# Adventure Play left the loading overlay up after entering combat

Area: Adventure Play's embedded fight transition
(`EmbeddedFightEndTransitionPatch` / `AdventurePlay.HandleTransition`).
Status: resolved

As of 2026-08-19: entering combat via Adventure Play from a Lab-authored
quest node left the loading overlay (`FadeScreen`) up indefinitely, even
though `Stage.StartFight` was reached and combat was actually ready.
Root cause: `EmbeddedFightEndTransitionPatch` (LokrCharacterLab) fully
replaces `TransitionSceneComponent.TransitionToNextScene` while
`AdventurePlay.IsActive` -- "always swallows the Single load" per its
own doc comment -- redirecting to an additive `EmbeddedSceneHost` load
instead. Vanilla's own `TransitionToNextScene` is what calls
`FadeScreen.ShowFadeIn` to dismiss the overlay after a Single load
completes; that call never runs on this path. Same family of bug as
[`campaign-fight-loading-stuck.md`](campaign-fight-loading-stuck.md)
and [`lab-reopen-loading-screen-stuck.md`](lab-reopen-loading-screen-stuck.md).

Suggested fix: dismiss the overlay explicitly once `Stage.StartFight`
confirms combat is ready -- the same signal
`EncounterCampaignSpawnPatch` already uses for its own InitiativeBar
fix.

Resolved: 2026-08-19

Resolution: `AdventureFightLoadingOverlayFix`, a postfix on
`Stage.StartFight` gated on `AdventurePlay.IsActive`, calls
`FadeScreen.ShowFadeIn()` directly. Confirmed in-game (LokrLab 0.12.174).
