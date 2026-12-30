using System;
using System.Collections.Generic;
using RubiksCube.Core;
using RubiksCube.Runtime.Cube;
using RubiksCube.Runtime.Time;
using UnityEngine;

namespace RubiksCube.Runtime.Modes
{
    public sealed class PlaygroundController
    {
        private readonly CubeSession _session = new CubeSession();
        private readonly IScrambleGenerator _scramble = new ScrambleGenerator();
        private readonly ICubePresenter _presenter;
        private readonly ICubeInputGate _inputGate;
        private readonly ISolveTimer _timer;

        private IReadOnlyList<Move> _scrambleMoves = Array.Empty<Move>();
        private bool _scramblePlaying;
        private int _scrambleIndex;

        public PlaygroundController(ICubePresenter presenter, ICubeInputGate inputGate, ISolveTimer timer)
        {
            _presenter = presenter;
            _inputGate = inputGate;
            _timer = timer;
            _presenter.Bind(_session);
        }

        public CubeSession Session => _session;
        public string ScrambleNotation => _scramble.ToNotation(_scrambleMoves);
        public bool IsScramblePlaying => _scramblePlaying;

        public void Enter()
        {
            NewScramble();
        }

        public void NewScramble()
        {
            _session.Reset(CubeState.Solved);
            _scrambleMoves = _scramble.Generate();
            _timer.ResetForNewScramble();
            _scrambleIndex = 0;
            _scramblePlaying = true;
            _inputGate.SetBlocked(true);
            PlayNextScrambleMove();
        }

        public void SkipScramble()
        {
            foreach (var m in _scrambleMoves)
            {
                _session.Apply(m);
            }

            FinishScramble();
        }

        public void FastForwardScramble()
        {
            while (_scrambleIndex < _scrambleMoves.Count)
            {
                _session.Apply(_scrambleMoves[_scrambleIndex++]);
            }

            FinishScramble();
        }

        public SessionApplyResult TryUserMove(Move move)
        {
            if (!_inputGate.AcceptsInput) return SessionApplyResult.HistoryCapReached;
            if (_scramblePlaying) return SessionApplyResult.HistoryCapReached;

            var result = _session.Apply(move);
            if (result == SessionApplyResult.Applied)
            {
                _timer.OnFirstMoveAfterScramble();
                _presenter.AnimateMove(move, 0.05f, () =>
                {
                    if (_session.IsSolved) _timer.StopSolved();
                });
            }

            return result;
        }

        public bool TryUndo(out Move undone)
        {
            if (_scramblePlaying)
            {
                undone = default;
                return false;
            }

            return _session.TryUndo(out undone);
        }

        private void PlayNextScrambleMove()
        {
            if (_scrambleIndex >= _scrambleMoves.Count)
            {
                FinishScramble();
                return;
            }

            var move = _scrambleMoves[_scrambleIndex++];
            _session.Apply(move);
            _presenter.AnimateMove(move, 0.05f, PlayNextScrambleMove);
        }

        private void FinishScramble()
        {
            _scramblePlaying = false;
            _scrambleIndex = _scrambleMoves.Count;
            _inputGate.SetBlocked(false);
        }
    }
}