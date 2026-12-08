using System.Collections.Generic;

namespace ReverseSolver.Core
{
    /// <summary>Mutable occupancy and joint state used by geometric rules and solvers.</summary>
    /// <remarks>
    /// Requires valid geometry: distinct, in-bounds piece cells and correctly sized joints.
    /// Construction does not validate these conditions. Level is shared and its geometry
    /// must remain unchanged while boards use it. Session counters are stored elsewhere.
    /// </remarks>
    public sealed class Board
    {
        public LevelData Level { get; }

        readonly bool[] _present;
        readonly int[] _owner;          // cell index -> piece, -1 when empty
        /* PM_132 §2: a piece's cells now; the level's until the hammer breaks one end of a chained piece. */
        readonly Cell[][] _cells;
        readonly int[,] _v, _h;

        public int PresentCount { get; private set; }
        /* PM_137 §3: the pieces the player sees: a chained piece is two (or more) on the board, one in PresentCount.
           The HUD's "Pieces" counter shows this (a chained pair leaving takes it down by 2, a broken end by 1). */
        public int CellsLeft { get; private set; }

        public Board(LevelData level)
        {
            Level = level;
            _present = new bool[level.Pieces.Count];
            _owner = new int[level.CellCount];
            _cells = new Cell[level.Pieces.Count][];
            for (int i = 0; i < _owner.Length; i++) _owner[i] = -1;
            for (int p = 0; p < level.Pieces.Count; p++)
            {
                _present[p] = true;
                _cells[p] = level.Pieces[p];
                foreach (var c in level.Pieces[p]) _owner[c.Y * level.Width + c.X] = p;
                CellsLeft += level.Pieces[p].Length;
            }
            PresentCount = level.Pieces.Count;
            _v = (int[,])level.V.Clone();
            _h = (int[,])level.H.Clone();
        }

        Board(Board other)
        {
            Level = other.Level;
            _present = (bool[])other._present.Clone();
            _owner = (int[])other._owner.Clone();
            _cells = (Cell[][])other._cells.Clone();
            _v = (int[,])other._v.Clone();
            _h = (int[,])other._h.Clone();
            PresentCount = other.PresentCount;
            CellsLeft = other.CellsLeft;
        }

        /// <summary>Copies presence, occupancy, current joints, and the remaining count.</summary>
        /// <remarks>
        /// Removing pieces or editing joints on the copy does not change the source.
        /// Both boards share the same Level reference; level data is not deep-copied.
        /// </remarks>
        public Board Clone() => new Board(this);

        /* PM_130 §2.1: back to an earlier copy of the same level, in place (the session's rewind keeps its Board). */
        internal void CopyFrom(Board other)
        {
            if (other.Level != Level) throw new System.ArgumentException("another level's board");
            System.Array.Copy(other._present, _present, _present.Length);
            System.Array.Copy(other._owner, _owner, _owner.Length);
            System.Array.Copy(other._cells, _cells, _cells.Length);
            System.Array.Copy(other._v, _v, _v.Length);
            System.Array.Copy(other._h, _h, _h.Length);
            PresentCount = other.PresentCount;
            CellsLeft = other.CellsLeft;
        }

        public bool IsPresent(int piece) => _present[piece];

        /* Present pieces in ascending index order, the order the web game's Set iterates in. */
        public IEnumerable<int> PresentPieces()
        {
            for (int p = 0; p < _present.Length; p++)
                if (_present[p]) yield return p;
        }

        /// <summary>Original piece index, or -1 for an empty or out-of-bounds cell.</summary>
        public int PieceAt(Cell c) => Level.OnBoard(c) ? _owner[c.Y * Level.Width + c.X] : -1;

        /// <summary>Empties a present piece; removing it again has no effect.</summary>
        /// <remarks>
        /// Requires a valid original piece index. Does not check exit directions, nails,
        /// bombs, or move legality, and does not change joints or renumber other pieces.
        /// </remarks>
        public void Remove(int piece)
        {
            if (!_present[piece]) return;
            _present[piece] = false;
            PresentCount--;
            CellsLeft -= _cells[piece].Length;
            foreach (var c in _cells[piece]) _owner[c.Y * Level.Width + c.X] = -1;
        }

        /// <summary>The piece's cells now (a chained piece the hammer broke keeps only its other ends).</summary>
        public Cell[] CellsOf(int piece) => _cells[piece];

        /* PM_132 §2: one end of a chained piece breaks; the piece keeps its other cells (one left: a plain piece). */
        internal void BreakCell(int piece, Cell cell)
        {
            var old = _cells[piece];
            if (!_present[piece] || old.Length < 2) return;
            var keep = new Cell[old.Length - 1];
            int k = 0;
            foreach (var c in old) if (!(c.X == cell.X && c.Y == cell.Y) && k < keep.Length) keep[k++] = c;
            if (k != keep.Length) return;   // not one of its cells
            _cells[piece] = keep;
            _owner[cell.Y * Level.Width + cell.X] = -1;
            CellsLeft--;
        }

        public int VJoint(int x, int y) => _v[y, x];
        public int HJoint(int x, int y) => _h[y, x];
        internal void SetVJoint(int x, int y, int value) => _v[y, x] = value;
        internal void SetHJoint(int x, int y, int value) => _h[y, x] = value;
    }
}
