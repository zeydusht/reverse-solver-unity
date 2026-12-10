# PM_138: what changed and the measurements (for the result critique)

PM_138 is `docs/PM_MESAJ_138.md`. The frames come from the tester:
- `son` (390×844, build 7): levels 1, 5, 7, 12, 25, 30;
- `son664` (390×664, build 7);
- `son9` and `son9_664` (build 9): level 25 again, after its box fixes.

## §1 transitions (`docs/perf/pm138/OLCUM.md`, headless Chrome, real GPU, 1× CPU)

| flow | before page / game max ms | after |
|---|---|---|
| a_menu_bolum (same session) | 17–18 / 29–31 | 17–19 / 29–31; tap frame code 16 → 7.5 ms |
| a_menu_yeni_bolum (first dive of a session) | 37–39 / 30–31 | 20–48 / 29–34; tap frame code 12–19 → 10–11 ms |
| b_kazan_sonraki | 37–41 / 18–35 (level build 17–27 ms in one frame) | 17–40 / 17–18 (4 of 5); the level build is in no long frame |

Notes on the remaining frames:
- The page-only 33–40 ms frames have no game code in them. They are Chrome's swap throttle, as found in PM_137.
- The one coded long frame left is a lesson level's first lesson step, at 9–12 ms.

Changes behind these numbers:
- The level is built in steps under the dive.
- PlayerPrefs writes are held until a quiet frame.
- The first dive is warmed out of sight.
- The pressed-button art is warmed.
- The lesson box is measured on one kept text, and its search is row-filtered.

## §2 items

| item | done | measured (tester `run.json`) |
|---|---|---|
| 2.1 664 lesson box, 7 intro, 25 first step | One short line in the strip over the board. If the way and the hand take its middle, a shorter line slides beside them. Never on the dark rows. 844 keeps its words. | 7 chain_intro where=1 (664). 25 lesson_wand_try where=1 (664, build 9). 844 unchanged. |
| 2.2 chain links over a foreign tab | Opacity 0 over a piece not in the chain | 7 k05: the foreign tab shows through the chain |
| 2.3 "Harika!" 0.3 s after the exit | Delay from the exit's end | Praise gap 0.30–0.32 s in every run. Lesson 7 show 13.6–14.0 s (fast, straight, impatient); slow player 18.3–18.5 s. |
| 2.4 win screen | Title letters ≥ panels + 8 pt; Menü ≥ 16 pt over the bar | 844: letters 165, panels 157, Menü bottom 739.9, bar 755.9. 664: Menü bottom 575.4, bar 591.4. |
| 2.5 wand lesson 25 | 4 steps → 3 lines; auto-use on the chosen area; red and wait gaps trimmed | Show: was 23.7–28.5 s (PM_137), now 15.3–16.2 s (fast/straight/impatient), 17.9–18.0 s (slow). Slow player level was 68.7 s, now 64.3–65.3 s. |

On 2.5:
- The remaining time is the wand's own effect (3.4 s, the tabs melt and grow) and the 1.0 s quiet before each explaining line (PM_133 rule).
- The slow player's 16 free moves at 2.6 s each take 41 s of the level.
- Blind viewer on 25 states the rule ("flattens the edges").
- New since build 7: the free play's first support ("Mesela bunu kaydır.") no longer shows together with the wand's "when" line.

## Checks
- EditMode: 994 run, 992 passed, 0 failed, 2 skipped (build 8 code), plus the PM_138 class 11/11 (build 9).
- Tester, 844 and 664, levels 1, 5, 7, 12, 25, 30: all won; 0 exceptions, 0 layout audit, 0 swallowed touches, 0 font misses.
- Blind viewer: `docs/qa/ekip/PM_138/kor_izleyici.md`. Rule passed on 7 and 25.

## Round 2 (build 12): what changed after sonuc1
- #3: in the lesson the wand's hint reads "Bir bölge seç" (no confirm; it works on the chosen area at once). Practice keeps the confirm.
- #4/#2: after the held red's two blinks (0.9 s) the line comes after 1.0 s quiet while the red still holds (it stays 2.2 s).
- #7: the box keeps off the lit way to the screen's edge. At 664 these steps are one line over the board, never on dark rows: 7 intro, 7 try, 25 first step, 25 "jammed".
- Wand lesson show at build 12: 15.2–15.6 s (fast, straight, impatient), slow 17.7–17.8 s. Slow level 64.8–65.0 s.
- PM decision of 10 Dec (`docs/PRODUCT.md`): accept band ≤ 16 s. The slow level and the §1 transitions are decided by iPhone perf rows (TestFlight 14).
- Tester at build 12, 844 and 664, levels 1/5/7/12/25/30: all won; exceptions, layout audit, swallowed touches, fonts and tempo criticals are all 0. Local verify 4/4. EditMode 995, 0 failed.
- Frames: `docs/qa/ekip/PM_138/elestiri2` (levels 7 and 25 only, build 12).
