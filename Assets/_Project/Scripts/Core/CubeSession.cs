using System;
using System.Collections.Generic;

namespace RubiksCube.Core
{
    public enum SessionApplyResult
    {
        Applied,
        HistoryCapReached
    }

    public sealed class CubeSession
    {
        public const int MaxHistory = 1000;

        private readonly Stack<Move> _undo = new Stack<Move>();

        public CubeSession(CubeState initial = null)
        {
            State = initial?.Clone() ?? CubeState.Solved;
        }

        public CubeState State { get; private set; }
        public bool IsSolved => State.IsSolved;
        public int HistoryDepth => _undo.Count;
        public bool IsAtHistoryCap => _undo.Count >= MaxHistory;

        public SessionApplyResult Apply(Move move)
        {
            if (_undo.Count >= MaxHistory)
            {
                return SessionApplyResult.HistoryCapReached;
            }

            State = State.Apply(move);
            _undo.Push(move);
            return SessionApplyResult.Applied;
        }

        public bool TryUndo(out Move undone)
        {
            if (_undo.Count == 0)
            {
                undone = default;
                return false;
            }

            undone = _undo.Pop();
            State = State.Apply(undone.Inverse);
            return true;
        }

        public void Reset(CubeState state = null)
        {
            State = state?.Clone() ?? CubeState.Solved;
            _undo.Clear();
        }
    }
}