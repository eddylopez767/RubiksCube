using System.Collections.Generic;

namespace RubiksCube.Core
{
    public sealed class ScrambleGenerator : IScrambleGenerator
    {
        private static readonly Face[] Faces = { Face.U, Face.D, Face.R, Face.L, Face.F, Face.B };
        private readonly IMoveParser _parser = WcaMoveParser.Instance;

        public IReadOnlyList<Move> Generate(int minQuarterTurns = 20, IRandomSource rng = null)
        {
            rng ??= new DefaultRandomSource();
            var moves = new List<Move>();
            Face? lastFace = null;
            int qtCount = 0;

            while (qtCount < minQuarterTurns)
            {
                Face face;
                do
                {
                    face = Faces[rng.Next(0, Faces.Length)];
                } while (lastFace.HasValue && face == lastFace.Value);

                int turn = rng.Next(1, 4); // 1, 2, or 3
                var move = new Move(face, turn);
                moves.Add(move);
                qtCount += move.QuarterTurnCount;
                lastFace = face;
            }

            return moves;
        }

        public string ToNotation(IReadOnlyList<Move> moves)
        {
            if (moves == null || moves.Count == 0) return string.Empty;
            var parts = new string[moves.Count];
            for (int i = 0; i < moves.Count; i++)
            {
                parts[i] = moves[i].ToWca();
            }

            return string.Join(" ", parts);
        }

        public int CountQuarterTurns(IReadOnlyList<Move> moves)
        {
            int total = 0;
            foreach (var m in moves) total += m.QuarterTurnCount;
            return total;
        }
    }
}