using System.Collections.Generic;
using RubiksCube.Core.Catalog;

namespace RubiksCube.Core
{
    public enum StepAdvanceResult
    {
        Advanced,
        WrongMove,
        Completed,
        Failed
    }

    public sealed class TutorialRunner
    {
        private readonly AlgorithmDefinition _definition;
        private readonly CubeSession _session;
        private readonly IMoveParser _parser;
        private readonly List<Move> _expectedMoves = new List<Move>();
        private int _subMoveIndex;

        public TutorialRunner(AlgorithmDefinition definition, CubeSession session, IMoveParser parser)
        {
            _definition = definition;
            _session = session;
            _parser = parser ?? WcaMoveParser.Instance;
            if (definition?.Steps == null || definition.Steps.Count == 0)
            {
                Failed = true;
            }
        }

        public bool Failed { get; private set; }
        public int StepIndex { get; private set; }
        public int SubMoveIndex => _subMoveIndex;
        public IReadOnlyList<Move> ExpectedMovesForCurrentStep => _expectedMoves;

        public void EnterStep()
        {
            if (Failed || StepIndex >= _definition.Steps.Count) return;

            var step = _definition.Steps[StepIndex];
            _session.Reset(CubeState.Solved);

            if (!string.IsNullOrWhiteSpace(step.SetupFromSolved))
            {
                if (!_parser.TryParseSequence(step.SetupFromSolved, out var setup, out _))
                {
                    Failed = true;
                    return;
                }

                foreach (var m in setup)
                {
                    _session.Apply(m);
                }
            }

            _expectedMoves.Clear();
            _subMoveIndex = 0;
            if (!_parser.TryParseSequence(step.ExpectedNotation, out var expected, out _))
            {
                Failed = true;
                return;
            }

            _expectedMoves.AddRange(expected);
        }

        public StepAdvanceResult TryApplyUserMove(Move move)
        {
            if (Failed) return StepAdvanceResult.Failed;
            if (StepIndex >= _definition.Steps.Count) return StepAdvanceResult.Completed;
            if (_expectedMoves.Count == 0)
            {
                EnterStep();
                if (Failed) return StepAdvanceResult.Failed;
            }

            if (_subMoveIndex >= _expectedMoves.Count) return StepAdvanceResult.Completed;

            var expected = _expectedMoves[_subMoveIndex];
            if (!move.Equals(expected))
            {
                return StepAdvanceResult.WrongMove;
            }

            _session.Apply(move);
            _subMoveIndex++;
            if (_subMoveIndex >= _expectedMoves.Count)
            {
                StepIndex++;
                if (StepIndex >= _definition.Steps.Count)
                {
                    return StepAdvanceResult.Completed;
                }

                EnterStep();
                return StepAdvanceResult.Advanced;
            }

            return StepAdvanceResult.Advanced;
        }

        public void SkipStep()
        {
            if (Failed) return;
            StepIndex++;
            if (StepIndex >= _definition.Steps.Count) return;
            EnterStep();
        }
    }
}