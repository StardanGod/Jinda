# Arrow Plus: research on arrow puzzle games

How reliable this is: web search found store listings, user reviews and general
puzzle-game design writing. It found NO retention numbers for any arrow game.
Treat everything below as practitioner evidence, not measured data.

## 1. The genre
- Reference: "Arrows – Puzzle Escape" (Lessmore, released 9 Jul 2025) and many clones
  ("Arrow Escape", "Arrow Puzzle - Tap Away", "Arrow Jam Escape", ...).
- Core loop: tap an arrow, it slides out along its head direction. If another arrow
  is in the lane, the tap is a mistake and costs a life. Clear the board to win.
- Listings stress: logic puzzles, rising challenge, no timers, hints that highlight an arrow
  that can safely escape, limited lives per level.

## 2. Structure and pacing (design writing, anecdotal)
- Alternate hard and easy phases; an easy level after a spike lets players feel smart.
- A steadily rising curve can make players feel slower instead of the puzzles harder.
- Introduce one new idea at a time, keep controls simple.
- Designers are bad judges of their own difficulty; playtest, watch hesitation.
- Mobile puzzle players bounce quickly when frustrated.
=> Arrow Plus keeps the 10-level wave (ramp, push, breather, push, spike).

## 3. Psychology that grabs players
- Calm surface + tension underneath: no timer, but lives make every tap matter.
- Near-miss / "I can fix this" feeling: losing the last life after clearing most arrows
  drives the retry or the ad-for-lives choice (a user review describes exactly this).
- Clear, immediate feedback: slide-out motion, tick, whoosh, light haptic.
- Mastery and progress: tier names, chapter map, visible level count (1,000).

## 4. How games hold time
- Meta layer around a simple core: daily login/puzzle, achievements, events, chests
  (App Annie hyper-casual puzzle analysis; a Jelly Run 2048 case study reports a long-term
  meta raising ad views ~30% and retention ~15% - vendor/self-reported).
- Variable difficulty ("sinks and sources"): hard levels create demand for help, easy ones refill.

## 5. Money and the risks
- Rewarded ads at the failure point (revive) are the standard fit (Unity/Lihuhu case study).
- Delay interstitials in the first week or two.
- Arrow-clone reviews complain about frequent long ads after ~level 15-20, and overpriced
  "remove ads" that still shows hint/life ads. Shubham chose: no paid remove-ads.
  Lesson: keep ads opt-in (rewarded) wherever possible, and be honest about it.
- Note: Shubham asked for an UNSKIPPABLE ad for "last chance" and for Undo. Implemented as
  a rewarded ad the player chooses to start; the ad itself is not skippable once started.
  No forced ads between levels.

## 6. Sources
- gamebrain.co/game/arrows-puzzle-escape ; App Store listing id6748397500 and clones
- unity.com/blog/breaking-down-match-triple-3d
- pocketgamer.biz: App Annie top-10 retention tactics; Jelly Run 2048 deconstruction
- gamedeveloper.com: "Reflections on difficulty pacing in Puzzledorf"; "The player's progress"
- blog.say.games: working with difficulty in hybrid puzzles
