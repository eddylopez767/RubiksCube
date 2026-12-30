using System;
using System.Collections.Generic;

namespace RubiksCube.Core
{
    public sealed class WcaMoveParser : IMoveParser
    {
        public static WcaMoveParser Instance { get; } = new WcaMoveParser();

        public bool TryParseToken(ReadOnlySpan<char> token, out Move move)
        {
            move = default;
            if (token.Length == 0) return false;

            Face face;
            switch (token[0])
            {
                case 'U': face = Face.U; break;
                case 'D': face = Face.D; break;
                case 'R': face = Face.R; break;
                case 'L': face = Face.L; break;
                case 'F': face = Face.F; break;
                case 'B': face = Face.B; break;
                default: return false;
            }

            int quarterTurns = 1;
            if (token.Length == 1)
            {
                move = new Move(face, quarterTurns);
                return true;
            }

            if (token.Length == 2)
            {
                char suffix = token[1];
                if (suffix == '\'')
                {
                    quarterTurns = 3;
                    move = new Move(face, quarterTurns);
                    return true;
                }

                if (suffix == '2')
                {
                    quarterTurns = 2;
                    move = new Move(face, quarterTurns);
                    return true;
                }
            }

            return false;
        }

        public bool TryParseSequence(string notation, out IReadOnlyList<Move> moves, out string error)
        {
            error = null;
            var list = new List<Move>();
            if (string.IsNullOrWhiteSpace(notation))
            {
                moves = list;
                return true;
            }

            var parts = notation.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            foreach (var part in parts)
            {
                if (!TryParseToken(part.AsSpan(), out var move))
                {
                    error = $"Invalid move token: {part}";
                    moves = null;
                    return false;
                }

                list.Add(move);
            }

            moves = list;
            return true;
        }
    }
}