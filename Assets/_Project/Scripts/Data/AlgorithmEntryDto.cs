using System;
using System.Collections.Generic;

namespace RubiksCube.Data
{
    [Serializable]
    public sealed class AlgorithmStepDto
    {
        public string instruction;
        public string expectedNotation;
        public string setupFromSolved;
        public string hintNotation;
    }

    [Serializable]
    public sealed class AlgorithmEntryDto
    {
        public string id;
        public string title;
        public string description;
        public string category;
        public string phaseLabel;
        public List<AlgorithmStepDto> steps;
        public string attributionUrl;
    }

    [Serializable]
    public sealed class AlgorithmCatalogDto
    {
        public CatalogBundleMeta meta;
        public List<AlgorithmEntryDto> entries;
    }
}