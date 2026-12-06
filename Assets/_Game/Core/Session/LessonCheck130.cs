using System;
using System.Collections.Generic;
using System.Linq;

namespace ReverseSolver.Core
{
    /* PM_130 §2 and §6: a lesson board played the way its lesson plays it (the show's steps with LessonPick, the same
       picks the game makes), then its practice checked:
         - the show ends with its guidance (every guided move is legal and does what the step's line says);
         - the obstacle really matters in the practice (a bot that ignores it is stuck or loses);
         - a correct bot (SmartPlayer: obeys locks, digs to the bomb first) finishes;
         - at a bot's pace the show takes <= 15 s and the whole level <= 60 s.
       The generator (Editor LessonSlots130) keeps only boards that pass; the EditMode tests run it on sl100's lessons.
       `choice` is the player's pick on the lock lesson's unguided move (any free piece; the generator tries all). */
    public sealed class LessonCheck130
    {
        public const double MoveSeconds = 1.2;
        public const double ShowLimit = 15, LevelLimit = 60;
        /* PM_130 tur 1 (the tester's slow pull: ~2.6 s a move with its look): the clock lesson's practice holds for it
           too. The freeze takes 3 of its moves; the rest fits the clock left after "Time runs again." (~2 s read)
           with 3 s to spare, or a slow player rewinds to the same start for ever. */
        public const double SlowMoveSeconds = 2.6, ClockReadSeconds = 2, ClockSpare = 3;

        public string Kind;
        public bool Ok;
        public string Why;
        public int ShowMoves, PracticeMoves, Target = -1;
        public double ShowSeconds, LevelSeconds;
        public GameSession Practice;
        public string Note;

        LessonCheck130 Fail(string why) { Ok = false; Why = why; return this; }

        public static LessonCheck130 Run(LevelData level, string kind, int choice = 0)
        {
            var r = new LessonCheck130 { Kind = kind };
            var s = new GameSession(level, 1, "lesson", new Mulberry32(1)) { ClockFreezesTime = true, TutorialMove = true };
            switch (kind)
            {
                case "lock": return r.Lock(s, choice);
                case "bomb": return r.Bomb(s);
                case "chain": return r.Chain(s);
                case "wall": return r.Wall(s);
                case "hammer": case "clock": case "wand": case "scissors": return r.BoosterRun(s, kind);
            }
            return r.Fail("bilinmeyen ders " + kind);
        }

        static bool Exit(GameSession s, int piece, Dir dir) => s.TryExit(piece, dir) == CommandResult.Ok;

        bool Finish(GameSession s, double show)
        {
            ShowSeconds = show;
            Practice = s.Clone();
            var bot = SmartPlayer.PlayFrom(s);
            if (bot.Verdict != SmartVerdict.Won) { Fail("doğru bot bitiremedi: " + bot); return false; }
            if (bot.Valves > s.ValveCount) { Fail("doğru bot emniyet supabına muhtaç kaldı"); return false; }
            PracticeMoves = bot.Moves.Count;
            LevelSeconds = show + PracticeMoves * MoveSeconds;
            if (show > ShowLimit) { Fail($"gösterme {show:0.0} sn > {ShowLimit}"); return false; }
            if (LevelSeconds > LevelLimit) { Fail($"bölüm {LevelSeconds:0.0} sn > {LevelLimit}"); return false; }
            Ok = true;
            return true;
        }

        // ---- lock: K1 (3) opened in the show, K2 (4 at the practice's start) by the player ----
        LessonCheck130 Lock(GameSession s, int choice)
        {
            var b = s.Board; var l = s.Level;
            int k1 = LessonPick.Lock1(s), k2 = LessonPick.Lock2(s);
            if (k1 < 0 || k2 < 0) return Fail("iki kilit yok");
            if (s.NailAt(k1) != 3) return Fail($"K1 {s.NailAt(k1)}, 3 olmalı");
            if (!Holds(s, k1, out _)) return Fail("K1 başka bir parçanın yolunu kapatmıyor");
            int free = TravelRule.FreePieces(b).Count(p => s.NailAt(p) == 0);
            if (free < 4) return Fail($"başta {free} serbest parça (>= 4)");
            // 1 the box; 2 try K1: it does not move
            if (s.TryExit(k1, Dir.U) != CommandResult.Pinned) return Fail("K1 kilitli değil");
            s.RecordJam(k1);
            // 3 two guided moves: 3 -> 2 -> 1
            for (int i = 0; i < 2; i++)
            {
                if (!LessonPick.Free(s, out var m) || !Exit(s, m.Piece, m.Dir)) return Fail("rehberli serbest hamle yok");
                if (s.NailAt(k1) != 2 - i) return Fail("K1 sayısı beklenen gibi inmedi");
            }
            // 4 the player's own move (any free plain piece): 1 -> 0
            var options = new List<int>();
            for (int p = 0; p < l.Pieces.Count; p++) if (LessonPick.Plain(s, p) && TravelRule.CanExit(b, p)) options.Add(p);
            if (options.Count == 0) return Fail("rehbersiz hamle için serbest parça yok");
            int pick = options[choice % options.Count];
            if (!Exit(s, pick, TravelRule.ExitDirs(b, pick)[0])) return Fail("rehbersiz hamle olmadı");
            if (s.NailAt(k1) != 0 || s.ValveCount > 0) return Fail("K1 açılmadı ya da supap çalıştı");
            var ways = TravelRule.ExitDirs(b, k1);
            if (ways.Count == 0 || !Exit(s, k1, ways[0])) return Fail("açılan K1 çıkamıyor");
            ShowMoves = 4;
            // the practice: K2 at 4 holds a piece up
            Target = k2;
            if (s.NailAt(k2) != 4) return Fail($"K2 uygulamada {s.NailAt(k2)}, 4 olmalı");
            if (!Holds(s, k2, out int held)) return Fail("K2 kimsenin yolunu kapatmıyor (engel önemsiz)");
            Note = $"K1 {k1}, K2 {k2} (arkasında {held}), seçim {pick} ({options.Count} seçenek)";
            Finish(s, 2.0 + 3.5 + 3 * 2.0 + 2.0);
            return this;
        }

        /* `lockPiece` stands in the only way of a piece that cannot leave now; gone, that piece leaves. */
        static bool Holds(GameSession s, int lockPiece, out int held)
        {
            var b = s.Board; held = -1;
            foreach (int q in b.PresentPieces())
            {
                if (q == lockPiece || TravelRule.CanExit(b, q)) continue;
                foreach (var d in DirExt.All)
                {
                    if (TravelRule.Limit(b, q, d).Blocker != lockPiece) continue;
                    var after = b.Clone(); after.Remove(lockPiece);
                    if (TravelRule.Limit(after, q, d).Exit) { held = q; return true; }
                }
            }
            return false;
        }

        // ---- bomb: B1 (4, left) saved in the show, B2 (7, right; 5 at the practice) by the player ----
        LessonCheck130 Bomb(GameSession s)
        {
            var b = s.Board; var l = s.Level;
            int b1 = LessonPick.Bomb1(s), b2 = LessonPick.Bomb2(s);
            if (b1 < 0 || b2 < 0) return Fail("iki bomba yok");
            if (s.FuseAt(b1) != 4 || s.FuseAt(b2) != 7) return Fail($"bombalar {s.FuseAt(b1)}/{s.FuseAt(b2)}, 4/7 olmalı");
            var c1 = l.Pieces[b1][0]; var c2 = l.Pieces[b2][0];
            if (c1.X > 1 || c2.X < l.Width - 2) return Fail("B1 solda, B2 sağda değil");
            if (c2.Y == 0 || c2.Y == l.Height - 1 || c2.X == l.Width - 1) return Fail("B2 kenarda");
            if (TravelRule.CanExit(b, b1)) return Fail("B1 baştan serbest");
            if (!LessonPick.BombOpener(s, b1, out var opener)) return Fail("B1'in önünde tek açılacak parça yok");
            bool inLane = DirExt.All.Any(d => TravelRule.Limit(b, b1, d).Blocker == opener.Piece);
            if (!inLane) return Fail("açıcı B1'in önünde değil");
            if (!Exit(s, opener.Piece, opener.Dir)) return Fail("açıcı çıkamadı");
            if (s.FuseAt(b1) != 3 || s.FuseAt(b2) != 6) return Fail("ikisi de 1 azalmadı");
            var ways = TravelRule.ExitDirs(b, b1);
            if (ways.Count == 0 || !Exit(s, b1, ways[0])) return Fail("B1 çıkamadı");
            ShowMoves = 2;
            Target = b2;
            if (s.IsOver) return Fail("gösterme bitmeden bölüm bitti");
            if (TravelRule.CanExit(b, b2)) return Fail("B2 uygulamada baştan serbest");
            // the forgetful player: everything but B2, in the board's order: it must go off
            var forget = s.Clone();
            while (!forget.IsOver)
            {
                int next = -1;
                foreach (int p in forget.Board.PresentPieces())
                    if (p != b2 && forget.NailAt(p) == 0 && TravelRule.CanExit(forget.Board, p)) { next = p; break; }
                if (next < 0) break;
                forget.TryExit(next, TravelRule.ExitDirs(forget.Board, next)[0]);
            }
            if (forget.Outcome != Outcome.Bomb) return Fail("B2'yi unutan oyuncu patlamıyor (engel önemsiz)");
            int fuse = s.FuseAt(b2);
            if (!Finish(s, 2.8 + 1.6 + 2.0 + 1.2 + 2.0)) return this;
            var bot = SmartPlayer.PlayFrom(Practice);
            int at = bot.Moves.FindIndex(m => m.Piece == b2);
            if (at < 2 || at > 3) return Fail($"B2'den önce {at} parça açılıyor (2-3 olmalı)");
            Note = $"B1 {b1} ({c1}), açıcı {opener.Piece}, B2 {b2} ({c2}) {fuse} hamle, önce {at} parça";
            return this;
        }

        // ---- chain: pair 1 shown (PM_127), pair 2 by the player (one end closed by a piece that takes 2 moves) ----
        LessonCheck130 Chain(GameSession s)
        {
            var b = s.Board; var l = s.Level;
            var pairs = Enumerable.Range(0, l.Pieces.Count).Where(p => l.Pieces[p].Length > 1).ToList();
            if (pairs.Count != 2) return Fail($"{pairs.Count} zincirli çift (2 olmalı)");
            foreach (int p in pairs)
            {
                var c = l.Pieces[p];
                if (c.Length != 2 || System.Math.Abs(c[0].X - c[1].X) + System.Math.Abs(c[0].Y - c[1].Y) < 2) return Fail("zincirli hücreler yan yana");
            }
            if (!LessonPick.Chain(s, out var jam, out int opener)) return Fail("1. çiftin dersi yok");
            int pair1 = jam.Piece, pair2 = LessonPick.OtherPair(s, pair1);
            if (s.TryExit(pair1, jam.Dir) != CommandResult.Blocked) return Fail("1. çift takılmıyor");
            s.RecordJam(pair1);
            if (!Exit(s, opener, TravelRule.ExitDirs(b, opener)[0])) return Fail("açıcı çıkamadı");
            if (!Exit(s, pair1, jam.Dir)) return Fail("1. çift çıkamadı");
            ShowMoves = 2;
            Target = pair2;
            if (TravelRule.CanExit(b, pair2)) return Fail("2. çift uygulamada baştan serbest");
            string how = null;
            foreach (var d in DirExt.All)
            {
                var lim = TravelRule.Limit(b, pair2, d);
                int dp = lim.Blocker;
                if (dp < 0 || l.Pieces[dp].Length > 1 || TravelRule.CanExit(b, dp)) continue;
                // one end looks free that way (the player who ignores the chain pulls it)
                bool endFree = l.Pieces[pair2].Any(c =>
                {
                    for (var n = c.Step(d); l.OnBoard(n); n = n.Step(d)) { int q = b.PieceAt(n); if (q >= 0 && q != pair2) return false; }
                    return true;
                });
                if (!endFree) continue;
                foreach (int e in TravelRule.FreePieces(b))
                {
                    if (!LessonPick.Plain(s, e)) continue;
                    var after = b.Clone(); after.Remove(e);
                    if (!TravelRule.CanExit(after, dp)) continue;
                    after.Remove(dp);
                    if (!TravelRule.Limit(after, pair2, d).Exit) continue;
                    how = $"çift {pair2} {d}: {dp} kapatıyor, önce {e}";
                    break;
                }
                if (how != null) break;
            }
            if (how == null) return Fail("2. çiftin ucu 2 hamlede açılan tek parçayla kapalı değil");
            Note = $"1. çift {pair1} ({jam.Dir}, açıcı {opener}); {how}";
            Finish(s, 2.8 + 2.7 + 2.0 + 2.0);
            return this;
        }

        // ---- wall: wall 1 shown (PM_127), the second walled edge's piece by the player ----
        LessonCheck130 Wall(GameSession s)
        {
            var b = s.Board; var l = s.Level;
            if (l.Sealed.Count < 2) return Fail("iki duvarlı kenar yok");
            if (!LessonPick.Wall(s, out var jam, out var escape)) return Fail("1. duvarın dersi yok");
            int w1 = jam.Piece;
            if (s.TryExit(w1, jam.Dir) != CommandResult.Blocked) return Fail("duvar durdurmuyor");
            s.RecordJam(w1);
            if (!Exit(s, w1, escape.Dir)) return Fail("1. duvar parçası kaçamadı");
            ShowMoves = 1;
            int w2 = LessonPick.WallPiece2(s, out var side2);
            if (w2 < 0) return Fail("uygulama için duvar parçası yok");
            if (side2 == jam.Dir) return Fail("2. parça aynı duvarda");
            Target = w2;
            string how = null;
            foreach (int x in TravelRule.FreePieces(b))
            {
                if (!LessonPick.Plain(s, x)) continue;
                var after = b.Clone(); after.Remove(x);
                var ways = TravelRule.ExitDirs(after, w2);
                if (ways.Count == 0) continue;
                how = $"önce {x}, sonra {w2} {ways[0]} yönünden";
                break;
            }
            if (how == null) return Fail("2. duvar parçası tek bir parça açılınca çıkmıyor");
            Note = $"1. duvar {w1} ({jam.Dir}); 2. duvar {side2}: {how}";
            Finish(s, 2.7 + 1.6 + 2.0);
            return this;
        }

        // ---- booster lessons: the taught use must do something real; the rest plays out ----
        LessonCheck130 BoosterRun(GameSession s, string kind)
        {
            var b = s.Board;
            double show = 1.5 + 1.5 + 1.5 + 1.6 + 1.6;
            switch (kind)
            {
                case "hammer" when s.Level.Bombs.Count > 0: return Hammer132(s);
                case "clock" when b.PresentCount >= 12 && s.Level.Nails.Count + s.Level.Bombs.Count > 0: return Clock132(s);
                case "hammer":
                {
                    int t = LessonPick.HammerTarget(s);
                    if (t < 0) return Fail("hedef yok");
                    if (TravelRule.CanExit(b, t)) return Fail("çekiç hedefi zaten serbest");
                    int dig = LessonPick.Dig(s, t, 2);
                    if (dig <= 2) return Fail($"hedef {dig} hamlede açılıyor (>= 3 olmalı)");
                    int freed = LessonPick.FreedBy(s, t);
                    if (freed < 2) return Fail($"çekiç {freed} parça açıyor (>= 2)");
                    Target = t;
                    s.FreeUse = Booster.Hammer;
                    if (s.UseHammer(t) != CommandResult.Ok) return Fail("çekiç olmadı");
                    Note = $"hedef {t}, normalde >= 3 hamle, çekiçle {freed} parça açılıyor";
                    break;
                }
                case "scissors":
                {
                    if (!LessonPick.ScissorsJoint(s, out int p, out var j)) return Fail("kesilecek eklem yok");
                    var after = b.Clone();
                    if (j.vertical) after.SetVJoint(j.x, j.y, 0); else after.SetHJoint(j.x, j.y, 0);
                    int freed = TravelRule.FreePieces(after).Count(q => !TravelRule.CanExit(b, q) && s.NailAt(q) == 0);
                    if (freed < 1) return Fail("kesik hiçbir parçayı açmıyor");
                    Target = p;
                    s.FreeUse = Booster.Scissors;
                    if (s.UseScissors(j.x, j.y, j.vertical) != CommandResult.Ok) return Fail("makas olmadı");
                    Note = $"eklem ({j.x},{j.y},{(j.vertical ? "dikey" : "yatay")}) {freed} parça açıyor";
                    break;
                }
                case "clock":
                {
                    s.FreeUse = Booster.Clock;
                    if (s.UseClock() != CommandResult.Ok || s.FreezeLeft < GameSession.FreezeSeconds - 1e-6) return Fail("saat donmadı");
                    if (s.Level.TimerSeconds > 30) return Fail("saat dersi düşük süreyle başlamıyor");
                    int slowFrozen = (int)(GameSession.FreezeSeconds / SlowMoveSeconds);
                    double slowNeed = (b.PresentCount - slowFrozen) * SlowMoveSeconds, slowHas = s.Level.TimerSeconds - ClockReadSeconds;
                    if (slowNeed > slowHas - ClockSpare) return Fail($"yavaş oyuncu uygulamada {slowNeed:0.#} sn ister, {slowHas:0.#} sn var");
                    Note = $"süre {s.Level.TimerSeconds} sn, {b.PresentCount} parça; yavaş oyuncu donmadan sonra {slowNeed:0.#} sn ister, {slowHas:0.#} sn var";
                    show -= 1.5;   // no target step; the frozen 10 s are the player's own play (the practice's moves)
                    break;
                }
                case "wand":
                {
                    s.FreeUse = Booster.Wand; s.WandLessonFrees = true;
                    int q = LessonPick.WandQuadrant(s, out int freed);
                    if (q < 0 || freed < 2) return Fail($"değnek en çok {freed} parça açıyor (>= 2)");
                    var probe = s.Clone();
                    if (probe.UseWandRegion(q) != CommandResult.Ok) return Fail("değnek olmadı");
                    int hard = probe.WandFreed.Count(p => LessonPick.Dig(s, p, 1) >= 2);
                    if (hard < 2) return Fail($"değneksiz zor parça {hard} (>= 2)");
                    Target = q;
                    if (s.UseWandRegion(q) != CommandResult.Ok) return Fail("değnek olmadı");
                    Note = $"bölge {q}: {s.WandFreed.Count} parça açıldı ({hard} tanesi değneksiz >= 2 hamle)";
                    if (s.Level.Nails.Count + s.Level.Bombs.Count > 0)
                    {   // PM_132 §3 (tur 1): after the wand a level is left, and a second region for the player's own use
                        string still = StillALevel(s);
                        if (still != null) return Fail(still);
                        if (LessonPick.WandQuadrant(s, out int again) < 0 || again < 1) return Fail("uygulamada ikinci sıkışık bölge yok");
                    }
                    show += 1.5;   // the confirm step
                    break;
                }
            }
            Finish(s, show);
            return this;
        }

        /* After a booster lesson the level is still a level (PM_132 §3): >= 8 pieces, a lock or a bomb, >= 2 that
           cannot leave now. */
        string StillALevel(GameSession s)
        {
            var b = s.Board;
            if (b.PresentCount < 8) return $"dersten sonra {b.PresentCount} parça (>= 8)";
            bool obstacle = false; int stuck = 0;
            foreach (int p in b.PresentPieces())
            {
                if (s.NailAt(p) > 0 || s.FuseAt(p) > 0) obstacle = true;
                if (!TravelRule.CanExit(b, p)) stuck++;
            }
            if (!obstacle) return "dersten sonra engel yok";
            if (stuck < 2) return $"dersten sonra {stuck} sıkışık parça (>= 2)";
            return null;
        }

        /* ---- PM_132 §3.1 hammer: a bomb (6-8) whose way one piece closes (>= 4 moves to open otherwise); the hammer
           is refused on the bomb, breaks the closer, the bomb leaves. The practice: a lock and a second bomb whose way
           a piece closes again (the hammer or 3-4 moves). ---- */
        public int Bomb1 = -1, Closer1 = -1, Bomb2 = -1, Dig2 = -1;
        LessonCheck130 Hammer132(GameSession s)
        {
            var b = s.Board;
            if (!LessonPick.HammerBomb(s, out int bomb, out int closer)) return Fail("bombanın önünde kırılacak tek parça yok");
            int fuse = s.FuseAt(bomb);
            if (fuse < 6 || fuse > 8) return Fail($"bomba {fuse} (6-8 olmalı)");
            if (LessonPick.HammerTarget(s) != closer) return Fail("çekiç hedefi bombanın önündeki parça değil");
            int dig = LessonPick.Dig(s, bomb, 3);
            if (dig <= 3) return Fail($"bombanın yolu {dig} hamlede açılıyor (>= 4 olmalı)");
            if (s.HammerRefusal(bomb) != 1) return Fail("çekiç bombayı reddetmiyor");
            s.FreeUse = Booster.Hammer;
            if (s.UseHammer(bomb) != CommandResult.Unbreakable) return Fail("çekiç bombayı kırdı");
            if (s.UseHammer(closer) != CommandResult.Ok) return Fail("çekiç olmadı");
            var ways = TravelRule.ExitDirs(b, bomb);
            if (ways.Count == 0 || !Exit(s, bomb, ways[0])) return Fail("kırınca bomba çıkamadı");
            ShowMoves = 2; Bomb1 = bomb; Closer1 = closer; Target = closer;
            if (s.IsOver) return Fail("gösterme bitmeden bölüm bitti");
            string still = StillALevel(s);
            if (still != null) return Fail(still);
            int locks = 0, b2 = -1;
            foreach (int p in b.PresentPieces()) { if (s.NailAt(p) > 0) locks++; if (s.FuseAt(p) > 0) b2 = p; }
            if (locks == 0) return Fail("uygulamada kilit yok");
            if (!LessonPick.HammerBomb(s, out int bomb2, out _) || bomb2 != b2) return Fail("ikinci bombanın önünde kırılacak tek parça yok");
            int dig2 = LessonPick.Dig(s, b2, 4);
            if (dig2 < 3 || dig2 > 4) return Fail($"ikinci bomba {dig2} hamlede açılıyor (3-4 olmalı)");
            if (s.FuseAt(b2) < dig2 + 3) return Fail($"ikinci bombanın sayısı {s.FuseAt(b2)}, {dig2} hamleye dar");
            Bomb2 = b2; Dig2 = dig2;
            if (!Finish(s, 2.5 + 1.5 + 2.7 + 1.5 + 1.6)) return this;
            Note = $"bomba {bomb} ({fuse}), kapatan {closer}, normalde >= 4 hamle; uygulama {b.PresentCount} parça, {locks} kilit, ikinci bomba {b2} ({s.FuseAt(b2)}) {dig2} hamle ya da çekiç";
            return this;
        }

        /* ---- PM_132 §3.2 clock: >= 12 pieces, a lock or a bomb; the timer is 0.8 of a human-paced bot (1.6 s a
           move). The lesson: "time runs out" (2.5 s, running), the freeze (10 s of the bot's moves), "time runs again"
           (2.4 s, running). At the practice the bot cannot finish on what is left, it can with the second clock and
           3 s to spare. Lose and the practice rewinds (from the third try 10 s more). ---- */
        public const double ClockPace = 1.6, ClockSqueeze = .8, ClockReadRun = 2.5, ClockAgainRun = 2.4;
        /* PM_133 §3: the clock lesson's practice time from a slow player (2.6 s a move): 4 s short of what the slow
           player needs without the clock (the clock's 10 s make it; the retry after the first "Try again" gets 10 s). */
        public const double SlowPace133 = 2.6, SlowShort133 = 4;
        public const int RetryExtra133 = 10;
        public static int ClockPractice133(int restMoves) => Math.Max(8, (int)Math.Round(restMoves * SlowPace133 - SlowShort133));
        public static int TightTimer(int botMoves) => (int)Math.Round(ClockSqueeze * botMoves * ClockPace);
        public double ClockLeft, ClockNeed;
        LessonCheck130 Clock132(GameSession s)
        {
            var b = s.Board; var l = s.Level;
            if (b.PresentCount < 12) return Fail($"{b.PresentCount} parça (>= 12)");
            if (l.Nails.Count == 0 && l.Bombs.Count == 0) return Fail("kilit ya da bomba yok");
            var bot = SmartPlayer.PlayFrom(s.Clone());
            if (bot.Verdict != SmartVerdict.Won) return Fail("bot bitiremiyor: " + bot);
            int n = bot.Moves.Count;
            if (Math.Abs(l.TimerSeconds - TightTimer(n)) > 1) return Fail($"süre {l.TimerSeconds}, {TightTimer(n)} olmalı (bot {n} hamle)");
            s.FreeUse = Booster.Clock;
            if (s.UseClock() != CommandResult.Ok || s.FreezeLeft < GameSession.FreezeSeconds - 1e-6) return Fail("saat donmadı");
            int frozen = (int)(GameSession.FreezeSeconds / ClockPace);
            for (int i = 0; i < frozen && !s.IsOver; i++)
            {
                var m = SmartPlayer.PlayFrom(s.Clone()).Moves;
                if (m.Count == 0 || !Exit(s, m[0].Piece, m[0].Dir)) return Fail("donmada bot hamle bulamadı");
            }
            if (s.IsOver) return Fail("donmada bölüm bitti");
            string still = StillALevel(s);
            if (still != null) return Fail(still);
            var rest = SmartPlayer.PlayFrom(s.Clone());
            ClockLeft = l.TimerSeconds - ClockReadRun - ClockAgainRun;
            ClockNeed = rest.Moves.Count * ClockPace;
            if (ClockNeed <= ClockLeft) return Fail($"saatsiz rahat: {ClockNeed:0.#} sn iş, {ClockLeft:0.#} sn var");
            if (ClockNeed > ClockLeft + GameSession.FreezeSeconds - 3) return Fail($"saatle de dar: {ClockNeed:0.#} sn iş, {ClockLeft:0.#}+10 sn var");
            if (!Finish(s, ClockReadRun + 1.5 + ClockAgainRun)) return this;   // the freeze is the player's own play
            Note = $"süre {l.TimerSeconds} sn (bot {n} hamle × 1,6 × 0,8); uygulamada {ClockNeed:0.#} sn iş, {ClockLeft:0.#} sn var: saatsiz yetmez, saatle {ClockLeft + 10 - ClockNeed:0.#} sn artar";
            return this;
        }
    }
}
