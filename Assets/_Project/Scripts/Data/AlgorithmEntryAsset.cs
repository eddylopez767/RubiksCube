using System.Collections.Generic;
using RubiksCube.Core.Catalog;
using UnityEngine;

namespace RubiksCube.Data
{
    [CreateAssetMenu(fileName = "AlgorithmEntry", menuName = "3x3 Cube Trainer/Algorithm Entry")]
    public sealed class AlgorithmEntryAsset : ScriptableObject
    {
        public string Id;
        public string Title;
        public string Description;
        public AlgorithmCategory Category;
        public string PhaseLabel;
        public List<AlgorithmStepAsset> Steps = new List<AlgorithmStepAsset>();
        public string AttributionUrl;

        public AlgorithmDefinition ToDefinition()
        {
            var steps = new List<TutorialStepDefinition>();
            foreach (var s in Steps)
            {
                steps.Add(new TutorialStepDefinition
                {
                    Instruction = s.Instruction,
                    ExpectedNotation = s.ExpectedNotation,
                    SetupFromSolved = s.SetupFromSolved,
                    HintNotation = s.HintNotation
                });
            }

            return new AlgorithmDefinition
            {
                Id = Id,
                Title = Title,
                Description = Description,
                Category = Category,
                PhaseLabel = PhaseLabel,
                Steps = steps,
                AttributionUrl = AttributionUrl
            };
        }
    }
}