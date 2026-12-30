using System.Collections.Generic;
using RubiksCube.Core.Catalog;
using RubiksCube.Data;

namespace RubiksCube.Runtime.Catalog
{
    public sealed class AlgorithmSummary
    {
        public string Id;
        public string Title;
        public AlgorithmCategory Category;
        public string PhaseLabel;
    }

    public sealed class CatalogItemError
    {
        public string Id;
        public string Message;
    }

    public readonly struct CatalogLoadResult
    {
        public CatalogLoadResult(bool isUsable, bool isComplete, IReadOnlyList<CatalogItemError> errors)
        {
            IsUsable = isUsable;
            IsComplete = isComplete;
            Errors = errors;
        }

        public bool IsUsable { get; }
        public bool IsComplete { get; }
        public IReadOnlyList<CatalogItemError> Errors { get; }
    }

    public sealed class AlgorithmCatalog
    {
        private readonly Dictionary<string, AlgorithmDefinition> _definitions = new Dictionary<string, AlgorithmDefinition>();
        private readonly List<AlgorithmSummary> _summaries = new List<AlgorithmSummary>();
        private readonly List<CatalogItemError> _errors = new List<CatalogItemError>();

        public int CatalogVersion { get; private set; }

        public CatalogLoadResult Load(AlgorithmCatalogAsset asset)
        {
            _definitions.Clear();
            _summaries.Clear();
            _errors.Clear();
            CatalogVersion = asset != null ? asset.CatalogVersion : 0;

            if (asset == null || asset.Entries == null)
            {
                return new CatalogLoadResult(false, false, _errors);
            }

            foreach (var entry in asset.Entries)
            {
                if (entry == null)
                {
                    _errors.Add(new CatalogItemError { Id = "(null)", Message = "Null entry reference." });
                    continue;
                }

                try
                {
                    var def = entry.ToDefinition();
                    _definitions[def.Id] = def;
                    _summaries.Add(new AlgorithmSummary
                    {
                        Id = def.Id,
                        Title = def.Title,
                        Category = def.Category,
                        PhaseLabel = def.PhaseLabel
                    });
                }
                catch (System.Exception ex)
                {
                    _errors.Add(new CatalogItemError { Id = entry.Id, Message = ex.Message });
                }
            }

            bool usable = _definitions.Count > 0;
            bool complete = _errors.Count == 0;
            return new CatalogLoadResult(usable, complete, _errors);
        }

        public IReadOnlyList<AlgorithmSummary> List() => _summaries;

        public bool TryGet(string id, out AlgorithmDefinition def) => _definitions.TryGetValue(id, out def);
    }
}