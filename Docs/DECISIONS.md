# Arrow Plus: decisions

## DECIDED by Shubham
Name Arrow Plus | Unity | Android first, code portable to iOS | 1,000 levels | 2D |
square board for now (he judges on a real phone) | 5 lives every level |
out of lives: retry + "last chance" via unskippable rewarded ad | hints: follow popular
arrow games | no paid remove-ads | boosters: Undo (via ad) and Magic Wand |
no timer-free rule changes; Lantern Loom untouched.

## SETTLED BY CLAUDE from research (Shubham asked me to settle these; he can change any)
- Hints: 3 to start; +1 per daily challenge, +1 per 10-level chest; rewarded ad gives +1.
  Hint highlights one currently safe arrow.
- Magic Wand: removes one safe arrow instantly; 1 free per 25 levels, more via rewarded ad.
- Undo: reverts last tap; costs one rewarded ad (as asked).
- Daily challenge + trophies: later (after core). Not in first build.
- Colour modes: Calm only first; Bright/Clarity themes are swappable later; no dark theme yet.
  Never colour alone: arrows also differ by head shape/dash.
- Rewards: chest every 10 levels, badge every 50, celebration every 100 (cheap, standard meta).
- Player tracking: OFF in first build (no privacy burden). Event list prepared in docs later.
- Language: English first; all strings in one table so Hindi can be added.
- Level screen: 10 chapters x 100 levels, tier name shown per level.
- Unlocking: sequential (win to unlock next).
- Sound/haptics: as in the design doc section 6.
- Board size: cap 16x16 (finger-size problem); pinch zoom later. This changes the PROPOSED
  5x5-32x32 range; flagged for Shubham.
- Interstitials: none. Only player-started rewarded ads.
- Test phone: unknown; build is generic Android.

## Build status (3 Dec)
- Done and tested: 1,000 levels (Tools/gen.py + verify.py, 0 errors), C# core rules compiled and run
  against all 1,000 levels outside Unity (all solved with 5 lives intact).
- Written but NOT yet compiled or run in Unity (no Unity in the cloud): UI (Assets/Scripts/UI), save, ads
  (mock only; no real ad SDK/ids yet), editor build script. Expect small compile fixes on first open.
- Not done: Bright/Clarity modes, daily challenge, trophies, tracking, Hindi, sounds, pinch zoom,
  colour-independent arrow markings, real ad SDK, ProjectSettings (Unity creates them on first open).
