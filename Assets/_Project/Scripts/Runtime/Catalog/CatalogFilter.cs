using System.Collections.Generic;
using System.Linq;
using RubiksCube.Core.Catalog;
using RubiksCube.Core.Profile;

namespace RubiksCube.Runtime.Catalog
{
    public static class CatalogFilter
    {
        public static IReadOnlyList<AlgorithmSummary> FilterForProfile(
            IReadOnlyList<AlgorithmSummary> source,
            SkillLevel skill,
            GoalFlags goals)
        {
            if (source == null) return new List<AlgorithmSummary>();
            var list = source.ToList();
            // Emphasis only — no locking per product verdict.
            if (goals.HasFlag(GoalFlags.LearnSolve))
            {
                list = list.OrderByDescending(s => s.Category == AlgorithmCategory.LblBeginner || s.Category == AlgorithmCategory.LblPhase).ToList();
            }
            else if (goals.HasFlag(GoalFlags.LearnAlgorithms))
            {
                list = list.OrderByDescending(s => s.Category == AlgorithmCategory.Oll || s.Category == AlgorithmCategory.Pll || s.Category == AlgorithmCategory.NamedAlgorithm).ToList();
            }

            if (skill == SkillLevel.Speedcuber)
            {
                list = list.OrderByDescending(s => s.Category != AlgorithmCategory.LblBeginner).ToList();
            }

            return list;
        }
    }
}