using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ReverseSolver.Core;
using ReverseSolver.Core.Json;

namespace ReverseSolver.Generation
{
    /* PM_117: Model v3's learned human bot (Tools/model, docs/model/EGITIM_GUNLUGU.md), ported one to one from Python:
         choice  softmax(beta * w.f) over the open pieces; f = 12 candidate features (rsmodel/features.py step_features)
                 + 5 experience terms (rsmodel/policy.py augment, slot capped at 40)
         time    each exit after the first: log-normal, mu = b0 + b.ctx + speed (rsmodel/sim.py Bot.step_ms)
         players beta = exp(beta_mu + beta_sd N), speed = speed_sd N
       The game rules are FastState's (GameSession's order: remove, nails, valve, fuses); the corridor sets as bit masks
       answer the "what if" questions (unlock, the bomb dig plan). Weights from Generation/Data (policy_v3.json,
       time_v3.json: copies of Tools/model/out/policy_aug_final.json and time_params.json). Boosters are not modelled. */
    public sealed class BotV3Params
    {
        public const string PolicyPath = "Assets/_Game/Generation/Data/policy_v3.json";
        public const string TimePath = "Assets/_Game/Generation/Data/time_v3.json";
        public static readonly string[] CtxNames = { "open_n_log", "progress", "bomb_pressure", "n_bombs_left", "nails_left" };

        public double[] W;
        public double B0, Sigma, SpeedSd, BetaMu = 0, BetaSd = 0.1;   // sim_check's player spread (simulate's defaults)
        public double[] B = new double[5];

        public static BotV3Params Load(string policyPath = PolicyPath, string timePath = TimePath)
        {
            var p = new BotV3Params();
            var pol = JsonReader.Parse(File.ReadAllText(policyPath));
            pol.TryGet("w", out var w);
            p.W = w.Items.Select(n => n.AsNumber).ToArray();
            var t = JsonReader.Parse(File.ReadAllText(timePath));
            t.TryGet("b0", out var b0); p.B0 = b0.AsNumber;
            t.TryGet("sigma", out var sg); p.Sigma = sg.AsNumber;
            t.TryGet("speed_sd", out var sd); p.SpeedSd = sd.AsNumber;
            t.TryGet("b", out var b);
            for (int i = 0; i < CtxNames.Length; i++) { b.TryGet(CtxNames[i], out var v); p.B[i] = v.AsNumber; }
            return p;
        }
    }

    /* One level's fixed data: corridor masks, walls, owners, centres, the bombs in the file's order and their plans. */
    public sealed class BotV3Level
    {
        public readonly LevelData L;
        public readonly Obstacles O;
        public readonly int N;
        public readonly ulong[,] S;          // [piece, dir] the pieces that must go first (0 when walled)
        public readonly bool[,] Wall;
        public readonly double[] Cx, Cy;
        public readonly int[,] Owner;        // [x, y] piece, -1 empty
        public readonly int[] BombOrder;     // the level file's order (Python dict order)
        public readonly Dictionary<int, ulong> Plan = new Dictionary<int, ulong>();
        public readonly Dictionary<int, int> PlanExits = new Dictionary<int, int>();

        public BotV3Level(LevelData l)
        {
            L = l; O = new Obstacles(l); N = O.N;
            if (N > 64) throw new ArgumentException($"{l.Id}: BotV3 needs at most 64 pieces ({N})");
            S = new ulong[N, 4]; Wall = new bool[N, 4]; Cx = new double[N]; Cy = new double[N];
            Owner = new int[l.Width, l.Height];
            for (int x = 0; x < l.Width; x++) for (int y = 0; y < l.Height; y++) Owner[x, y] = -1;
            for (int p = 0; p < N; p++)
            {
                for (int d = 0; d < 4; d++)
                {
                    Wall[p, d] = O.Walled[p, d];
                    if (Wall[p, d]) continue;
                    ulong m = 0; foreach (int q in O.Obs[p][d]) m |= 1UL << q;
                    S[p, d] = m;
                }
                double sx = 0, sy = 0;
                foreach (var c in l.Pieces[p]) { sx += c.X; sy += c.Y; Owner[c.X, c.Y] = p; }
                Cx[p] = sx / l.Pieces[p].Length; Cy[p] = sy / l.Pieces[p].Length;
            }
            BombOrder = l.Bombs.Keys.ToArray();
            foreach (int b in BombOrder) { var (m, n) = PlanDig(b); Plan[b] = m; PlanExits[b] = n; }
        }

        public ulong Full => N == 64 ? ulong.MaxValue : (1UL << N) - 1;

        public bool FreeIn(ulong present, int p)
        {
            for (int d = 0; d < 4; d++) if (!Wall[p, d] && (present & S[p, d]) == 0) return true;
            return false;
        }

        public int FreeCount(ulong present)
        {
            int n = 0;
            for (ulong m = present; m != 0; m &= m - 1) if (FreeIn(present, Tz(m))) n++;
            return n;
        }

        public static int Tz(ulong m) { int i = 0; while ((m & 1) == 0) { m >>= 1; i++; } return i; }
        public static int Pop(ulong m) { int n = 0; for (; m != 0; m &= m - 1) n++; return n; }

        /* rsmodel/features.py plan_dig: a beam search (width 120) for the fewest exits that free the target, from the full
           board. Score = what blocks its cheapest way + half of what blocks those. Ties keep the order found (Python's
           stable sort over an insertion-ordered dict). Returns the plan (pieces to remove + the target) and its exits. */
        public (ulong plan, int exits) PlanDig(int target, int width = 120)
        {
            ulong start = Full, tb = 1UL << target;
            bool CanExit(ulong cur) { for (int d = 0; d < 4; d++) if (!Wall[target, d] && (S[target, d] & cur) == 0) return true; return false; }
            ulong rel = 0;
            var seen = new HashSet<int> { target };
            var stack = new Stack<int>(); stack.Push(target);
            while (stack.Count > 0)
            {
                int q = stack.Pop();
                for (int d = 0; d < 4; d++)
                {
                    if (Wall[q, d]) continue;
                    for (ulong m = S[q, d] & start; m != 0; m &= m - 1)
                    {
                        int r = Tz(m);
                        if (seen.Add(r)) { stack.Push(r); rel |= 1UL << r; }
                    }
                }
            }
            double Score(ulong cur)
            {
                double best = 1e9;
                for (int d = 0; d < 4; d++)
                {
                    if (Wall[target, d]) continue;
                    ulong blk = S[target, d] & cur;
                    int h1 = Pop(blk), h2 = 0;
                    for (ulong m = blk; m != 0; m &= m - 1)
                    {
                        int q = Tz(m), low = int.MaxValue;
                        for (int dd = 0; dd < 4; dd++)
                            if (!Wall[q, dd] && (S[q, dd] & tb) == 0) low = Math.Min(low, Pop(S[q, dd] & cur & ~blk));
                        h2 += low == int.MaxValue ? 50 : low;
                    }
                    best = Math.Min(best, h1 + 0.5 * h2);
                }
                return best;
            }
            if (CanExit(start)) return (tb, 1);
            var beam = new List<(double s, ulong c)> { (Score(start), start) };
            for (int depth = 1; depth <= N; depth++)
            {
                var order = new List<ulong>(); var score = new Dictionary<ulong, double>();
                foreach (var (_, cur) in beam)
                    for (ulong m = cur; m != 0; m &= m - 1)
                    {
                        int p = Tz(m);
                        if (!FreeIn(cur, p) || p == target || ((rel >> p) & 1) == 0) continue;
                        ulong nxt = cur & ~(1UL << p);
                        if (score.ContainsKey(nxt)) continue;
                        if (CanExit(nxt)) return ((start & ~nxt) | tb, depth + 1);
                        score[nxt] = Score(nxt); order.Add(nxt);
                    }
                if (order.Count == 0) break;
                // stable sort by score (OrderBy is stable), the first `width`
                beam = order.Select(c => (score[c], c)).OrderBy(t => t.Item1).Take(width).ToList();
            }
            return (start, Pop(start));
        }
    }

    /* A decision moment: the open pieces, their 12 features, the 5 context values. */
    public sealed class BotV3Step
    {
        public readonly List<int> Opens = new List<int>();
        public readonly List<double[]> Feats = new List<double[]>();
        public readonly double[] Ctx = new double[5];
    }

    public sealed class BotV3Result
    {
        public double Win, Bomb, Time, Stuck, NearWin, NearLoss, DeathConc, EarlyLoss, Aha, LeftWin;
        public int Games;
        public override string ToString() =>
            $"win {Win:0.000} bomb {Bomb:0.000} time {Time:0.000} near {NearWin:0.000} aha {Aha:0.00} ezber {DeathConc:0.00}";
    }

    public static class BotV3
    {
        public const int CandFeats = 12;

        /* rsmodel/features.py step_features on FastState (present mask kept beside it). */
        public static BotV3Step Features(BotV3Level lv, FastState s, ulong present, int lastPiece)
        {
            var st = new BotV3Step();
            var L = lv.L; int n = lv.N;
            for (int p = 0; p < n; p++) if (s.Present[p] && s.Nail[p] <= 0 && lv.FreeIn(present, p)) st.Opens.Add(p);
            if (st.Opens.Count == 0) return st;
            // the bombs' dig paths, most urgent first (stable: the file's order on ties)
            var info = new List<(int fuse, ulong dig, int slack)>();
            foreach (int b in lv.BombOrder)
            {
                if (!s.Present[b]) continue;
                ulong m = lv.Plan[b] & present;
                int need = BotV3Level.Pop(m), wait = 0;
                for (ulong mm = m & ~(1UL << b); mm != 0; mm &= mm - 1) wait = Math.Max(wait, s.Nail[BotV3Level.Tz(mm)]);
                need = Math.Max(need, wait + 1);
                info.Add((s.Fuse[b], m, s.Fuse[b] - need));
            }
            info = info.Select((t, i) => (t, i)).OrderBy(x => x.t.slack).ThenBy(x => x.i).Select(x => x.t).ToList();
            bool hasUrgent = info.Count > 0;
            var urgent = hasUrgent ? info[0] : default;
            int W = L.Width, H = L.Height;
            double cx = (W - 1) / 2.0, cy = (H - 1) / 2.0, maxd = Math.Max(W, H);
            int freeBefore = st.Opens.Count;
            foreach (int c in st.Opens)
            {
                var f = new double[CandFeats];
                double x = lv.Cx[c], y = lv.Cy[c];
                f[0] = L.Bombs.ContainsKey(c) ? 1 : 0;   // is_bomb: Python's sess.bombs still holds a present bomb
                f[1] = hasUrgent && ((urgent.dig >> c) & 1) != 0 ? 1 : 0;
                double u = 0;
                foreach (var (_, dig, slack) in info) if (((dig >> c) & 1) != 0) u = Math.Max(u, 1.0 / (Math.Max(slack, 0) + 1));
                f[2] = u;
                f[3] = lastPiece < 0 ? 0 : 1.0 / (1.0 + Math.Abs(x - lv.Cx[lastPiece]) + Math.Abs(y - lv.Cy[lastPiece]));
                var cells = L.Pieces[c];
                int ed = 99, ndirs = 0;
                for (int d = 0; d < 4; d++)
                {
                    if (lv.Wall[c, d] || (present & lv.S[c, d]) != 0) continue;
                    ndirs++;
                    int e = (Dir)d switch
                    {
                        Dir.U => cells.Min(cc => cc.Y) + 1,
                        Dir.D => H - cells.Max(cc => cc.Y),
                        Dir.L => cells.Min(cc => cc.X) + 1,
                        _ => W - cells.Max(cc => cc.X),
                    };
                    ed = Math.Min(ed, e);
                }
                f[4] = ed / maxd;
                f[5] = ndirs / 4.0;
                int nb = 0;
                foreach (var cc in cells)
                    foreach (var d in new[] { Dir.U, Dir.D, Dir.L, Dir.R })
                    {
                        int nx = cc.X + (d == Dir.R ? 1 : d == Dir.L ? -1 : 0), ny = cc.Y + (d == Dir.D ? 1 : d == Dir.U ? -1 : 0);
                        if (nx < 0 || ny < 0 || nx >= W || ny >= H) continue;
                        int o = lv.Owner[nx, ny];
                        if (o >= 0 && o != c && ((present >> o) & 1) != 0) nb++;
                    }
                f[6] = nb / (4.0 * cells.Length);
                int newFree = lv.FreeCount(present & ~(1UL << c)) - (freeBefore - 1);
                f[7] = Math.Max(newFree, 0) / 4.0;
                f[8] = cells.Length > 1 ? 1 : 0;
                f[9] = y / Math.Max(H - 1, 1);
                f[10] = 1 - (Math.Abs(x - cx) + Math.Abs(y - cy)) / (cx + cy + 1e-9);
                f[11] = L.Nails.ContainsKey(c) ? 1 : 0;
                st.Feats.Add(f);
            }
            int left = BotV3Level.Pop(present), nailsLeft = 0;
            for (int p = 0; p < n; p++) if (s.Nail[p] > 0 && s.Present[p]) nailsLeft++;
            st.Ctx[0] = Math.Log(st.Opens.Count);
            st.Ctx[1] = 1 - (double)left / n;
            st.Ctx[2] = hasUrgent ? 1.0 / (Math.Max(urgent.slack, 0) + 1) : 0;
            st.Ctx[3] = info.Count / 4.0;
            st.Ctx[4] = nailsLeft / 4.0;
            return st;
        }

        /* rsmodel/policy.py augment: the 5 experience terms (slot capped at 40, attempt logged). */
        public static double[] Augment(double[] f, int slot, int attempt)
        {
            double ls = Math.Log(Math.Min(Math.Max(slot, 1), 40)) / Math.Log(40), la = Math.Log(Math.Max(attempt, 1));
            var a = new double[CandFeats + 5];
            Array.Copy(f, a, CandFeats);
            a[12] = f[0] * ls; a[13] = f[1] * ls; a[14] = f[2] * ls; a[15] = f[3] * ls; a[16] = f[2] * la;
            return a;
        }

        sealed class Rng
        {
            readonly Random _r;
            public Rng(int seed) { _r = new Random(seed); }
            public double U() => _r.NextDouble();
            public double N()
            {
                double u1 = 1.0 - _r.NextDouble(), u2 = _r.NextDouble();
                return Math.Sqrt(-2 * Math.Log(u1)) * Math.Cos(2 * Math.PI * u2);
            }
        }

        sealed class Game { public string Outcome; public int Moves; public double LeftFrac; public int N; public int Aha; }

        static Game Play(BotV3Level lv, BotV3Params par, Rng rng, double beta, double speed, int slot, int attempt, double timerS)
        {
            var s = new FastState(lv.O);
            ulong present = lv.Full;
            double timerMs = timerS * 1000, used = 0;
            int last = -1, aha = 0;
            string outcome = null;
            while (outcome == null)
            {
                var st = Features(lv, s, present, last);
                if (st.Opens.Count == 0) { outcome = "stuck"; break; }
                // choice: softmax(beta * w.f)
                var sc = new double[st.Opens.Count]; double mx = double.MinValue;
                for (int i = 0; i < sc.Length; i++)
                {
                    var f = Augment(st.Feats[i], slot, attempt);
                    double z = 0; for (int k = 0; k < f.Length; k++) z += par.W[k] * f[k];
                    sc[i] = beta * z; mx = Math.Max(mx, sc[i]);
                }
                double sum = 0; for (int i = 0; i < sc.Length; i++) { sc[i] = Math.Exp(sc[i] - mx); sum += sc[i]; }
                double r = rng.U() * sum; int pick = sc.Length - 1;
                for (int i = 0; i < sc.Length; i++) { r -= sc[i]; if (r < 0) { pick = i; break; } }
                if (s.Exits > 0)   // the clock starts with the first move
                {
                    double mu = par.B0 + speed; for (int k = 0; k < 5; k++) mu += par.B[k] * st.Ctx[k];
                    used += Math.Exp(mu + par.Sigma * rng.N());
                    if (used > timerMs) { outcome = "time"; break; }
                }
                // aha (Zeyd's favourite moment): many pieces left but one only moves on (counted after the clock, as Python)
                if (st.Opens.Count == 1 && BotV3Level.Pop(present) >= Math.Max(8, 0.25 * lv.N)) aha++;
                int piece = st.Opens[pick];
                s.Remove(piece); present &= ~(1UL << piece); last = piece;
                if (s.FirstBlow >= 0) outcome = "bomb";
                else if (present == 0) outcome = "win";
            }
            return new Game { Outcome = outcome, Moves = s.Exits, LeftFrac = Math.Max(0, 1 - used / timerMs), N = lv.N, Aha = aha };
        }

        /* rsmodel/sim.py simulate + summarize: nGames bots, each with its own attention (beta) and speed. */
        public static BotV3Result Simulate(BotV3Level lv, BotV3Params par, int nGames = 400, int seed = 1, int slot = 0, int attempt = 1, double timerS = 0)
        {
            var rng = new Rng(seed);
            if (slot <= 0) slot = lv.L.Number > 0 ? lv.L.Number : 1;
            if (timerS <= 0) timerS = lv.L.TimerSeconds;
            var games = new List<Game>(nGames);
            for (int g = 0; g < nGames; g++)
            {
                double beta = Math.Exp(par.BetaMu + par.BetaSd * rng.N()), speed = par.SpeedSd * rng.N();
                games.Add(Play(lv, par, rng, beta, speed, slot, attempt, timerS));
            }
            return Summarize(games, lv.N);
        }

        static BotV3Result Summarize(List<Game> games, int n)
        {
            int g = games.Count;
            var wins = games.Where(x => x.Outcome == "win").ToList();
            var losses = games.Where(x => x.Outcome != "win").ToList();
            var r = new BotV3Result
            {
                Games = g,
                Win = (double)wins.Count / g,
                Bomb = games.Count(x => x.Outcome == "bomb") / (double)g,
                Time = games.Count(x => x.Outcome == "time") / (double)g,
                Stuck = games.Count(x => x.Outcome == "stuck") / (double)g,
                NearWin = wins.Count(x => x.LeftFrac < 0.15) / (double)g,
                NearLoss = losses.Count(x => (x.N - x.Moves) <= Math.Max(2, 0.1 * x.N)) / (double)g,
                Aha = games.Average(x => (double)x.Aha),
                LeftWin = wins.Count > 0 ? wins.Average(x => x.LeftFrac) : 0,
            };
            if (losses.Count > 0)
            {
                r.DeathConc = losses.GroupBy(x => x.Moves).Sum(gr => Math.Pow(gr.Count() / (double)losses.Count, 2));
                r.EarlyLoss = losses.Count(x => x.Moves < 0.25 * n) / (double)losses.Count;
            }
            return r;
        }
    }
}
