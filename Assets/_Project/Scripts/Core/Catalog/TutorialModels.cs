using System.Collections.Generic;

namespace RubiksCube.Core.Catalog
{
    public enum AlgorithmCategory
    {
        LblBeginner,
        LblPhase,
        Oll,
        Pll,
        NamedAlgorithm
    }

    public sealed class TutorialStepDefinition
    {
        public string Instruction;
        public string ExpectedNotation;
        public string SetupFromSolved;
        public string HintNotation;
    }

    public sealed class AlgorithmDefinition
    {
        public string Id;
        public string Title;
        public string Description;
        public AlgorithmCategory Category;
        public string PhaseLabel;
        public IReadOnlyList<TutorialStepDefinition> Steps;
        public string AttributionUrl;
    }
}