using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ReverseSolver.Core;
using ReverseSolver.Generation;
using UnityEditor;
using UnityEngine;

namespace ReverseSolver.EditorTools
{
    /* PM_117 §3: Reverse Solver → Model v3. For the chosen level: the simple and detailed formulas, BotV3's 400 games
       (win, bomb / time loss, near escape, aha a game, ezber), the calibrated bot, the reward terms (v3: the target is a
       gate) and, for a target first-try win rate, the timer the simple formula asks for. Reads only; writes nothing. */
    public sealed class ModelV3Window : EditorWindow
    {
        static readonly string[] Sets = { "sl100.json", "redesign.json", "gen1.json", "levels.json" };
        int _set, _level, _games = 400, _slot;
        float _target = -1;
        LevelSet _levels;
        ModelV3Report _r;
        string _error;
        Vector2 _scroll;

        [MenuItem("Reverse Solver/Model v3")]
        public static void Open() => GetWindow<ModelV3Window>("Model v3").minSize = new Vector2(420, 560);

        void OnEnable() => Load();

        void Load()
        {
            try { _levels = LevelParser.Parse(File.ReadAllText("Assets/_Game/Levels/" + Sets[_set])); _error = null; }
            catch (Exception e) { _levels = null; _error = e.Message; }
            _level = Mathf.Clamp(_level, 0, Math.Max(0, (_levels?.Levels.Count ?? 1) - 1));
            _r = null;
        }

        public void Measure()
        {
            if (_levels == null) return;
            var l = _levels.Levels[_level];
            _r = ModelV3.Measure(l, BotV3Params.Load(), ModelV3.LoadFormulas(), _games, _target, _slot);
            if (_target < 0) _target = (float)_r.Target;
            Repaint();
        }

        public void Select(int set, int level, int slot = 0) { _set = set; Load(); _level = level; _slot = slot; }

        void OnGUI()
        {
            EditorGUI.BeginChangeCheck();
            _set = EditorGUILayout.Popup("Set", _set, Sets);
            if (EditorGUI.EndChangeCheck()) Load();
            if (_error != null) { EditorGUILayout.HelpBox(_error, MessageType.Error); return; }
            var names = _levels.Levels.Select((l, i) => $"{i + 1}. {l.Id} ({l.Role ?? "-"})").ToArray();
            int was = _level;
            _level = EditorGUILayout.Popup("Bölüm", _level, names);
            if (_level != was) { _r = null; _target = -1; }
            _games = EditorGUILayout.IntSlider("Bot oyunu", _games, 100, 2000);
            _slot = EditorGUILayout.IntSlider(new GUIContent("Deneyim (slot, 0 = bölüm no)", "Botun oyun deneyimi: kaçıncı bölümdeki oyuncu gibi oynasın. Model v3 üreticisi gen1'i 30 ile ölçtü."), _slot, 0, 40);
            if (GUILayout.Button("Ölç", GUILayout.Height(26))) Measure();
            if (_r == null) { EditorGUILayout.HelpBox("Bölümü seç, Ölç'e bas (400 oyun ~1 sn).", MessageType.Info); return; }

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            Head($"{_r.LevelId}: {_r.Pieces} parça, {_r.Timer} sn, bomba {_r.Bombs}, kilit {_r.Locks}, zincir {_r.Chains}, duvar {_r.Walls}");
            Row("En dar bomba payı / en erken fitil", _r.Bombs > 0 ? $"{_r.SlackMin} / {_r.FuseMin}" : "-");
            Row("Hedef bant (rol)", $"%{_r.BandLow * 100:0}–{Math.Min(_r.BandHigh, 1) * 100:0} ({_r.Role ?? "normal"})");

            Head("İlk deneme kazanma (ortalama oyuncu)");
            Row("Basit formül", Pct(_r.Basit));
            Row("Detaylı formül", Pct(_r.Detayli));
            Row("Bot (ham)", Pct(_r.Bot.Win));
            Row("Bot (kalibre)", Pct(_r.SimKal));
            Row("Topluluk (basit + kalibre bot)", Pct(_r.Topluluk));

            Head($"BotV3, {_r.Bot.Games} oyun, deneyim {_r.Slot}");
            Row("Bombadan kayıp", Pct(_r.Bot.Bomb));
            Row("Süreden kayıp", Pct(_r.Bot.Time));
            Row("Yakın kaçış (son %15 sürede kazanma)", Pct(_r.Bot.NearWin));
            Row("Az kalmıştı (sona yakın kayıp)", Pct(_r.Bot.NearLoss));
            Row("Aha / oyun", _r.Bot.Aha.ToString("0.00"));
            Row("Ezber (kayıplar aynı hamlede)", _r.Bot.DeathConc.ToString("0.00"));
            Row("Erken ölüm (kayıpların ilk çeyrekte payı)", Pct(_r.Bot.EarlyLoss));

            Head("Ödül (v3: hedef bir kapı)");
            EditorGUI.BeginChangeCheck();
            _target = EditorGUILayout.Slider("Hedef kazanma", _target, 0.05f, 0.99f);
            if (EditorGUI.EndChangeCheck())
                _r.Reward = ModelV3.Reward(_r.Bot, _r.OpenMean, _r.NarrowFrac, _target, _r.Terms);
            foreach (var kv in _r.Terms) Row("  " + kv.Key, kv.Value.ToString("+0.00;-0.00;0.00"));
            Row("Toplam ödül", _r.Reward.ToString("0.00"));
            var basit = ModelV3.LoadFormulas()["basit"];
            Row("Bu hedef için gereken süre (basit formül)",
                $"{ModelV3.RequiredTimer(basit, _target, _r.Pieces, _r.Bombs, _r.SlackMin, _r.FuseMin):0} sn (şimdi {_r.Timer})");
            EditorGUILayout.EndScrollView();
        }

        /* Batch: gen1's six levels as the window shows them, at their own slot and at the generator's slot 30
           ([modelv3] lines; Tools/unity_batch.sh method ReverseSolver.EditorTools.ModelV3Window.Gen1Report). */
        public static void Gen1Report()
        {
            var par = BotV3Params.Load(); var f = ModelV3.LoadFormulas();
            foreach (var l in LevelParser.Parse(File.ReadAllText("Assets/_Game/Levels/gen1.json")).Levels)
                foreach (int slot in new[] { 0, 30 })
                {
                    var r = ModelV3.Measure(l, par, f, 400, 0.40, slot);
                    Debug.Log($"[modelv3] {r.LevelId} slot {r.Slot}: basit {r.Basit:0.00} detayli {r.Detayli:0.00} bot {r.Bot.Win:0.00} kal {r.SimKal:0.00} " +
                              $"bomba {r.Bot.Bomb:0.00} sure {r.Bot.Time:0.00} yakin {r.Bot.NearWin:0.00} aha {r.Bot.Aha:0.0} ezber {r.Bot.DeathConc:0.00} " +
                              $"odul {r.Reward:0.00} gereken_sure(%40) {ModelV3.RequiredTimer(f["basit"], 0.40, r.Pieces, r.Bombs, r.SlackMin, r.FuseMin):0} timer {r.Timer}");
                }
        }

        static string Pct(double p) => $"%{p * 100:0.0}";
        static void Head(string s) { EditorGUILayout.Space(6); EditorGUILayout.LabelField(s, EditorStyles.boldLabel); }
        static void Row(string k, string v) => EditorGUILayout.LabelField(k, v);

        /* For the report: Unity with a screen (not -batchmode), -executeMethod ReverseSolver.EditorTools.ModelV3Window.Shot
           -rsOut <png>: opens the window on gen1's GEN04, measures, waits for a few repaints, saves its pixels, quits. */
        public static void Shot()
        {
            var args = Environment.GetCommandLineArgs();
            string outPng = "docs/model/pm117_model_v3_pencere.png";
            for (int i = 0; i < args.Length - 1; i++) if (args[i] == "-rsOut") outPng = args[i + 1];
            var w = GetWindow<ModelV3Window>("Model v3");
            w.position = new Rect(60, 40, 460, 640);
            w.Select(2, 3, 30);
            w.Measure();
            int frames = 0;
            EditorApplication.CallbackFunction tick = null;
            tick = () =>
            {
                w.Repaint();
                if (++frames < 60) return;
                EditorApplication.update -= tick;
                var p = w.position;
                float k = EditorGUIUtility.pixelsPerPoint;
                Debug.Log($"[modelv3] window {p} pixelsPerPoint {k} screen {Screen.currentResolution}");
                var px = UnityEditorInternal.InternalEditorUtility.ReadScreenPixel(new Vector2(p.x * k, p.y * k), (int)(p.width * k), (int)(p.height * k));
                var tex = new Texture2D((int)(p.width * k), (int)(p.height * k), TextureFormat.RGB24, false);
                tex.SetPixels(px); tex.Apply();
                File.WriteAllBytes(outPng, tex.EncodeToPNG());
                Debug.Log("[modelv3] shot " + outPng);
                EditorApplication.Exit(0);
            };
            EditorApplication.update += tick;
        }
    }
}
