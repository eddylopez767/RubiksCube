using System;

namespace RubiksCube.Core
{
    public readonly struct Move : IEquatable<Move>
    {
        public Face Face { get; }
        public int QuarterTurns { get; }

        public Move(Face face, int quarterTurns)
        {
            if (quarterTurns < 1 || quarterTurns > 3)
            {
                throw new ArgumentOutOfRangeException(nameof(quarterTurns), "Quarter turns must be 1..3.");
            }

            Face = face;
            QuarterTurns = quarterTurns;
        }

        public int QuarterTurnCount => QuarterTurns == 2 ? 2 : 1;

        public Move Inverse => new Move(Face, QuarterTurns == 1 ? 3 : (QuarterTurns == 3 ? 1 : 2));

        public string ToWca()
        {
            return Face switch
            {
                Face.U => "U",
                Face.D => "D",
                Face.R => "R",
                Face.L => "L",
                Face.F => "F",
                Face.B => "B",
                _ => "?"
            } + (QuarterTurns == 2 ? "2" : QuarterTurns == 3 ? "'" : "");
        }

        public bool Equals(Move other) => Face == other.Face && QuarterTurns == other.QuarterTurns;

        public override bool Equals(object obj) => obj is Move other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Face, QuarterTurns);

        public override string ToString() => ToWca();
    }
}