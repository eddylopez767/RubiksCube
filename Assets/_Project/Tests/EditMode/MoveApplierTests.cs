using NUnit.Framework;
using RubiksCube.Core;

namespace RubiksCube.Core.Tests
{
    public sealed class MoveApplierTests
    {
        [Test]
        public void Solved_RemainsSolved_After_U_Uprime()
        {
            var state = CubeState.Solved;
            state = state.Apply(new Move(Face.U, 1));
            state = state.Apply(new Move(Face.U, 3));
            Assert.IsTrue(state.IsSolved);
        }

        [Test]
        public void R_Then_RPrime_ReturnsSolved()
        {
            var state = CubeState.Solved;
            state = state.Apply(new Move(Face.R, 1));
            state = state.Apply(new Move(Face.R, 3));
            Assert.IsTrue(state.IsSolved);
        }

        [Test]
        public void FaceQuarterTurn_FourTimes_ReturnsSolved()
        {
            var state = CubeState.Solved;
            var move = new Move(Face.F, 1);
            for (int i = 0; i < 4; i++)
            {
                state = state.Apply(move);
            }

            Assert.IsTrue(state.IsSolved);
        }
    }
}