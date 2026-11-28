using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ReverseSolver.Core;
using ReverseSolver.Core.Json;

namespace ReverseSolver.Generation
{
    /* PM_117 §3: what the Model v3 window shows for one level, the same sums as Tools/model:
         formulas   rsmodel/levelfeat.py design_features + formula_inputs, the fitted models in
                    Generation/Data/formula_v3.json (a copy of Tools/model/out/formula_models.json)
         bot        BotV3, 400 games (win, bomb / time loss, near escape, aha a game, ezber)
         calibrated sg(a + b lg(win)), a and b from Tools/model/out/sim_cv_levels.csv (predict_sl100.py)
         reward     rsmodel/generator.py reward with REWARD_V3 (the target is a gate)
         time       the simple formula solved for the timer that gives a target first-try win rate (the Excel sheet) */
    public sealed class ModelV3Report
    {
        public string LevelId;
        public int Slot, Pieces, Timer, Bombs, Locks, Chains, Walls, FuseMin, SlackMin;
        public double Basit, Engelli, Detayli, SimKal, Topluluk;
        public BotV3Result Bot;
        public double OpenMean, NarrowFrac;
        public double Target, Reward;
        public Dictionary<string, double> Terms = new Dictionary<string, double>();
        public double BandLow, BandHigh;
        public string Role;
    }

    public static class ModelV3
    {
        public const string FormulaPath = "Assets/_Game/Generation/Data/formula_v3.json";
        public const double CalA = 0.2050130680465188, CalB = 0.6745599225305167;   // predict_sl100.py's sim_cv 'aug' means

        public sealed class Formula { public double B0; public Dictionary<string, double> B = new Dictionary<string, double>(); }

        public static Dictionary<string, Formula> LoadFormulas(string path = FormulaPath)
        {
            var root = JsonReader.Parse(File.ReadAllText(path));
            var d = new Dictionary<string, Formula>();
            foreach (var kv in root.Members)
            {
                var f = new Formula();
                kv.Value.TryGet("b0", out var b0); f.B0 = b0.AsNumber;
                kv.Value.TryGet("b", out var b);
                foreach (var m in b.Members) f.B[m.Key] = m.Value.AsNumber;
                d[kv.Key] = f;
            }
            return d;
        }

        static double Sg(double z) => 1 / (1 + Math.Exp(-z));
        static double Lg(double p) => Math.Log((p + 0.02) / (1.02 - p));

        /* levelfeat.py formula_inputs from the level's counts (slack: fuse minus the bomb's dig plan at the start). */
        public static Dictionary<string, double> Inputs(int pieces, double timer, int bombs, int slackMin, int fuseMin, int locks, int chains, int walls)
        {
            bool hb = bombs > 0;
            double sik = hb ? Math.Exp(-Math.Max(slackMin, 0) / 2.0) : 0;
            return new Dictionary<string, double>
            {
                ["bomba_sikiligi"] = sik,
                ["erken_bomba"] = hb ? 1 - (double)fuseMin / pieces : 0,
                ["sure_bollugu"] = Math.Log(timer / pieces),
                ["kilit"] = locks / 4.0, ["zincir"] = chains / 4.0, ["duvar"] = walls / 4.0,
                ["bomba_x_kilit"] = sik * (locks > 0 ? 1 : 0),
                ["bomba_x_zincir"] = sik * (chains > 0 ? 1 : 0),
                ["engel_x_sure"] = (locks + chains + walls) / 4.0 * Math.Max(0, -Math.Log(timer / pieces / 2.5)),
            };
        }

        public static double Predict(Formula f, Dictionary<string, double> x) => Sg(f.B0 + f.B.Sum(kv => kv.Value * x[kv.Key]));

        /* The simple formula solved for the timer (make_excel.py "gereken süre"). */
        public static double RequiredTimer(Formula basit, double target, int pieces, int bombs, int slackMin, int fuseMin)
        {
            target = Math.Min(Math.Max(target, 0.01), 0.99);
            bool hb = bombs > 0;
            double sik = hb ? Math.Exp(-Math.Max(slackMin, 0) / 2.0) : 0, erken = hb ? 1 - (double)fuseMin / pieces : 0;
            double back = Math.Log(target / (1 - target)) - basit.B0 - basit.B["bomba_sikiligi"] * sik - basit.B["erken_bomba"] * erken;
            return pieces * Math.Exp(back / basit.B["sure_bollugu"]);
        }

        /* hedef.py bant: the soft launch's first-try win band for a role and slot. */
        public static (double lo, double hi) Band(string role, int slot)
        {
            switch (role)
            {
                case "guide": case "learn": case "lesson": return (0.90, 1.00);
                case "hard": return (0.35, 0.50);
                case "veryhard": return (0.20, 0.30);
                case "breather": return (0.85, 1.00);
            }
            double t = Math.Min(Math.Max((slot - 20) / 80.0, 0), 1);
            return (Math.Round(0.75 - 0.10 * t, 3), Math.Round(0.85 - 0.10 * t, 3));
        }

        /* levelfeat.py design_features' random player (bombs off): mean open pieces and the share of narrow moments. */
        public static (double openMean, double narrowFrac) RandomPlay(BotV3Level lv, int games = 120, int seed = 0)
        {
            var rng = new Random(seed);
            long opensSum = 0, opensN = 0; double narrowSum = 0;
            for (int g = 0; g < games; g++)
            {
                var s = new FastState(lv.O);
                int nar = 0;
                while (s.PresentCount > 0)
                {
                    var o = s.AvailableList();
                    if (o.Count == 0) break;
                    opensSum += o.Count; opensN++;
                    if (o.Count <= 2) nar++;
                    s.Remove(o[rng.Next(o.Count)]);
                }
                narrowSum += nar;
            }
            return (opensN > 0 ? (double)opensSum / opensN : 1, narrowSum / games / lv.N);
        }

        /* generator.py reward, REWARD_V3 weights (hedef 3, yakın kaçış 2, az kalmıştı 1, aha 1.5, erken ölüm 2, ezber 1.5,
           sıkıcı 1); the fun terms count only as far as the win rate is on target. */
        public static double Reward(BotV3Result st, double openMean, double narrowFrac, double target, Dictionary<string, double> terms)
        {
            double hit = Math.Exp(-Math.Pow((st.Win - target) / 0.08, 2));
            double bored = Math.Max(0, 1 - narrowFrac * 4) * (openMean > 6 ? 1.0 : 0.5);
            terms.Clear();
            terms["hedef"] = 3.0 * hit;
            terms["yakin_kacis"] = 2.0 * Math.Min(st.NearWin / 0.15, 1.0) * hit;
            terms["az_kalmisti"] = 1.0 * Math.Min(st.NearLoss / 0.15, 1.0) * hit;
            terms["aha"] = 1.5 * Math.Min(st.Aha / 3.0, 1.0) * hit;
            terms["erken_olum"] = -2.0 * st.EarlyLoss * (1 - st.Win);
            terms["ezber"] = -1.5 * st.DeathConc * (1 - st.Win);
            terms["sikici"] = -1.0 * bored;
            return terms.Values.Sum();
        }

        /* slot: the player's experience for the bot (rsmodel/policy.py augment; 0 = the level's own number). Model v3's
           generator scored its trial levels (gen1) at slot 30. */
        public static ModelV3Report Measure(LevelData l, BotV3Params par, Dictionary<string, Formula> formulas, int games = 400, double target = -1, int slot = 0)
        {
            var lv = new BotV3Level(l);
            var r = new ModelV3Report
            {
                LevelId = l.Id, Pieces = lv.N, Timer = l.TimerSeconds, Bombs = l.Bombs.Count,
                Locks = l.Nails.Count, Chains = l.Pieces.Count(p => p.Length > 1), Walls = l.Sealed.Values.Sum(v => v.Length),
                Role = l.Role,
            };
            // slack and the earliest fuse at the start (bomb_need on a fresh session)
            r.FuseMin = r.Bombs > 0 ? l.Bombs.Values.Min() : lv.N;
            r.SlackMin = 99;
            foreach (int b in lv.BombOrder)
            {
                ulong m = lv.Plan[b];
                int need = BotV3Level.Pop(m), wait = 0;
                for (ulong mm = m & ~(1UL << b); mm != 0; mm &= mm - 1) wait = Math.Max(wait, l.Nails.TryGetValue(BotV3Level.Tz(mm), out var nv) ? nv : 0);
                r.SlackMin = Math.Min(r.SlackMin, l.Bombs[b] - Math.Max(need, wait + 1));
            }
            var x = Inputs(r.Pieces, r.Timer, r.Bombs, r.SlackMin, r.FuseMin, r.Locks, r.Chains, r.Walls);
            r.Basit = Predict(formulas["basit"], x);
            r.Engelli = Predict(formulas["engelli"], x);
            r.Detayli = Predict(formulas["detayli"], x);
            int own = l.Number > 0 ? l.Number : 1;
            r.Slot = slot > 0 ? slot : own;
            r.Bot = BotV3.Simulate(lv, par, games, seed: 1, slot: r.Slot);
            r.SimKal = Sg(CalA + CalB * Lg(r.Bot.Win));
            r.Topluluk = 0.5 * r.Basit + 0.5 * r.SimKal;
            (r.OpenMean, r.NarrowFrac) = RandomPlay(lv);
            (r.BandLow, r.BandHigh) = Band(l.Role, own);
            r.Target = target >= 0 ? target : (r.BandLow + Math.Min(r.BandHigh, 1.0)) / 2;
            r.Reward = Reward(r.Bot, r.OpenMean, r.NarrowFrac, r.Target, r.Terms);
            return r;
        }
    }
}
