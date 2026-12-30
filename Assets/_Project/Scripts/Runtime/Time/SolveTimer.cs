using System;

namespace RubiksCube.Runtime.Time
{
    public sealed class SolveTimer : ISolveTimer
    {
        private TimeSpan _elapsed;
        private DateTime? _runningSince;
        private SolveTimerPhase _phase = SolveTimerPhase.IdleBeforeFirstMove;

        public SolveTimerPhase Phase => _phase;
        public TimeSpan Elapsed => _phase == SolveTimerPhase.Running && _runningSince.HasValue
            ? _elapsed + (DateTime.UtcNow - _runningSince.Value)
            : _elapsed;

        public void ResetForNewScramble()
        {
            _elapsed = TimeSpan.Zero;
            _runningSince = null;
            _phase = SolveTimerPhase.IdleBeforeFirstMove;
        }

        public void OnFirstMoveAfterScramble()
        {
            if (_phase != SolveTimerPhase.IdleBeforeFirstMove) return;
            _runningSince = DateTime.UtcNow;
            _phase = SolveTimerPhase.Running;
        }

        public void Pause()
        {
            if (_phase != SolveTimerPhase.Running) return;
            _elapsed = Elapsed;
            _runningSince = null;
            _phase = SolveTimerPhase.Paused;
        }

        public void Resume()
        {
            if (_phase != SolveTimerPhase.Paused) return;
            _runningSince = DateTime.UtcNow;
            _phase = SolveTimerPhase.Running;
        }

        public void StopSolved()
        {
            if (_phase == SolveTimerPhase.Running) _elapsed = Elapsed;
            _runningSince = null;
            _phase = SolveTimerPhase.StoppedSolved;
        }

        public string FormatElapsed()
        {
            var t = Elapsed;
            var minutes = (int)t.TotalMinutes;
            var seconds = t.Seconds;
            var cs = t.Milliseconds / 10;
            return $"{minutes:D2}:{seconds:D2}.{cs:D2}";
        }
    }
}