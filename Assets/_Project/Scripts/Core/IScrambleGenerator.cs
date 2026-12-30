using System.Collections.Generic;

namespace RubiksCube.Core
{
    public interface IScrambleGenerator
    {
        IReadOnlyList<Move> Generate(int minQuarterTurns = 20, IRandomSource rng = null);
        string ToNotation(IReadOnlyList<Move> moves);
    }
}