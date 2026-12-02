using System.Runtime.InteropServices;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* GOREV_DEMO (docs/GOREV_DEMO.md): the CV demo, ?demo=1. The store game's first three levels (DemoPlan); the page
       is a DemoHost (fresh save in memory, cohort demo, no ads, no story film). After level 3 (and on the menu's Play
       once all three are won) the closing card: "Thanks for playing!", "Reverse Solver by Zeyd Tekin", LinkedIn, Menu. */
    public sealed partial class GameRoot
    {
        bool _demo;
        Rect _demoLinkedIn;

        /* Start's first step: the demo's page in place of the real one (and an earlier Play's taken off in the editor,
           where statics live on between Play sessions). */
        void EnterDemo()
        {
            if (Host.Current is DemoHost earlier) Host.Current = earlier.Inner;
            _demo = DemoTaps.On = DemoHost.Requested(Host.Current);
            if (_demo) Host.Current = new DemoHost(Host.Current);
        }

        /* "Thanks for playing!": Jigo, the line under the title, LinkedIn, Menu (the finale's frame and look). */
        void ShowDemoEnd()
        {
            CloseFinale81();
            CancelCardTap(); CloseCard();
            _finale = new GameObject("demo end").transform;
            _finale.SetParent(_world != null ? _world : transform, false);
            int order = CardOrder + 200;
            float k = Mathf.Min(_screen.x / 390, _screen.y / 844), top = (_screen.y - 844 * k) * .5f;
            Vector2 At(float x, float y) => new Vector2(_screen.x * .5f + (x - 195) * k, top + y * k);
            ShapeView.Create(_finale, "shade", _screen * 1.2f, 0, order).Radius(0).Fill(Draw.Rgba(8, 14, 40, .86f)).transform.localPosition = Draw.W(_screen * .5f);
            float cover = Mathf.Max(_screen.x / 390, _screen.y / 844);
            var glow = Art.Place(_finale, "T50/win/win_bg_glow", new Vector2(390, 844) * cover, order + 1);
            if (glow != null) glow.transform.localPosition = Draw.W(_screen * .5f);
            var jigo = Art.Place(_finale, "T50/win/win_jigo_jump", new Vector2(262, 294) * k, order + 3);
            if (jigo != null) jigo.transform.localPosition = Draw.W(At(195, 360));
            TextView.Create(_finale, "title", Lang.T("Thanks for playing!", "Oynadığın için teşekkürler!"), 40 * k, Palette.Cream, order: order + 5)
                .Title3D().FitWidth(340 * k, 22 * k).transform.localPosition = Draw.W(At(195, 150));
            TextView.Create(_finale, "game", "Reverse Solver", 30 * k, Palette.Cream, order: order + 5)
                .Heading(Draw.Hex("#153E75")).FitWidth(330 * k, 14 * k).transform.localPosition = Draw.W(At(195, 556));
            TextView.Create(_finale, "by", Lang.T("by Zeyd Tekin", "Zeyd Tekin"), 20 * k, Palette.Cream, order: order + 5)
                .Heading(TextView.RimTeal).FitWidth(330 * k, 11 * k).transform.localPosition = Draw.W(At(195, 598));
            var linkedInAt = At(195, 690); var linkedInSize = new Vector2(262, 88) * k;
            var menuAt = At(195, 782); var menuSize = new Vector2(200, 64) * k;
            if (Button75.Available)
            {
                _demoLinkedIn = Button75.Main(_finale, linkedInAt, linkedInSize, "LinkedIn", order + 6).Rect;
                _finaleMenu = Button75.Small(_finale, menuAt, menuSize, Lang.T("Menu", "Menü"), order + 6).Rect;
            }
            else
            {
                _demoLinkedIn = new Rect(linkedInAt - linkedInSize / 2, linkedInSize);
                _finaleMenu = new Rect(menuAt - menuSize / 2, menuSize);
            }
            DemoTaps.Mark("linkedin", _demoLinkedIn);
            DemoTaps.Mark("endmenu", _finaleMenu);
            Debug.Log("[demo] end card");
        }

        /* A tap on the closing card: LinkedIn opens in a new tab (the card stays), Menu goes back. */
        bool DemoEndTap(Vector2 pt)
        {
            if (_demoLinkedIn.Contains(pt))
            {
                Haptics.Button();
                string url = DemoPlan.LinkedIn(Host.Current.Query("linkedin"));
                Debug.Log("[demo] linkedin " + url);
                OpenDemoLink(url);
                return true;
            }
            if (_finaleMenu.Contains(pt)) { Haptics.Button(); _demoLinkedIn = default; CloseFinale81(); ShowMenu(); }
            return true;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void RsDemoOpenOnRelease(string url);
#endif

        /* The web: a new tab on the finger's release (Platform/Web/DemoLink.jslib); the editor and test play only log. */
        static void OpenDemoLink(string url)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (!LinkAcici.Holds) { RsDemoOpenOnRelease(url); return; }
#endif
            LinkAcici.Ac(url);
        }
    }
}
