using System.Collections.Generic;
using ReverseSolver.Core;
using UnityEngine;

namespace ReverseSolver.Presentation
{
    /* PM_75: the transitions Zeyd asked back and the slow dive.
         win -> Next     the corridor slides to the next painting (PM_MESAJ_24), then the dive into it
         win -> Menu     the corridor slides to the next painting, then the menu
         menu -> Level N the dive into the menu's painting
       &gecis=yok: no dive (the corridor still slides; menu -> level at once). */
    public sealed partial class GameRoot
    {
        Dive75 _dive75;
        bool _deferNextImage;
        string _deferredImage;

        /* Menu -> level: the camera comes round to face the menu's painting, dives in, the level comes out of it. */
        bool DiveFromMenu75(int index)
        {
            var setup = MenuDiveSetup138(index, true);
            return setup != null && StartDive75(setup, index);
        }

        /* The menu's dive (its setup): `ui` false for PM_138's warm-up (no fader, nothing hidden), which may use the menu
           kept out of sight during a level (`menu`, its world moved by `shiftX` points: taken off again). */
        Dive75.Setup MenuDiveSetup138(int index, bool ui, Screens.Menu menu = null, float shiftX = 0)
        {
            var m = menu ?? _menu;
            // the warm-up: a menu kept before its painting came (built out of sight in a level, the level's picture not in
            // yet either) warms with any texture: only the code and the meshes are warmed
            var picture = m?.PaintingTexture ?? (ui ? null : _board?.Image as Texture2D ?? Texture2D.whiteTexture);
            if (!Dive75.On || m == null || m.Background == null || picture == null || !_p21Lessons) return null;
            var quad = m.PaintingQuad();
            if (quad == null) return null;
            for (int i = 0; i < quad.Length; i++) quad[i].x -= shiftX;
            if (ui) Perf("quad");
            var level = _set.Levels[Mathf.Clamp(index, 0, _set.Levels.Count - 1)];
            var fade = ui ? MenuFader() : null;
            if (ui) Perf("fader");
            var bg = m.Background;
            var setup = new Dive75.Setup
            {
                Cam = _cam, Screen = _screen, Quad = quad, Crop = m.PaintingCrop, Picture = picture,
                // the copies take the wall's own place (the menu's controls above them fade), then rise over everything
                BoardAspect = (float)level.Width / level.Height, Order = bg.sortingOrder - 2, TopOrder = DiveOrder,
                Backdrop = Draw.Hex("#0B2A3A"), FadeUi = fade,
            };
            if (ui) setup.Hide = () => { if (bg != null) bg.enabled = false; if (_menu?.PaintingSprite != null) _menu.PaintingSprite.enabled = false; _menu?.HideRoom(); };
            // PM_78: &gecis=yay: the camera flies Zeyd's path through the menu picture as a 3D diorama first (waiting
            // for Zeyd's approval); otherwise the slow approach straight from the menu's view
            bool mapped = m.ImageMap(out var centre, out float k);
            centre.x -= shiftX;
            setup.Diorama = Dive75.Orbit && mapped ? ArcAssets76.Diorama : null;
            setup.ImageCentre = centre; setup.ImageK = k;
            setup.Seamless = setup.Diorama != null && m.ShowsDiorama;
            if (setup.Diorama == null) setup.Walls.Add(bg);
            else if (setup.Seamless) setup.Order = bg.sortingOrder - 4;   // the room's own place, under the menu's controls
            else setup.Order = bg.sortingOrder + 1;   // over the menu's wall, under its controls: it fades in over the room
            return setup;
        }

        /* PM_93 §2: a level played again from the Collection dives in as from the menu: the pages go to Home at once,
           its frame takes that level's painting, then the dive (the painting not there within 2 s, or no dive: the
           level starts as before). */
        void Replay93(int index)
        {
            if (!PagesOn || _levelsMapOpen) { StartLevel(index); return; }
            if (!_pageBuilt[0]) BuildPage88(0, true);
            _pageAnim = _swipe = false; MenuTabs.Sliding = false;
            ChooseTab88(0);
            _pagePos = 0; PlacePages();
            bool gone = false;
            void Go(Texture2D t)
            {
                if (gone || _mode != Mode.Menu || _diving) return;
                gone = true;
                if (t != null && _menu != null) _menu.SetPainting(t);
                if (t == null || !DiveFromMenu75(index)) StartLevel(index);
            }
            var pic = _images.Get(ImageOf(index), Go);
            if (pic != null) Go(pic);
            else StartCoroutine(Later93(2f, () => Go(null)));
        }

        static System.Collections.IEnumerator Later93(float seconds, System.Action then)
        {
            yield return new WaitForSecondsRealtime(seconds);
            then();
        }

        /* Win -> next: the corridor slides to the next painting; at its end the dive takes over from the corridor. */
        bool CorridorToNext75()
        {
            if (!_p21Lessons || _board == null || _index + 1 >= _set.Levels.Count) return false;
            int next = _index + 1;
            var won = _board.Image as Texture2D;
            CorridorTransition c = null;
            var nextPic = _images.Get(ImageOf(next), t => { if (c != null) c.SetNext(t); });
            c = CorridorTransition.Play(_screen, CorridorOrder, won, nextPic, () =>
            {
                _corridor = null;
                if (!Dive75.On) { StartLevel(next); GecisDone136(.6f); return; }
                var tex = c.NextTexture;
                var quad = c.NextQuad();
                var level = _set.Levels[next];
                var setup = new Dive75.Setup
                {
                    Cam = _cam, Screen = _screen, Quad = quad, Crop = c.NextCrop, Picture = tex,
                    BoardAspect = (float)level.Width / level.Height, Order = DiveOrder, TopOrder = DiveOrder,
                    Backdrop = new Color(.09f, .07f, .06f, 1),
                };
                setup.Walls.Add(c.Strip);
                // PM_77: the old slide (PM_MESAJ_24, 3 s) ends with the next painting nearly square on: no arc, the
                // approach starts from there (its last slight perspective eases out on the way in)
                if (tex == null || quad == null || !StartDive75(setup, next)) { StartLevel(next); GecisDone136(.6f); return; }
                c.DestroyNow();
            }, handoff: Dive75.On);
            if (c == null) return false;
            _corridor = c;
            return true;
        }

        /* Win -> menu: the corridor slides to the next painting, the menu fades in under it (PM_MESAJ_24). */
        bool CorridorToMenu75()
        {
            if (!_p21Lessons || _board == null || _index + 1 >= _set.Levels.Count) return false;
            int next = _index + 1;
            CorridorTransition c = null;
            var nextPic = _images.Get(ImageOf(next), t => { if (c != null) c.SetNext(t); });
            // PM_77: the old corridor, then the menu as it was (no entrance animation over the corridor's fade)
            c = CorridorTransition.Play(_screen, CorridorOrder, _board.Image as Texture2D, nextPic, () => { _corridor = null; _menuEnterQuiet = true; ShowMenu(); });
            if (c == null) return false;
            _corridor = c;
            return true;
        }

        bool StartDive75(Dive75.Setup setup, int index)
        {
            _diving = true;
            Transform card = null;
            float top = 0, bottom = 0;
            Transform hud = null, bar = null;
            setup.Build = () =>
            {
                _deferNextImage = true;
                try { using (Cost136.Of("dive.build")) FinishLevel138(index); } finally { _deferNextImage = false; }
                if (_board == null || _hud == null || _bar == null) return null;
                _board.SkipDeal();
                hud = _hud.Root; bar = _bar.Root;
                top = Hud54.TopBottom(_screen, _safe.y) + 20; bottom = _screen.y - Hud54.BottomTop(_screen, _safe.w) + 20;
                card = _card?.Root;
                if (card != null) card.gameObject.SetActive(false);
                return _board;
            };
            setup.Prebuild = () => PrebuildLevel138(index);   // PM_138 §1
            setup.Slide = k =>
            {
                if (hud != null) hud.localPosition = Draw.W(0, -top * (1 - k));
                if (bar != null) bar.localPosition = Draw.W(0, bottom * (1 - k));
            };
            setup.Done = () =>
            {
                _diving = false; _dive75 = null;
                GecisDone136();   // PM_136 (a): the level is on screen
                if (card != null) card.gameObject.SetActive(true);
                if (_deferredImage != null) { _images.Get(_deferredImage); _deferredImage = null; }
            };
            Perf("setup");
            _dive75 = Dive75.Run(setup);
            Perf("run");
            return true;
        }

        /* The menu's own controls (everything but the wall and its painting) fade with the first turn of the camera. */
        /* PM_137: kept with the menu (MenuKeep137), which undoes it while the level is played; the menu's entrance, if
           it is still running, ends first (its alphas are the ones the fade keeps). */
        System.Action<float> MenuFader()
        {
            Tweens.Finish(_menu.Root);
            var fade = new MenuFade137(_world, _menu.Background, _menu.PaintingSprite);
            _menuFade137 = fade;
            return fade.Set;
        }
    }
}
