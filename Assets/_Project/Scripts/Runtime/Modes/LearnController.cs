using RubiksCube.Core;
using RubiksCube.Core.Catalog;
using RubiksCube.Runtime.Cube;

namespace RubiksCube.Runtime.Modes
{
    public sealed class LearnController
    {
        private readonly CubeSession _session = new CubeSession();
        private readonly ICubePresenter _presenter;
        private readonly ICubeInputGate _inputGate;
        private TutorialRunner _runner;
        private LearnHintSession _hintSession = new LearnHintSession();

        public LearnController(ICubePresenter presenter, ICubeInputGate inputGate)
        {
            _presenter = presenter;
            _inputGate = inputGate;
            _presenter.Bind(_session);
        }

        public TutorialRunner Runner => _runner;
        public LearnHintSession HintSession => _hintSession;

        public bool TryStart(AlgorithmDefinition definition)
        {
            _session.Reset(CubeState.Solved);
            _runner = new TutorialRunner(definition, _session, WcaMoveParser.Instance);
            if (_runner.Failed)
            {
                return false;
            }

            _runner.EnterStep();
            _presenter.ApplyInstant(_session.State);
            _inputGate.SetBlocked(false);
            return true;
        }

        public StepAdvanceResult TryUserMove(Move move)
        {
            if (_runner == null || !_inputGate.AcceptsInput) return StepAdvanceResult.Failed;
            _inputGate.SetBlocked(true);
            var result = _runner.TryApplyUserMove(move);
            if (result != StepAdvanceResult.WrongMove && result != StepAdvanceResult.Failed)
            {
                _presenter.AnimateMove(move, 0.05f, () => _inputGate.SetBlocked(false));
            }
            else
            {
                _inputGate.SetBlocked(false);
            }
            return result;
        }

        public void SkipStep()
        {
            _runner?.SkipStep();
            _presenter.ApplyInstant(_session.State);
        }
    }
}