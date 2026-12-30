using NUnit.Framework;
using RubiksCube.Core;

namespace RubiksCube.Core.Tests
{
    public sealed class ScrambleGeneratorTests
    {
        [Test]
        public void Generate_MeetsMinimumQuarterTurns()
        {
            var gen = new ScrambleGenerator();
            var moves = gen.Generate(20, new DefaultRandomSource(42));
            Assert.GreaterOrEqual(gen.CountQuarterTurns(moves), 20);
        }

        [Test]
        public void Generate_DoesNotRepeatSameFace()
        {
            var gen = new ScrambleGenerator();
            var moves = gen.Generate(20, new DefaultRandomSource(7));
            Face? last = null;
            foreach (var m in moves)
            {
                if (last.HasValue) Assert.AreNotEqual(last.Value, m.Face);
                last = m.Face;
            }
        }

        [Test]
        public void QuarterTurnCount_Counts180AsTwo()
        {
            var m90 = new Move(Face.R, 1);
            var m180 = new Move(Face.R, 2);
            Assert.AreEqual(1, m90.QuarterTurnCount);
            Assert.AreEqual(2, m180.QuarterTurnCount);
        }
    }
}