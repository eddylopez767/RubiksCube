using System.Collections.Generic;
using NUnit.Framework;
using RubiksCube.Core;
using RubiksCube.Core.Catalog;

namespace RubiksCube.Core.Tests
{
    public sealed class TutorialRunnerTests
    {
        [Test]
        public void StrictMatch_WrongMoveDoesNotAdvance()
        {
            var def = new AlgorithmDefinition
            {
                Id = "test",
                Title = "Test",
                Steps = new List<TutorialStepDefinition>
                {
                    new TutorialStepDefinition { ExpectedNotation = "R U R' U'" }
                }
            };

            var session = new CubeSession();
            var runner = new TutorialRunner(def, session, WcaMoveParser.Instance);
            runner.EnterStep();

            var result = runner.TryApplyUserMove(new Move(Face.L, 1));
            Assert.AreEqual(StepAdvanceResult.WrongMove, result);
            Assert.AreEqual(0, runner.SubMoveIndex);
        }

        [Test]
        public void SetupFromSolved_AppliedOnEnterStep()
        {
            var def = new AlgorithmDefinition
            {
                Id = "setup",
                Title = "Setup",
                Steps = new List<TutorialStepDefinition>
                {
                    new TutorialStepDefinition
                    {
                        SetupFromSolved = "R",
                        ExpectedNotation = "R'"
                    }
                }
            };

            var session = new CubeSession();
            var runner = new TutorialRunner(def, session, WcaMoveParser.Instance);
            runner.EnterStep();
            Assert.IsFalse(session.IsSolved);
            Assert.AreEqual(StepAdvanceResult.Completed, runner.TryApplyUserMove(new Move(Face.R, 3)));
        }
    }
}