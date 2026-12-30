using UnityEngine;

namespace RubiksCube.Data
{
    [System.Serializable]
    public sealed class AlgorithmStepAsset
    {
        public string Instruction;
        [TextArea] public string ExpectedNotation;
        public string SetupFromSolved;
        public string HintNotation;
    }
}