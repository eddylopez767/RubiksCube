using NUnit.Framework;
using RubiksCube.Runtime.Time;

namespace RubiksCube.Runtime.Tests
{
    public sealed class SolveTimerTests
    {
        [Test]
        public void Format_Displays_mmsscs()
        {
            var timer = new SolveTimer();
            timer.ResetForNewScramble();
            Assert.AreEqual("00:00.00", timer.FormatElapsed());
        }

        [Test]
        public void FirstMove_StartsRunningPhase()
        {
            var timer = new SolveTimer();
            timer.ResetForNewScramble();
            timer.OnFirstMoveAfterScramble();
            Assert.AreEqual(SolveTimerPhase.Running, timer.Phase);
        }
    }
}