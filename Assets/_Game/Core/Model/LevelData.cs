using System.Collections.Generic;

namespace ReverseSolver.Core
{
    /* One level as authored. Treat as immutable after construction.
       This is a caller convention, not deep immutability: internal setters restrict
       assignment, but exposed arrays, nested arrays and LevelIntro fields remain
       mutable. IReadOnly collections do not freeze elements or copy backing storage.
       Use an independent draft for edits. Boards retain this reference and consult
       its geometry while keeping copied occupancy and joints; changing shared data
       during a solve can make those copies inconsistent. Runtime presence and joint
       changes live in Board; session counters live in GameSession.

       Joints. A boundary between two cells holds +1, -1 or 0:
         +1 / -1  one side owns the tab, the pair is interlocked
          0       flat seam, the two slide past each other
       VJoint(x, y) is the boundary on the left of cell (x, y), x in 0..W;
       HJoint(x, y) is the boundary above cell (x, y), y in 0..H. Entries on
       the board's outer edge are null in the source and stored as 0; the rule
       code never reads them. */
    public sealed class LevelData
    {
        public string Id { get; internal set; }
        public int Version { get; internal set; }
        public int Number { get; internal set; }          // `lv`: position in the web order
        public int Width { get; internal set; }
        public int Height { get; internal set; }
        public int TimerSeconds { get; internal set; }

        /* Each piece is a list of cells; a chained pair is one piece with two.
           Piece indices are shared by Move, Nails, Bombs, and Board. Reordering this
           list requires remapping those references; do not edit the returned arrays. */
        public IReadOnlyList<Cell[]> Pieces { get; internal set; }

        internal int[,] V;                                // [y, x], x in 0..W
        internal int[,] H;                                // [y, x], y in 0..H
        public int VJoint(int x, int y) => V[y, x];
        public int HJoint(int x, int y) => H[y, x];

        /* Wall segments: for each side, the lanes (column for U/D, row for L/R) that are sealed. */
        public IReadOnlyDictionary<Dir, int[]> Sealed { get; internal set; }
        /* piece index -> counter */
        public IReadOnlyDictionary<int, int> Nails { get; internal set; }
        public IReadOnlyDictionary<int, int> Bombs { get; internal set; }

        public IReadOnlyList<Move> Solution { get; internal set; }

        // Presentation data, carried through untouched.
        public int[] Colors { get; internal set; }        // per cell, y * W + x -> palette index
        public string[] Palette { get; internal set; }
        public string Art { get; internal set; }
        /* Picture the pieces are cut from (PRODUCT.md G1), a file name under
           StreamingAssets/LevelImages, or null for the plain colours. Look
           only: it never changes the version. */
        public string Image { get; internal set; }
        public LevelIntro Intro { get; internal set; }    // obstacle introduction, may be null
        public LevelIntro BoosterIntro { get; internal set; }
        public IReadOnlyDictionary<string, int> Boosters { get; internal set; }
        public IReadOnlyDictionary<string, int> Unlock { get; internal set; }

        // Generator outputs, kept for comparing prediction with play data.
        public int Load { get; internal set; }
        public int Open { get; internal set; }

        // SET40 v3: "zor bölüm" warning before the level, and the tutorial step (1, 2) that shows the hand.
        public bool Hard { get; internal set; }
        public int Tutorial { get; internal set; }
        /* PM_81/82 (sl100): the slot's role: lesson, normal, hard, veryhard, breather, combo; null in older sets. */
        public string Role { get; internal set; }
        /* PM_81: a copy standing in for a level not designed yet (41-100 until PM_82). */
        public bool Placeholder { get; internal set; }
        /* PM_82: the obstacle this level teaches (lock, chain, bomb, wall), or null. */
        public string Lesson { get; internal set; }

        public int CellCount => Width * Height;
        public bool OnBoard(Cell c) => c.X >= 0 && c.X < Width && c.Y >= 0 && c.Y < Height;

        internal LevelData WithTimerSeconds(int seconds)
        {
            if (TimerSeconds == seconds) return this;
            var level = CopyNextVersion();
            level.TimerSeconds = seconds;
            return level;
        }

        internal LevelData Clone() => (LevelData)MemberwiseClone();

        /* PM_127 §3.1 (the chain lesson's little scene): a look-only copy where the chained pair `piece` is two
           pieces: its first cell keeps the index, the second is appended (Pieces.Count). Never played. */
        public LevelData SplitForScene(int piece)
        {
            var level = Clone();
            var list = new List<Cell[]>(Pieces);
            var cells = list[piece];
            if (cells.Length < 2) return level;
            list[piece] = new[] { cells[0] };
            list.Add(new[] { cells[1] });
            level.Pieces = list;
            return level;
        }

        internal LevelData CopyNextVersion()
        {
            var level = (LevelData)MemberwiseClone();
            level.Version++;
            return level;
        }

        public override string ToString() => $"{Id} v{Version}";
    }

    public sealed class LevelIntro
    {
        public string Id;      // booster id for a booster intro, otherwise null
        public string Icon;
        public string Title;
        public string Body;
        public string Tip;
    }

    public sealed class LevelSet
    {
        public int Format { get; }
        public IReadOnlyList<LevelData> Levels { get; }

        readonly Dictionary<string, LevelData> _byId;

        internal LevelSet(int format, List<LevelData> levels)
        {
            Format = format;
            Levels = levels;
            _byId = new Dictionary<string, LevelData>(levels.Count);
            foreach (var l in levels) _byId.Add(l.Id, l);
        }

        public LevelData this[string id] => _byId[id];
        public bool TryGet(string id, out LevelData level) => _byId.TryGetValue(id, out level);
    }
}
