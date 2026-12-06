using System.Linq;
using NUnit.Framework;
using ReverseSolver.Core;

namespace ReverseSolver.Core.Tests
{
    /* PM_132 §2: the hammer can't break a bomb's piece or a locked one (nothing spent); on a chained piece only the
       hit end breaks and the other stays as a plain piece. &cekiceski=1 (HammerOldRule) keeps the old rule. */
    public sealed class Pm132Tests
    {
        /* 3 x 2, flat joints: 0 (0,0) bomb 5, 1 (1,0) lock 3, 2 chained (2,0)+(0,1), 3 (1,1), 4 (2,1). */
        static GameSession Session()
        {
            var level = LevelParser.Parse("{\"format\":1,\"levels\":[{\"id\":\"H\",\"version\":1,\"lv\":40,\"w\":3,\"h\":2,\"timer\":60," +
                "\"boosters\":{\"scissors\":0,\"wand\":0,\"hammer\":3,\"clock\":0}," +
                "\"pieces\":[[[0,0]],[[1,0]],[[2,0],[0,1]],[[1,1]],[[2,1]]]," +
                "\"vEdge\":[[null,0,0,null],[null,0,0,null]],\"hEdge\":[[null,null,null],[0,0,0],[null,null,null]]," +
                "\"bombs\":{\"0\":5},\"nails\":{\"1\":3}}]}").Levels[0];
            return new GameSession(level, 1, "test", new Mulberry32(1));
        }

        [Test]
        public void TheHammerCantBreakABomb()
        {
            var s = Session();
            Assert.That(s.UseHammer(0), Is.EqualTo(CommandResult.Unbreakable));
            Assert.That(s.Board.IsPresent(0), Is.True);
            Assert.That(s.Stock(Booster.Hammer), Is.EqualTo(3), "nothing spent");
            Assert.That(s.Moves, Is.EqualTo(0));
            Assert.That(s.Events.Any(e => e.Kind == EventKind.HammerRefused && e.Piece == 0 && e.Value == 1), Is.True);
        }

        [Test]
        public void TheHammerCantBreakALock()
        {
            var s = Session();
            Assert.That(s.UseHammer(1), Is.EqualTo(CommandResult.Unbreakable));
            Assert.That(s.Board.IsPresent(1), Is.True);
            Assert.That(s.Stock(Booster.Hammer), Is.EqualTo(3));
            Assert.That(s.Events.Any(e => e.Kind == EventKind.HammerRefused && e.Piece == 1 && e.Value == 2), Is.True);
        }

        [Test]
        public void OnAChainOnlyTheHitEndBreaksAndTheOtherIsPlain()
        {
            var s = Session();
            Assert.That(TravelRule.Limit(s.Board, 2, Dir.R).Exit, Is.False, "chained: (0,1) runs into (1,1)");
            Assert.That(s.UseHammer(2, 1 * 3 + 0), Is.EqualTo(CommandResult.Ok));   // the (0,1) end
            Assert.That(s.Board.IsPresent(2), Is.True, "the other end stays");
            Assert.That(s.Board.CellsOf(2), Is.EqualTo(new[] { new Cell(2, 0) }));
            Assert.That(s.Board.PieceAt(new Cell(0, 1)), Is.EqualTo(-1));
            Assert.That(s.Board.PieceAt(new Cell(2, 0)), Is.EqualTo(2));
            Assert.That(s.Moves, Is.EqualTo(1));
            Assert.That(s.Stock(Booster.Hammer), Is.EqualTo(2));
            Assert.That(s.Events.Any(e => e.Kind == EventKind.ChainBroken && e.Piece == 2 && e.Value == 3), Is.True);
            Assert.That(TravelRule.Limit(s.Board, 2, Dir.R).Exit, Is.True, "a plain piece now: it leaves on its own");
            Assert.That(s.TryExit(2, Dir.R), Is.EqualTo(CommandResult.Ok));
        }

        [Test]
        public void TheOldRuleBreaksAnyPieceWhole()
        {
            var s = Session();
            s.HammerOldRule = true;
            Assert.That(s.UseHammer(0), Is.EqualTo(CommandResult.Ok));
            Assert.That(s.Board.IsPresent(0), Is.False);
            Assert.That(s.UseHammer(2, 3), Is.EqualTo(CommandResult.Ok));
            Assert.That(s.Board.IsPresent(2), Is.False, "old rule: the whole chain goes");
        }

        [Test]
        public void ARewindBringsTheBrokenChainBack()
        {
            var s = Session();
            var copy = s.Board.Clone();
            s.UseHammer(2, 3);
            s.Board.CopyFrom(copy);
            Assert.That(s.Board.CellsOf(2).Length, Is.EqualTo(2));
            Assert.That(s.Board.PieceAt(new Cell(0, 1)), Is.EqualTo(2));
        }
    }
}
