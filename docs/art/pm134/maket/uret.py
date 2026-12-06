# PM_134 A: menu and UI kit mockups (HTML/CSS -> headless Chrome -> 390x844 @2x PNG).
# usage: python docs/art/pm134/maket/uret.py [screen ...]   (no args: every screen, both kits)
# Same layout for A and B; only the kit's colours/material change, so the comparison is fair.
import os, subprocess, sys, tempfile
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[3]
ART = ROOT / "Assets/_Game/Presentation/Resources/Art"
SANAT = HERE.parent / "sanat"
HTML = HERE / "html"
OUT = HERE
CHROME = r"C:/Program Files/Google/Chrome/Application/chrome.exe"


def u(p):
    return Path(p).resolve().as_uri()


def art(name):
    return u(ART / name)


FONT = u(ROOT / "Assets/_Game/Presentation/Resources/Fonts/Baloo2-ExtraBold.ttf")
CORRIDOR = u(ROOT / "Assets/Art/Menu/corridor-v04-source.png")
SCENE = {k: u(ROOT / f"Assets/StreamingAssets/MenuArt/t20-scene-{k}.jpg") for k in ("achievements", "jiggles", "collection", "home")}
COIN = art("yeni/T50/win/coin.png")
JIGO = art("yeni/jigo/sevinc/01.png")
JIGO_FACE = art("yeni/jigo/normal/03.png")
PENCIL = art("t20-icon-pencil.png")
LOCK = art("yeni/pm86/basari/pm86-ach-lock.png")
PRIVACY = art("t21-icon-privacy.png")
MAIL = art("t21-icon-mail.png")
SYM = {k: art(f"t21-settings-symbol-{k}.png") for k in ("sound", "music", "vibration")}
STAND = {k: art(f"t20-jiggle-{k}-standing.png") for k in ("blue", "pink", "red", "green", "purple")}
TAB = {k: art(f"t21-tab-icon-{k}-normal.png") for k in ("home", "collection", "jiggles", "trophy")}
TAB["teams"] = u(SANAT / "tab-teams-v2.png") if (SANAT / "tab-teams-v2.png").exists() else None
BADGE = {k: art(f"yeni/pm86/basari/pm86-ach-badge-{k}.png") for k in
         ("first-picture", "collector", "museum", "bomb", "hourglass", "flawless", "speed", "chain", "baron-hat")}


def avatars():
    got = [u(SANAT / f"avatar_{i:02d}.png") for i in range(1, 10) if (SANAT / f"avatar_{i:02d}.png").exists()]
    if len(got) >= 9:
        return got + [art("avatar-blue.png"), art("avatar-pink.png"), art("avatar-green.png")]
    return [art("avatar-blue.png"), JIGO_FACE, art("avatar-pink.png"), art("avatar-green.png"), art("t20-baron-head.png"),
            art("avatar-purple.png"), art("avatar-red.png"), art("yeni/jigo/mutlu/01.png"), art("avatar.png")]


TEAMS_ART = u(SANAT / "takimlar_yakinda.png") if (SANAT / "takimlar_yakinda.png").exists() else None

# ---------------------------------------------------------------- kits
KITS = {
    "A": dict(  # "Müze": our colours, cleaned (turquoise-navy + cream + gold)
        name="A · Müze",
        ink="#142B4C",
        panel1="#25AEB8", panel2="#0F7482", card="#FFF4DC", card2="#F6E6C2", cardink="#142B4C", muted="#7A6A4E",
        rib1="#FFE476", rib2="#F5B12A", rib3="#C98512",
        acc1="#46D0D8", acc2="#179DB0", acc3="#0D6F82", acctext="#FFFFFF",
        sec1="#FFF8E8", sec2="#F3DFB2", sec3="#CFAF6C", sectext="#142B4C",
        bar1="#1F4D78", bar2="#122F4E", barline="rgba(255,255,255,.16)", bartop="#3C78AA",
        sel1="#FFF8E6", sel2="#F5DFAA", selring="#F2B12C", seltext="#142B4C",
        pill="#FFF4DC", pilltext="#142B4C", ring="#F2B12C",
        page="linear-gradient(180deg, rgba(14,96,110,.86), rgba(9,52,74,.93))", pagebgimg=True,
        title="#FFFFFF", captext="#D3EEF0", track="#D9C7A0", trackin="rgba(20,43,76,.25)", field="#FFFFFF",
        status="#FFFFFF",
    ),
    "B": dict(  # "Aydınlık": brighter, fewer colours (white + bright turquoise; gold only for money)
        name="B · Aydınlık",
        ink="#123A4F",
        panel1="#FFFFFF", panel2="#E4F5F7", card="#FFFFFF", card2="#EEF9FA", cardink="#123A4F", muted="#5F7D88",
        rib1="#55E3E0", rib2="#17B3C2", rib3="#0C8798",
        acc1="#55E3E0", acc2="#17B3C2", acc3="#0C8798", acctext="#FFFFFF",
        sec1="#FFFFFF", sec2="#E2F2F4", sec3="#B4D7DD", sectext="#123A4F",
        bar1="#3BD6DE", bar2="#15A8BB", barline="rgba(255,255,255,.55)", bartop="#9AF1F3",
        sel1="#FFFFFF", sel2="#DDF8F9", selring="#2FD0D8", seltext="#123A4F",
        pill="#FFFFFF", pilltext="#123A4F", ring="#2FD0D8",
        page="linear-gradient(180deg, #B9F1F3 0%, #6FD8E0 55%, #34C1CF 100%)", pagebgimg=False,
        title="#FFFFFF", captext="#0E5563", track="#CBE6EA", trackin="rgba(18,58,79,.18)", field="#F2FBFC",
        status="#FFFFFF",
    ),
}

CSS = r"""
@font-face { font-family: Baloo; src: url('__FONT__') format('truetype'); }
* { box-sizing: border-box; margin: 0; padding: 0; }
html, body { width: 390px; height: 844px; overflow: hidden; }
body { position: relative; font-family: Baloo, sans-serif; color: var(--ink); -webkit-font-smoothing: antialiased; }
.abs { position: absolute; }
.ol { color: #fff; text-shadow: 0 -2px 0 var(--ink), 0 2px 0 var(--ink), 2px 0 0 var(--ink), -2px 0 0 var(--ink),
      1.5px 1.5px 0 var(--ink), -1.5px 1.5px 0 var(--ink), 1.5px -1.5px 0 var(--ink), -1.5px -1.5px 0 var(--ink),
      0 4px 0 var(--ink), 1.5px 3.5px 0 var(--ink), -1.5px 3.5px 0 var(--ink); }
.ol.thin { text-shadow: 0 -1.5px 0 var(--ink), 0 1.5px 0 var(--ink), 1.5px 0 0 var(--ink), -1.5px 0 0 var(--ink),
      1px 1px 0 var(--ink), -1px 1px 0 var(--ink), 1px -1px 0 var(--ink), -1px -1px 0 var(--ink), 0 3px 0 var(--ink); }
/* status bar (iOS, not game text) */
.status { position: absolute; left: 0; right: 0; top: 0; height: 47px; z-index: 50; color: var(--status);
  font: 600 16px -apple-system, 'Segoe UI', sans-serif; text-shadow: 0 1px 2px rgba(0,0,0,.35); }
.status .t { position: absolute; left: 38px; top: 15px; }
.status .bat { position: absolute; right: 26px; top: 18px; width: 26px; height: 12px; border: 1.6px solid currentColor; border-radius: 4px; }
.status .bat::after { content: ''; position: absolute; left: 1.5px; top: 1.5px; width: 17px; height: 6px; background: currentColor; border-radius: 1.5px; }
.status .sig { position: absolute; right: 62px; top: 18px; width: 18px; height: 12px;
  background: linear-gradient(90deg, currentColor 0 3px, transparent 3px 5px, currentColor 5px 8px, transparent 8px 10px, currentColor 10px 13px, transparent 13px 15px, currentColor 15px 18px);
  clip-path: polygon(0 75%, 18% 75%, 18% 55%, 45% 55%, 45% 30%, 72% 30%, 72% 0, 100% 0, 100% 100%, 0 100%); }
/* 3D material: thick ink outline, gloss on top, darker lower half, soft shadow */
.mat { position: absolute; border: 3px solid var(--ink); border-radius: 16px;
  background: linear-gradient(180deg, var(--c1) 0%, var(--c1) 46%, var(--c2) 56%, var(--c2) 100%);
  box-shadow: inset 0 -5px 0 var(--c3), inset 0 2px 0 rgba(255,255,255,.45), 0 4px 0 var(--ink), 0 9px 12px rgba(0,0,0,.28); }
.mat::before { content: ''; position: absolute; left: 7px; right: 7px; top: 3px; height: 34%; border-radius: 10px 10px 8px 8px;
  background: linear-gradient(180deg, rgba(255,255,255,.75), rgba(255,255,255,.12)); pointer-events: none; }
.mat.pressed { transform: translateY(5px); filter: brightness(.86) saturate(1.1);
  background: linear-gradient(180deg, var(--c2) 0%, var(--c2) 52%, var(--c1) 100%);
  box-shadow: inset 0 4px 0 rgba(0,0,0,.28), inset 0 -2px 0 rgba(255,255,255,.25), 0 0 0 var(--ink); }
.mat.pressed::before { opacity: 0; }
.green { --c1: #8FE53F; --c2: #46BE1E; --c3: #2C8C12; }
.red   { --c1: #FF7D63; --c2: #E5392D; --c3: #AC1F18; }
.acc   { --c1: var(--acc1); --c2: var(--acc2); --c3: var(--acc3); }
.sec   { --c1: var(--sec1); --c2: var(--sec2); --c3: var(--sec3); }
.rib   { --c1: var(--rib1); --c2: var(--rib2); --c3: var(--rib3); }
.gray  { --c1: #C9D2D8; --c2: #9AA8B2; --c3: #75838D; }
.btn { display: flex; align-items: center; justify-content: center; font-size: 22px; line-height: 1; }
.btn > span { position: relative; top: 2px; }
.sec.btn > span.dark { color: var(--sectext); text-shadow: none; }
/* panel */
.panel { position: absolute; border: 3px solid var(--ink); border-radius: 24px;
  background: linear-gradient(180deg, var(--panel1), var(--panel2));
  box-shadow: inset 0 3px 0 rgba(255,255,255,.45), inset 0 -4px 0 rgba(0,0,0,.12), 0 5px 0 var(--ink), 0 14px 24px rgba(0,0,0,.35); }
.inner { position: absolute; border-radius: 16px; background: var(--card);
  border: 2.5px solid var(--ink); box-shadow: inset 0 3px 0 rgba(0,0,0,.08); }
.ribbon { position: absolute; height: 52px; border-radius: 16px; display: flex; align-items: center; justify-content: center; font-size: 28px; }
.close { position: absolute; width: 46px; height: 46px; border-radius: 50%; }
.close svg, .plus svg { position: absolute; left: 50%; top: 50%; transform: translate(-50%, -46%); }
.close::before { border-radius: 50% 50% 40% 40%; left: 7px; right: 7px; }
/* top bar */
.avatar { position: absolute; border: 3px solid var(--ink); border-radius: 15px; overflow: hidden;
  background: linear-gradient(180deg, #FFFFFF, #E6EEF2); box-shadow: 0 4px 0 var(--ink), 0 8px 10px rgba(0,0,0,.25); }
.avatar::after { content: ''; position: absolute; inset: 0; border-radius: 11px; box-shadow: inset 0 0 0 3px var(--ring), inset 0 0 0 5px rgba(255,255,255,.6); }
.avatar img { position: absolute; left: 0; top: 0; width: 100%; height: 100%; object-fit: cover; }
.pill { position: absolute; height: 38px; border: 3px solid var(--ink); border-radius: 19px; background: var(--pill);
  box-shadow: inset 0 -4px 0 rgba(0,0,0,.10), 0 3px 0 var(--ink), 0 7px 9px rgba(0,0,0,.22);
  display: flex; align-items: center; justify-content: flex-end; padding-right: 16px; font-size: 22px; color: var(--pilltext); }
.pill > span { position: relative; top: 2px; }
.coin { position: absolute; filter: drop-shadow(0 3px 0 var(--ink)) drop-shadow(0 5px 5px rgba(0,0,0,.2)); }
.plus { position: absolute; width: 24px; height: 24px; border-width: 2.5px; border-radius: 8px; }
.plus::before { left: 3px; right: 3px; top: 2px; border-radius: 5px; }
.gear { position: absolute; width: 50px; height: 50px; border-radius: 15px; }
/* tab bar */
.tabbar { position: absolute; left: 0; right: 0; bottom: 0; height: 100px; z-index: 20;
  background: linear-gradient(180deg, var(--bar1), var(--bar2)); border-top: 3px solid var(--ink); box-shadow: inset 0 2px 0 var(--bartop), 0 -4px 12px rgba(0,0,0,.25); }
.tab { position: absolute; top: 3px; height: 62px; display: flex; align-items: center; justify-content: center; }
.tab img { width: 50px; height: 44px; object-fit: contain; filter: drop-shadow(0 2px 0 rgba(0,0,0,.35)); }
.div { position: absolute; top: 15px; height: 40px; width: 2px; background: var(--barline); border-radius: 1px; }
.seltab { position: absolute; z-index: 25; bottom: 0; border: 3px solid var(--ink); border-bottom: none; border-radius: 18px 18px 0 0;
  background: linear-gradient(180deg, var(--sel1), var(--sel2)); box-shadow: inset 0 0 0 3px var(--selring), inset 0 6px 0 rgba(255,255,255,.7), 0 -3px 10px rgba(0,0,0,.25); }
.seltab img { position: absolute; left: 50%; transform: translateX(-50%); object-fit: contain; filter: drop-shadow(0 3px 0 rgba(0,0,0,.3)); }
.seltab .lab { position: absolute; left: 0; right: 0; text-align: center; font-size: 15px; color: var(--seltext); }
.home-ind { position: absolute; left: 50%; bottom: 8px; width: 134px; height: 5px; margin-left: -67px; border-radius: 3px; background: rgba(0,0,0,.75); z-index: 40; }
/* page */
.pagebg { position: absolute; inset: 0; }
.ptitle { position: absolute; left: 0; right: 0; text-align: center; font-size: 34px; }
.cap { position: absolute; font-size: 14px; color: var(--captext); letter-spacing: .2px; }
.txt { position: absolute; }
.track { position: absolute; border-radius: 10px; background: var(--track); border: 2.5px solid var(--ink); box-shadow: inset 0 3px 0 var(--trackin); overflow: hidden; }
.fill { position: absolute; left: 0; top: 0; bottom: 0; border-radius: 8px; background: linear-gradient(180deg, #A4EE5C 0%, #A4EE5C 45%, #4CC322 55%, #4CC322 100%); box-shadow: inset 0 -2px 0 #2C8C12; }
.fill::before { content: ''; position: absolute; left: 4px; right: 4px; top: 2px; height: 30%; border-radius: 4px; background: rgba(255,255,255,.55); }
.tracktxt { position: absolute; left: 0; right: 0; text-align: center; font-size: 13px; line-height: 1; }
.card { position: absolute; border-radius: 18px; background: linear-gradient(180deg, var(--card), var(--card2)); border: 3px solid var(--ink);
  box-shadow: inset 0 2px 0 rgba(255,255,255,.7), 0 4px 0 var(--ink), 0 8px 10px rgba(0,0,0,.2); }
.dim { position: absolute; inset: 0; background: rgba(4,14,26,.62); z-index: 30; }
.chip { position: absolute; display: flex; align-items: center; gap: 3px; font-size: 16px; }
.chip img { width: 22px; height: 22px; }
.badge { position: absolute; width: 26px; height: 26px; border-radius: 50%; border: 2.5px solid var(--ink); background: linear-gradient(180deg, #FF7D63 0%, #FF7D63 46%, #E5392D 56%);
  color: #fff; font-size: 15px; display: flex; align-items: center; justify-content: center; box-shadow: 0 2px 0 var(--ink); }
.badge span { position: relative; top: 1.5px; }
.tick { position: absolute; border-radius: 50%; border: 2.5px solid var(--ink); background: linear-gradient(180deg, #8FE53F 0%, #8FE53F 46%, #46BE1E 56%); box-shadow: 0 2px 0 var(--ink); }
.tick svg { position: absolute; left: 50%; top: 50%; transform: translate(-50%, -45%); }
.toggle { position: absolute; width: 88px; height: 38px; border-radius: 19px; border: 3px solid var(--ink); box-shadow: inset 0 3px 0 rgba(0,0,0,.18), 0 3px 0 var(--ink); }
.toggle.on { background: linear-gradient(180deg, #5DCF2B, #3DB017); }
.toggle.off { background: linear-gradient(180deg, #A9B4BC, #8D99A2); }
.toggle .k { position: absolute; top: 2px; width: 28px; height: 28px; border-radius: 50%; border: 2.5px solid var(--ink); background: linear-gradient(180deg, #FFFFFF 0%, #FFFFFF 50%, #DDE5EA 60%); }
.toggle.on .k { right: 2px; } .toggle.off .k { left: 2px; }
.toggle .w { position: absolute; top: 6px; font-size: 15px; color: #fff; text-shadow: 0 1.5px 0 rgba(0,0,0,.35); }
.toggle.on .w { left: 9px; } .toggle.off .w { right: 7px; }
.field { position: absolute; height: 52px; border-radius: 14px; border: 3px solid var(--ink); background: var(--field);
  box-shadow: inset 0 4px 0 rgba(0,0,0,.10); display: flex; align-items: center; padding-left: 16px; font-size: 22px; color: var(--cardink); }
.field span { position: relative; top: 2px; }
.caret { display: inline-block; width: 2.5px; height: 24px; background: #2C8CFF; margin-left: 2px; position: relative; top: 3px; }
"""

X_SVG = ('<svg width="22" height="22" viewBox="0 0 22 22"><g stroke-linecap="round">'
         '<path d="M5 5 L17 17 M17 5 L5 17" stroke="var(--ink)" stroke-width="8"/>'
         '<path d="M5 5 L17 17 M17 5 L5 17" stroke="#fff" stroke-width="4.2"/></g></svg>')
PLUS_SVG = ('<svg width="16" height="16" viewBox="0 0 16 16"><g stroke-linecap="round">'
            '<path d="M8 3 V13 M3 8 H13" stroke="var(--ink)" stroke-width="6"/>'
            '<path d="M8 3 V13 M3 8 H13" stroke="#fff" stroke-width="3"/></g></svg>')
TICK_SVG = ('<svg width="{w}" height="{w}" viewBox="0 0 20 20"><g stroke-linecap="round" stroke-linejoin="round" fill="none">'
            '<path d="M4.5 10.5 L8.5 14.5 L15.5 6" stroke="var(--ink)" stroke-width="6"/>'
            '<path d="M4.5 10.5 L8.5 14.5 L15.5 6" stroke="#fff" stroke-width="3"/></g></svg>')
GRID = ("<div style='position:relative;width:34px;height:34px'>" + "".join(
    f"<div style='position:absolute;left:{(i % 2) * 18}px;top:{(i // 2) * 18}px;width:16px;height:16px;border-radius:5px;"
    "background:linear-gradient(180deg,#FFF8E6,#F3DDA6);border:2.5px solid var(--ink)'></div>" for i in range(4)) + "</div>")
PENCIL_SVG = ('<svg width="26" height="26" viewBox="0 0 26 26" style="position:absolute;left:50%;top:50%;transform:translate(-50%,-48%)">'
              '<g stroke="var(--ink)" stroke-width="2.4" stroke-linejoin="round"><path d="M5 21 L6.5 15.5 L17.5 4.5 L21.5 8.5 L10.5 19.5 Z" fill="#FFF4DC"/>'
              '<path d="M15 7 L19 11" fill="none"/><path d="M5 21 L6.5 15.5 L10.5 19.5 Z" fill="#F7B52B"/></g></svg>')
GEAR_SVG = ('<svg width="30" height="30" viewBox="0 0 24 24" style="position:absolute;left:50%;top:50%;transform:translate(-50%,-46%)">'
            '<path fill="{fill}" stroke="var(--ink)" stroke-width="1.7" paint-order="stroke" d="M19.14 12.94c.04-.31.06-.63.06-.94s-.02-.63-.06-.94l2.03-1.58a.5.5 0 0 0 .12-.61l-1.92-3.32a.5.5 0 0 0-.6-.22l-2.39.96a7 7 0 0 0-1.63-.94l-.36-2.54A.5.5 0 0 0 13.9 2h-3.84a.5.5 0 0 0-.49.42l-.36 2.54c-.59.24-1.13.56-1.63.94l-2.39-.96a.5.5 0 0 0-.6.22L2.67 8.48a.5.5 0 0 0 .12.61l2.03 1.58c-.04.31-.06.63-.06.94s.02.63.06.94l-2.03 1.58a.5.5 0 0 0-.12.61l1.92 3.32c.13.22.39.31.6.22l2.39-.96c.5.38 1.04.7 1.63.94l.36 2.54c.05.24.25.42.49.42h3.84c.24 0 .44-.18.49-.42l.36-2.54c.59-.24 1.13-.56 1.63-.94l2.39.96c.22.09.47 0 .6-.22l1.92-3.32a.5.5 0 0 0-.12-.61l-2.03-1.58zM12 15.6A3.6 3.6 0 1 1 12 8.4a3.6 3.6 0 0 1 0 7.2z"/></svg>')


def kit_vars(k):
    v = KITS[k]
    keys = ["ink", "panel1", "panel2", "card", "card2", "cardink", "muted", "rib1", "rib2", "rib3", "acc1", "acc2", "acc3",
            "sec1", "sec2", "sec3", "sectext", "bar1", "bar2", "barline", "bartop", "sel1", "sel2", "selring", "seltext",
            "pill", "pilltext", "ring", "captext", "track", "trackin", "field", "status"]
    return ":root{" + ";".join(f"--{x}:{v[x]}" for x in keys) + "}"


def page(k, body):
    return ("<!DOCTYPE html><html lang='tr'><head><meta charset='utf-8'><style>" + CSS.replace("__FONT__", FONT) + kit_vars(k)
            + "</style></head><body>" + body + "</body></html>")


def box(x, y, w, h, extra=""):
    return f"left:{x}px;top:{y}px;width:{w}px;height:{h}px;{extra}"


# ---------------------------------------------------------------- pieces
def status(dark=False):
    return f"<div class='status' style='{'color:#123A4F;text-shadow:none' if dark else ''}'><span class='t'>9:41</span><span class='sig'></span><span class='bat'></span></div>"


def topbar(k, av=None):
    av = av or avatars()[1]
    gear_fill = "#FFFFFF"
    return (f"<div class='avatar' style='{box(14, 52, 56, 56)}'><img src='{av}'></div>"
            f"<div class='pill' style='{box(134, 61, 142, 38)}'><span>2450</span></div>"
            f"<img class='coin' src='{COIN}' style='{box(114, 54, 52, 52)}'>"
            f"<div class='mat green plus' style='{box(100, 89, 23, 23)}'>{PLUS_SVG}</div>"
            f"<div class='mat acc gear' style='{box(326, 55, 50, 50)}'>{GEAR_SVG.format(fill=gear_fill)}</div>")


def tabbar(sel):
    """5 tabs left to right: Tablolar, Başarılar, Ev (middle), Takımlar, Jiggle'lar. Selected ~1.4x wide, rises above the bar."""
    keys = ["collection", "trophy", "home", "teams", "jiggles"]
    names = ["Tablolar", "Başarılar", "Ev", "Takımlar", "Jiggle'lar"]
    unit = 390 / 5.4
    widths = [unit * (1.4 if i == sel else 1) for i in range(5)]
    xs = [sum(widths[:i]) for i in range(5)]
    h = "<div class='tabbar'>"
    for i in range(5):
        if i == sel:
            continue
        src = TAB.get(keys[i])
        icon = f"<img src='{src}'>" if src else "<div style='width:44px;height:44px;border-radius:12px;background:rgba(255,255,255,.3)'></div>"
        h += f"<div class='tab' style='left:{xs[i]:.1f}px;width:{widths[i]:.1f}px'>{icon}</div>"
    for i in range(4):  # dividers between neighbours that are both unselected
        if i == sel or i + 1 == sel:
            continue
        h += f"<div class='div' style='left:{xs[i + 1] - 1:.1f}px'></div>"
    h += "</div>"
    sx = xs[sel] + 1; sw = widths[sel] - 2
    src = TAB.get(keys[sel])
    h += (f"<div class='seltab' style='left:{sx:.1f}px;width:{sw:.1f}px;height:118px'>"
          f"<img src='{src}' style='top:5px;width:66px;height:58px'>"
          f"<div class='lab' style='top:62px'>{names[sel]}</div></div>")
    h += "<div class='home-ind'></div>"
    return h


def ribbon_panel(x, y, w, h, title, close=True):
    rw = min(w - 70, 250)
    s = f"<div class='panel' style='{box(x, y, w, h)}'></div>"
    s += f"<div class='mat rib ribbon' style='{box(x + (w - rw) / 2, y - 24, rw, 52)}'><span class='ol' style='position:relative;top:3px'>{title}</span></div>"
    if close:
        s += f"<div class='mat red close' style='{box(x + w - 34, y - 18, 46, 46)}'>{X_SVG}</div>"
    return s


def home_bg(k, layout):
    if layout == 1:
        bg = (f"<div class='pagebg' style=\"background:url('{CORRIDOR}') center 40%/auto 100% no-repeat, #0E5960\"></div>"
              "<div class='pagebg' style='background:linear-gradient(180deg, rgba(0,0,0,.35) 0%, rgba(0,0,0,0) 16%, rgba(0,0,0,0) 72%, rgba(0,0,0,.25) 100%)'></div>")
    else:
        bg = (f"<div class='pagebg' style=\"background:url('{CORRIDOR}') center 22%/auto 118% no-repeat, #0E5960; filter:saturate(.9)\"></div>"
              "<div class='pagebg' style='background:linear-gradient(180deg, rgba(0,0,0,.35) 0%, rgba(0,0,0,0) 16%, rgba(0,0,0,0) 60%, rgba(0,0,0,.30) 100%)'></div>")
    return bg


def screen_home(k, layout=1):
    b = status() + home_bg(k, layout) + topbar(k)
    if layout == 1:
        b += "<div class='abs' style='left:14px;top:630px;width:146px;height:26px;border-radius:50%;background:radial-gradient(closest-side, rgba(0,0,0,.45), rgba(0,0,0,0))'></div>"
        b += f"<img class='abs' src='{JIGO}' style='{box(-2, 466, 178, 178)};filter:drop-shadow(0 8px 6px rgba(0,0,0,.35))'>"
        b += f"<div class='mat green btn' style='{box(85, 622, 220, 78)};border-radius:22px'><span class='ol' style='font-size:34px'>Bölüm 8</span></div>"
        b += f"<div class='mat acc btn' style='{box(318, 630, 58, 58)}'>{GRID}</div>"
        b += "<div class='txt ol thin' style='left:304px;top:694px;width:86px;text-align:center;font-size:14px'>Bölümler</div>"
    else:
        b += "<div class='abs' style='left:70px;top:612px;width:250px;height:36px;border-radius:50%;background:radial-gradient(closest-side, rgba(0,0,0,.45), rgba(0,0,0,0))'></div>"
        b += f"<img class='abs' src='{STAND['pink']}' style='{box(22, 470, 106, 159)}'>"
        b += f"<img class='abs' src='{STAND['blue']}' style='{box(262, 470, 106, 159)}'>"
        b += f"<img class='abs' src='{JIGO}' style='{box(80, 380, 236, 236)};filter:drop-shadow(0 10px 8px rgba(0,0,0,.35))'>"
        b += f"<div class='mat green btn' style='{box(85, 636, 220, 78)};border-radius:22px'><span class='ol' style='font-size:34px'>Bölüm 8</span></div>"
        b += f"<div class='mat acc btn' style='{box(318, 645, 58, 58)}'>{GRID}</div>"
        b += "<div class='txt ol thin' style='left:304px;top:708px;width:86px;text-align:center;font-size:14px'>Bölümler</div>"
    b += tabbar(2)
    return page(k, b)


def tab_page_bg(k, scene):
    v = KITS[k]
    if v["pagebgimg"]:
        return (f"<div class='pagebg' style=\"background:url('{SCENE[scene]}') center/cover\"></div>"
                f"<div class='pagebg' style='background:{v['page']}'></div>")
    return (f"<div class='pagebg' style='background:{v['page']}'></div>"
            "<div class='pagebg' style='opacity:.22;background:repeating-linear-gradient(135deg, #fff 0 2px, transparent 2px 26px)'></div>")


def screen_modal_base(k):
    return status() + home_bg(k, 1) + topbar(k) + tabbar(2) + "<div class='dim'></div>"


def screen_profile(k):
    av = avatars()
    b = screen_modal_base(k)
    x, y, w, h = 16, 118, 358, 668
    b += "<div style='position:absolute;inset:0;z-index:35'>"
    b += ribbon_panel(x, y, w, h, "Profil")
    # current avatar + name
    b += f"<div class='avatar' style='{box(x + 20, y + 44, 78, 78)}'><img src='{av[1]}'></div>"
    b += f"<div class='field' style='{box(x + 112, y + 56, 222, 54)}'><span>Oyuncu4821</span></div>"
    b += f"<div class='mat acc' style='{box(x + 292, y + 63, 38, 38)};border-radius:11px'>{PENCIL_SVG}</div>"
    # avatar grid 3x3
    gx, gy = x + 18, y + 140
    b += f"<div class='inner' style='{box(gx, gy, w - 36, 330)}'></div>"
    b += f"<div class='txt' style='left:{gx + 16}px;top:{gy + 8}px;font-size:16px;color:var(--cardink)'>Avatar seç</div>"
    cell, gap = 88, 14
    ox = gx + (w - 36 - (3 * cell + 2 * gap)) / 2
    for i in range(9):
        cx = ox + (i % 3) * (cell + gap); cy = gy + 36 + (i // 3) * (cell + gap - 4)
        sel = i == 1
        ring = "box-shadow:0 4px 0 var(--ink),0 0 0 4px #57D02A,0 8px 10px rgba(0,0,0,.25)" if sel else ""
        b += f"<div class='avatar' style='{box(cx, cy, cell, cell - 6)};{ring}'><img src='{av[i]}'></div>"
        if sel:
            b += f"<div class='tick' style='{box(cx + cell - 26, cy + cell - 32, 30, 30)}'>{TICK_SVG.format(w=18)}</div>"
    # stats
    sy = y + 484
    stats = [("%62", "İlk denemede<br>kazanma"), ("7", "En uzun<br>seri"), ("12", "Kurtarılan<br>tablo")]
    sw = (w - 36 - 20) / 3
    for i, (n, t) in enumerate(stats):
        sx = x + 18 + i * (sw + 10)
        b += f"<div class='card' style='{box(sx, sy, sw, 76)};box-shadow:inset 0 2px 0 rgba(255,255,255,.7),0 3px 0 var(--ink)'></div>"
        b += f"<div class='txt' style='left:{sx}px;top:{sy + 5}px;width:{sw}px;text-align:center;font-size:25px;color:var(--cardink)'>{n}</div>"
        b += f"<div class='txt' style='top:{sy + 38}px;left:{sx + 6}px;width:{sw - 12}px;text-align:center;font-size:13px;line-height:14px;color:var(--muted)'>{t}</div>"
    b += f"<div class='mat green btn' style='{box(x + (w - 210) / 2, y + h - 92, 210, 64)};border-radius:20px'><span class='ol' style='font-size:28px'>Kaydet</span></div>"
    b += "</div>"
    return page(k, b)


ACH = [  # (group, name, condition, badge, value, target, state, reward)  names/conditions from Texts.cs; no reward today
    ("Bölümler", "İlk Tablo", "1 bölüm kazan", "first-picture", 1, 1, "tamam", 0),
    ("Bölümler", "Koleksiyoncu", "10 bölüm kazan", "collector", 10, 10, "tamam", 0),
    ("Bölümler", "Müze Sahibi", "40 bölüm kazan", "museum", 12, 40, "devam", 0),
    ("Engeller", "Kont'a Kafa Tut", "7 zor bölümün hepsini kazan", "baron-hat", 0, 7, "yok", 0),
    ("Engeller", "Bomba İmha Uzmanı", "Bombalı 10 bölümü ilk denemede kazan", "bomb", 3, 10, "devam", 0),
    ("Engeller", "Zincir Kıran", "Kazanılan bölümlerde 25 zincirli parça kurtar", "chain", 9, 25, "devam", 0),
    ("Ustalık", "Soğukkanlı", "Kalan süre 3 sn altında kazan", "hourglass", 0, 1, "yok", 0),
    ("Ustalık", "Hatasız", "Hiç sıkışmadan kazan", "flawless", 1, 1, "tamam", 0),
    ("Ustalık", "Hızlı Parmaklar", "10 bölümü en az yarı süre kalırken kazan", "speed", 4, 10, "devam", 0),
]
ACH_REWARD = ("Bölümler", "Koleksiyoncu", "10 bölüm kazan", "collector", 10, 10, "al", 100)  # PM B6 card, only if rewards are added


def ach_card(x, y, w, a):
    grp, name, cond, badge, val, tgt, state, rew = a
    bright = state in ("al", "alindi", "tamam")
    s = f"<div class='card' style='{box(x, y, w, 94)}'></div>"
    filt = "" if bright else "filter:grayscale(1) brightness(1.08) contrast(.75);opacity:.55;"
    s += f"<img class='abs' src='{BADGE[badge]}' style='{box(x + 10, y + 17, 60, 60)};{filt}'>"
    if state == "alindi":
        s += f"<div class='tick' style='{box(x + 50, y + 58, 24, 24)}'>{TICK_SVG.format(w=14)}</div>"
    tc = "var(--cardink)" if state != "yok" else "var(--muted)"
    s += f"<div class='txt' style='left:{x + 80}px;top:{y + 9}px;font-size:18px;color:{tc};white-space:nowrap'>{name}</div>"
    s += f"<div class='txt' style='left:{x + 80}px;top:{y + 34}px;width:{w - 176}px;font-size:12.5px;line-height:13.5px;color:var(--muted)'>{cond}</div>"
    tw = w - 180 if rew else w - 150
    pct = min(1, val / tgt)
    s += f"<div class='track' style='{box(x + 80, y + 66, tw, 18)}'>"
    if pct > 0:
        s += f"<div class='fill' style='width:{max(14, pct * (tw - 5)):.0f}px'></div>"
    s += f"<div class='tracktxt ol thin' style='top:2px;font-size:13px'>{val}/{tgt}</div></div>"
    rx = x + w - 88
    if state == "tamam":
        s += f"<div class='tick' style='{box(x + w - 58, y + 22, 42, 42)}'>{TICK_SVG.format(w=24)}</div>"
    elif not rew:
        pass
    elif state == "al":
        s += f"<div class='chip' style='left:{rx + 14}px;top:{y + 8}px;color:var(--cardink)'><img src='{COIN}'><span style='position:relative;top:2px'>{rew}</span></div>"
        s += f"<div class='mat green btn' style='{box(rx + 4, y + 42, 74, 40)};border-radius:12px'><span class='ol thin' style='font-size:19px'>Al</span></div>"
    elif state == "alindi":
        s += f"<div class='chip' style='left:{rx + 14}px;top:{y + 14}px;color:var(--muted);opacity:.7'><img src='{COIN}' style='filter:grayscale(.6)'><span style='position:relative;top:2px'>{rew}</span></div>"
        s += f"<div class='txt' style='left:{rx}px;top:{y + 52}px;width:84px;text-align:center;font-size:15px;color:#3A9A18'>Alındı</div>"
    else:
        s += f"<div class='chip' style='left:{rx + 14}px;top:{y + 33}px;color:var(--cardink)'><img src='{COIN}'><span style='position:relative;top:2px'>{rew}</span></div>"
    return s


def screen_achievements(k):
    b = status(k == 'B') + tab_page_bg(k, "achievements") + topbar(k)
    b += "<div class='ptitle ol' style='top:120px'>Başarılar</div>"
    b += f"<div class='track' style='{box(40, 172, 310, 24)}'><div class='fill' style='width:{(310 - 5) * 3 / 9:.0f}px'></div><div class='tracktxt ol thin' style='top:4px;font-size:15px'>3/9 başarı</div></div>"
    y = 208
    grp = None
    for a in ACH:
        if a[0] != grp:
            grp = a[0]
            b += f"<div class='txt ol thin' style='left:24px;top:{y + 2}px;font-size:18px'>{grp}</div>"
            y += 32
        b += ach_card(16, y, 358, a)
        y += 106
        if y > 760:
            break
    b += tabbar(1)
    return page(k, b)


def screen_teams(k):
    b = status(k == 'B') + tab_page_bg(k, "jiggles") + topbar(k)
    b += "<div class='ptitle ol' style='top:120px'>Takımlar</div>"
    x, y, w, h = 18, 172, 354, 470
    if TEAMS_ART:
        b += f"<div class='abs' style='{box(x, y, w, h)};border-radius:22px;overflow:hidden;border:3px solid var(--ink);box-shadow:0 5px 0 var(--ink),0 12px 18px rgba(0,0,0,.3);background:url(\"{TEAMS_ART}\") center/cover'></div>"
    else:
        b += (f"<div class='abs' style='{box(x, y, w, h)};border-radius:22px;overflow:hidden;border:3px solid var(--ink);box-shadow:0 5px 0 var(--ink),0 12px 18px rgba(0,0,0,.3);"
              f"background:url(\"{u(HERE.parent / 'ref/sato.png')}\") 30% 9%/250% auto'></div>")
        b += f"<img class='abs' src='{STAND['pink']}' style='{box(40, 400, 110, 165)}'>"
        b += f"<img class='abs' src='{STAND['red']}' style='{box(240, 400, 110, 165)}'>"
        b += f"<img class='abs' src='{JIGO}' style='{box(95, 330, 200, 200)}'>"
    b += f"<div class='mat rib ribbon' style='{box(85, 186, 220, 58)}'><span class='ol' style='position:relative;top:3px;font-size:32px'>Yakında!</span></div>"
    b += (f"<div class='card' style='{box(30, 590, 330, 74)}'></div>"
          f"<div class='txt' style='left:46px;top:602px;width:298px;text-align:center;font-size:18px;line-height:22px;color:var(--cardink)'>Arkadaşlarınla takım kur, tabloları birlikte kurtar.</div>")
    b += tabbar(3)
    return page(k, b)


def screen_settings(k):
    b = screen_modal_base(k)
    x, y, w, h = 20, 170, 350, 470
    b += "<div style='position:absolute;inset:0;z-index:35'>"
    b += ribbon_panel(x, y, w, h, "Ayarlar")
    ix, iy, iw = x + 16, y + 42, w - 32
    b += f"<div class='inner' style='{box(ix, iy, iw, 196)}'></div>"
    items = [("Ses", "sound", True), ("Müzik", "music", False), ("Titreşim", "vibration", True)]
    bw = 88
    gap = (iw - 3 * bw) / 4
    for i, (lab, key, on) in enumerate(items):
        bx = ix + gap + i * (bw + gap)
        b += f"<div class='txt' style='left:{bx - 10}px;top:{iy + 12}px;width:{bw + 20}px;text-align:center;font-size:19px;color:var(--cardink)'>{lab}</div>"
        cls = "green" if on else "gray"
        b += f"<div class='mat {cls} btn' style='{box(bx, iy + 44, bw, bw)};border-radius:20px'><img src='{SYM[key]}' style='width:58px;position:relative;{'' if on else 'opacity:.75'}'></div>"
        if not on:
            b += (f"<svg class='abs' style='left:{bx + 14}px;top:{iy + 58}px' width='60' height='60' viewBox='0 0 60 60'>"
                  "<path d='M8 52 L52 8' stroke='var(--ink)' stroke-width='12' stroke-linecap='round'/>"
                  "<path d='M8 52 L52 8' stroke='#F0402F' stroke-width='7' stroke-linecap='round'/></svg>")
        col = "#3A9A18" if on else "#C8352B"
        b += f"<div class='txt' style='left:{bx - 10}px;top:{iy + 146}px;width:{bw + 20}px;text-align:center;font-size:17px;color:{col}'>{'Açık' if on else 'Kapalı'}</div>"
    # language
    ly = iy + 214
    b += f"<div class='inner' style='{box(ix, ly, iw, 72)}'></div>"
    b += f"<div class='txt' style='left:{ix + 18}px;top:{ly + 22}px;font-size:20px;color:var(--cardink)'>Dil</div>"
    b += f"<div class='mat acc btn' style='{box(ix + 120, ly + 13, 86, 44)};border-radius:13px'><span class='ol thin' style='font-size:19px'>Türkçe</span></div>"
    b += f"<div class='mat sec btn' style='{box(ix + 214, ly + 13, 86, 44)};border-radius:13px;opacity:.9'><span class='dark' style='font-size:19px;color:var(--sectext)'>English</span></div>"
    # links
    by = ly + 96
    b += f"<div class='mat sec btn' style='{box(ix, by, (iw - 12) / 2, 56)};border-radius:16px'><img src='{PRIVACY}' style='width:26px;margin-right:6px;position:relative'><span class='dark' style='font-size:19px;color:var(--sectext)'>Gizlilik</span></div>"
    b += f"<div class='mat sec btn' style='{box(ix + (iw - 12) / 2 + 12, by, (iw - 12) / 2, 56)};border-radius:16px'><img src='{MAIL}' style='width:30px;margin-right:6px;position:relative'><span class='dark' style='font-size:19px;color:var(--sectext)'>Destek</span></div>"
    b += f"<div class='txt' style='left:{x}px;top:{y + h - 34}px;width:{w}px;text-align:center;font-size:13px;color:rgba(255,255,255,.75)'>Sürüm 1.0</div>" if k == "A" else \
         f"<div class='txt' style='left:{x}px;top:{y + h - 34}px;width:{w}px;text-align:center;font-size:13px;color:var(--muted)'>Sürüm 1.0</div>"
    b += "</div>"
    return page(k, b)


def screen_kit(k):
    v = KITS[k]
    b = tab_page_bg(k, "home")
    b += f"<div class='txt ol' style='left:0;top:14px;width:390px;text-align:center;font-size:24px'>UI kiti {v['name']}</div>"
    # 1. name window panel
    x, y, w, h = 30, 86, 330, 212
    b += ribbon_panel(x, y, w, h, "İsmin ne?")
    b += f"<div class='inner' style='{box(x + 16, y + 40, w - 32, 82)}'></div>"
    b += f"<div class='txt' style='left:{x + 30}px;top:{y + 44}px;font-size:14px;color:var(--muted)'>Oyuncu adın:</div>"
    b += f"<div class='field' style='{box(x + 28, y + 64, w - 56, 48)};font-size:20px'><span>Jigo Usta<i class='caret'></i></span></div>"
    b += f"<div class='mat green btn' style='{box(x + (w - 170) / 2, y + 134, 170, 56)};border-radius:18px'><span class='ol' style='font-size:26px'>Devam</span></div>"
    # 2. buttons normal / pressed
    by = 322
    b += f"<div class='cap' style='left:20px;top:{by - 2}px;font-size:13px'>Düğmeler: üstte normal, altta basılı</div>"
    for row, pr in enumerate(("", " pressed")):
        yy = by + 22 + row * 58
        b += f"<div class='mat green btn{pr}' style='{box(20, yy, 110, 48)}'><span class='ol thin' style='font-size:21px'>Oyna</span></div>"
        b += f"<div class='mat sec btn{pr}' style='{box(140, yy, 110, 48)}'><span class='dark' style='font-size:21px;color:var(--sectext)'>Geri</span></div>"
        b += f"<div class='mat red btn{pr}' style='{box(260, yy, 110, 48)}'><span class='ol thin' style='font-size:21px'>Çık</span></div>"
    # 3. pill, avatar frame, badge
    ry = 470
    b += f"<div class='cap' style='left:20px;top:{ry - 2}px;font-size:13px'>Altın hapı · avatar · rozet · kapat</div>"
    b += f"<div class='pill' style='{box(44, ry + 30, 132, 38)}'><span>2450</span></div><img class='coin' src='{COIN}' style='{box(24, ry + 23, 52, 52)}'>"
    b += f"<div class='mat green plus' style='{box(10, ry + 59, 23, 23)}'>{PLUS_SVG}</div>"
    b += f"<div class='avatar' style='{box(196, ry + 22, 56, 56)}'><img src='{avatars()[0]}'></div>"
    b += f"<div class='badge' style='left:236px;top:{ry + 14}px'><span>3</span></div>"
    b += f"<div class='mat acc gear' style='{box(270, ry + 25, 50, 50)}'>{GEAR_SVG.format(fill='#FFFFFF')}</div>"
    b += f"<div class='mat red close' style='{box(330, ry + 27, 46, 46)}'>{X_SVG}</div>"
    # 4. tabs + toggles
    ty = 572
    b += f"<div class='cap' style='left:20px;top:{ty - 2}px;font-size:13px'>Sekme seçili / değil · anahtar açık / kapalı</div>"
    b += (f"<div class='abs' style='{box(20, ty + 22, 168, 62)};border-radius:14px;overflow:hidden;border:3px solid var(--ink);background:linear-gradient(180deg,var(--bar1),var(--bar2))'>"
          f"<div class='seltab' style='left:6px;width:84px;height:56px;bottom:0'><img src='{TAB['trophy']}' style='top:3px;width:38px;height:32px'><div class='lab' style='top:35px;font-size:13px'>Başarılar</div></div>"
          f"<div class='tab' style='left:92px;width:70px;top:4px;height:52px'><img src='{TAB['jiggles']}' style='width:44px'></div></div>")
    b += f"<div class='toggle on' style='left:196px;top:{ty + 34}px'><span class='w'>Açık</span><span class='k'></span></div>"
    b += f"<div class='toggle off' style='left:290px;top:{ty + 34}px'><span class='w' style='font-size:15px'>Kapalı</span><span class='k'></span></div>"
    # 5. progress + list card
    py = 686
    b += f"<div class='track' style='{box(20, py, 350, 24)}'><div class='fill' style='width:{(350 - 5) * .62:.0f}px'></div><div class='tracktxt ol thin' style='top:4px;font-size:15px'>25/40</div></div>"
    b += f"<div class='cap' style='left:20px;top:{py - 20}px;font-size:13px'>Çubuk · kart (ödüllü hâl, PM eklerse)</div>"
    b += ach_card(16, py + 32, 358, ACH_REWARD)
    # Turkish letters
    b += "<div class='txt ol thin' style='left:0;top:822px;width:390px;text-align:center;font-size:15px'>ÇçĞğİıÖöŞşÜü Ücretsiz Değnek Çıkamadı İkisi</div>"
    return page(k, b)


KEYROWS = ["qwertyuıopğü", "asdfghjklşi", "zxcvbnmöç"]


def keyboard(top):
    kw, kh, g = 27.5, 42, 5.0
    h = (f"<div class='abs' style='left:0;top:{top}px;width:390px;height:{844 - top}px;background:#D2D5DB;z-index:36;"
         "font:400 22px -apple-system,\"Segoe UI\",sans-serif;color:#111'>")
    h += "<div class='abs' style='left:0;top:0;width:390px;height:44px;display:flex;justify-content:space-around;align-items:center;font-size:16px;color:#333'><span>Jigo</span><span>\"Jigo Usta\"</span><span>Usta</span></div>"
    def key(x, y, w, t, dark=False, fs=22):
        bg = "#ABB0BA" if dark else "#FFFFFF"
        return (f"<div class='abs' style='left:{x}px;top:{y}px;width:{w}px;height:{kh}px;border-radius:5px;background:{bg};"
                f"box-shadow:0 1px 0 rgba(0,0,0,.35);display:flex;align-items:center;justify-content:center;font-size:{fs}px'>{t}</div>")
    y = 52
    for r, row in enumerate(KEYROWS):
        n = len(row)
        if r < 2:
            w = (390 - 6 - (12 - 1) * g) / 12
            x0 = (390 - (n * w + (n - 1) * g)) / 2
            for i, c in enumerate(row):
                h += key(x0 + i * (w + g), y, w, c)
        else:
            w = (390 - 6 - (12 - 1) * g) / 12
            h += key(3, y, 42, "⇧", True)
            x0 = (390 - (n * w + (n - 1) * g)) / 2
            for i, c in enumerate(row):
                h += key(x0 + i * (w + g), y, w, c)
            h += key(390 - 45, y, 42, "⌫", True)
        y += kh + 12
    h += key(3, y, 44, "123", True, 16) + key(52, y, 44, "☺", True, 18) + key(101, y, 192, "boşluk", False, 16) + key(298, y, 89, "Bitti", True, 16)
    h += "</div>"
    return h


def screen_isim(k):
    b = screen_modal_base(k)
    x, y, w, h = 24, 178, 342, 262
    b += "<div style='position:absolute;inset:0;z-index:35'>"
    b += ribbon_panel(x, y, w, h, "İsmin ne?")
    b += f"<div class='inner' style='{box(x + 16, y + 42, w - 32, 112)}'></div>"
    b += f"<div class='txt' style='left:{x + 32}px;top:{y + 52}px;font-size:16px;color:var(--muted)'>Oyuncu adın:</div>"
    b += f"<div class='field' style='{box(x + 30, y + 80, w - 60, 52)};font-size:22px'><span>Jigo Usta<i class='caret'></i></span></div>"
    b += f"<div class='mat green btn' style='{box(x + (w - 190) / 2, y + 172, 190, 62)};border-radius:20px'><span class='ol' style='font-size:28px'>Devam</span></div>"
    b += "</div>"
    b += keyboard(508)
    return page(k, b)


SCREENS = {
    "ana1": lambda k: screen_home(k, 1),
    "ana2": lambda k: screen_home(k, 2),
    "kit": screen_kit,
    "isim": screen_isim,
    "profil": screen_profile,
    "basarilar": screen_achievements,
    "takimlar": screen_teams,
    "ayarlar": screen_settings,
}


def shoot(html_path, png_path):
    prof = Path(tempfile.gettempdir()) / "pm134-chrome"
    cmd = [CHROME, "--headless=new", "--disable-gpu", "--hide-scrollbars", "--force-device-scale-factor=2",
           "--window-size=390,844", f"--user-data-dir={prof}", "--allow-file-access-from-files",
           "--virtual-time-budget=4000", f"--screenshot={png_path}", html_path.as_uri()]
    r = subprocess.run(cmd, capture_output=True, text=True, timeout=120)
    if not png_path.exists():
        print("FAIL", png_path.name, r.stderr[-400:])


def main():
    HTML.mkdir(parents=True, exist_ok=True)
    want = sys.argv[1:] or list(SCREENS)
    for name in want:
        for k in ("A", "B"):
            hp = HTML / f"{k}_{name}.html"
            hp.write_text(SCREENS[name](k), encoding="utf-8")
            png = OUT / f"{k}_{name}.png"
            if png.exists():
                png.unlink()
            shoot(hp, png)
            print("ok", png.name, png.exists())


if __name__ == "__main__":
    main()
