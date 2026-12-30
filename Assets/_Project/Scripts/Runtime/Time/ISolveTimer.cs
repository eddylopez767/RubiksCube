using System;

namespace RubiksCube.Runtime.Time
{
    public enum SolveTimerPhase
    {
        IdleBeforeFirstMove,
        Running,
        Paused,
        StoppedSolved
    }

    public interface ISolveTimer
    {
        SolveTimerPhase Phase { get; }
        TimeSpan Elapsed { get; }
        void ResetForNewScramble();
        void OnFirstMoveAfterScramble();
        void Pause();
        void Resume();
        void StopSolved();
        string FormatElapsed();
    }
}