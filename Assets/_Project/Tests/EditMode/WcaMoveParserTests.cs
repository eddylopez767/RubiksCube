using NUnit.Framework;
using RubiksCube.Core;

namespace RubiksCube.Core.Tests
{
    public sealed class WcaMoveParserTests
    {
        [TestCase("R", Face.R, 1)]
        [TestCase("R'", Face.R, 3)]
        [TestCase("U2", Face.U, 2)]
        public void TryParseToken_ParsesStandardTokens(string token, Face face, int turns)
        {
            Assert.IsTrue(WcaMoveParser.Instance.TryParseToken(token.AsSpan(), out var move));
            Assert.AreEqual(face, move.Face);
            Assert.AreEqual(turns, move.QuarterTurns);
        }

        [Test]
        public void TryParseSequence_ParsesWhitespaceSeparatedMoves()
        {
            Assert.IsTrue(WcaMoveParser.Instance.TryParseSequence("R U R' U'", out var moves, out var error));
            Assert.IsNull(error);
            Assert.AreEqual(4, moves.Count);
        }
    }
}