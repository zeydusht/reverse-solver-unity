# PM_137: what changed and the measurements (for the result critique)

PM_137 is in `docs/PM_MESAJ_137.md`.
- §1: internal TestFlight 1.0.0 (13).
- §2: transitions, measured in `docs/perf/pm137/OLCUM.md`.
- §3: small fixes.
- §4: checks.

The preview build is **build 12**. Tester frames are in `docs/qa/ekip/PM_137/son` (390×844) and `son664` (390×664).

## §3, item by item

| item | done | measured |
|---|---|---|
| 390×664: "Durdur" label not cut | The label stays 8 pt inside the screen (it was below the bottom edge). | 664 frames: label fully visible, 4 px margin at the bottom. |
| 390×664 and 844: lesson boxes not over the board frame (7, 25) | **Layout audit:** box against frame, 0 px tolerance. **Box placement at 664:** the upper band is only 63 pt, so the box may use the room down to the HUD. If the 2-line box still does not fit, it uses the 16 pt text. Level 1's intro box puts its "tap" cue inside the box. | Box over frame: 0 in every run at both heights. Builds 5–9 still overlapped on level 1 at 664. |
| Chain lesson (7): the first right push's jammed tab glows red | The lesson's try gets the wand's red: #FF2E3C, edges 1.7× thicker, glow 12, held 1.2 s. | Red 1.2 s in every run of 7. Blind viewer: round 1 "thin, one frame"; round 2 "**ilk bakışta fark ediliyor**". |
| "Parça" counter = pieces on the board | **Core:** CellsLeft (a chained pair counts 2), with a test after every event (exit start, chain partner out, move end). **HUD (build 12):** a piece still flying out counts until its flight ends. | Blind viewer, round 2: 15 → 13 for the pair, but it dropped at the start of the exit. Fixed in build 12; round 3 checks it. |
| "Harika!" only after the exit animation ends | Lessons (7, 25) and level 1's guide wait for the first quiet frame after the move's result (exit animation, red, chain). The next step and free play count from the praise. | Tester measures exit end → praise: 0.00 s in all runs, so never before the exit ends. Blind viewer: "önce parça çıkmış, sonra yazı gelmiş". |
| Wand red thicker and brighter | Same strong red as above, ring stroke 5.5 pt and glow 13. | Blind viewer (25): "yakından bakmadan fark edilir". |
| Chain tab line more visible (one round) | Links over another piece's tab: 42 % height and 30 % opacity (was 55 % / 45 %). The thinning starts further from the tab (10 % of a cell, was 6 %). | Blind viewer (7): still "**dikkatle bakınca**". The one round did not reach it; reported to PM. |

## §2 (transitions): see OLCUM.md
- Measured on build 5. Builds 6–12 changed only lesson code and the HUD counter.
- A short check on build 12 is in OLCUM "Son build kontrolü".
