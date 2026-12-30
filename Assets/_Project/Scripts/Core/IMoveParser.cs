using System;
using System.Collections.Generic;

namespace RubiksCube.Core
{
    public interface IMoveParser
    {
        bool TryParseToken(ReadOnlySpan<char> token, out Move move);
        bool TryParseSequence(string notation, out IReadOnlyList<Move> moves, out string error);
    }
}