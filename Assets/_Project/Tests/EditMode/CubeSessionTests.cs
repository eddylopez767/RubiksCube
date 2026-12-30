using NUnit.Framework;
using RubiksCube.Core;

namespace RubiksCube.Core.Tests
{
    public sealed class CubeSessionTests
    {
        [Test]
        public void Apply_StopsAtMaxHistory()
        {
            var session = new CubeSession();
            var move = new Move(Face.R, 1);
            for (int i = 0; i < CubeSession.MaxHistory; i++)
            {
                Assert.AreEqual(SessionApplyResult.Applied, session.Apply(move));
            }

            Assert.AreEqual(SessionApplyResult.HistoryCapReached, session.Apply(move));
            Assert.AreEqual(CubeSession.MaxHistory, session.HistoryDepth);
        }

        [Test]
        public void Undo_ReversesMoves()
        {
            var session = new CubeSession();
            session.Apply(new Move(Face.R, 1));
            Assert.IsTrue(session.TryUndo(out var undone));
            Assert.AreEqual(Face.R, undone.Face);
            Assert.IsTrue(session.IsSolved);
        }
    }
}