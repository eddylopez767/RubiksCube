using System;
using System.Linq;

namespace RubiksCube.Core
{
  public sealed class CubeState : IEquatable<CubeState>
    {
        public CornerCubie[] Corners { get; }
        public EdgeCubie[] Edges { get; }

        public CubeState(CornerCubie[] corners, EdgeCubie[] edges)
        {
            if (corners == null || corners.Length != 8) throw new ArgumentException("Expected 8 corners.");
            if (edges == null || edges.Length != 12) throw new ArgumentException("Expected 12 edges.");
            Corners = corners.ToArray();
            Edges = edges.ToArray();
        }

        private CubeState(CornerCubie[] corners, EdgeCubie[] edges, bool _)
        {
            Corners = corners;
            Edges = edges;
        }

        public static CubeState Solved
        {
            get
            {
                var corners = new CornerCubie[8];
                var edges = new EdgeCubie[12];
                for (int i = 0; i < 8; i++) corners[i] = new CornerCubie(i, 0);
                for (int i = 0; i < 12; i++) edges[i] = new EdgeCubie(i, 0);
                return new CubeState(corners, edges, false);
            }
        }

        public bool IsSolved
        {
            get
            {
                for (int i = 0; i < 8; i++)
                {
                    if (Corners[i].Piece != i || Corners[i].Orientation != 0) return false;
                }

                for (int i = 0; i < 12; i++)
                {
                    if (Edges[i].Piece != i || Edges[i].Orientation != 0) return false;
                }

                return true;
            }
        }

        public CubeState Clone() => new CubeState(Corners, Edges, false);

        public CubeState Apply(Move move)
        {
            var next = Clone();
            MoveApplier.Apply(next, move.Face, move.QuarterTurns);
            return next;
        }

        public bool Equals(CubeState other)
        {
            if (other == null) return false;
            for (int i = 0; i < 8; i++)
            {
                if (!Corners[i].Equals(other.Corners[i])) return false;
            }

            for (int i = 0; i < 12; i++)
            {
                if (!Edges[i].Equals(other.Edges[i])) return false;
            }

            return true;
        }

        public override bool Equals(object obj) => obj is CubeState other && Equals(other);

        public override int GetHashCode()
        {
            var hash = new HashCode();
            foreach (var c in Corners)
            {
                hash.Add(c.Piece);
                hash.Add(c.Orientation);
            }

            foreach (var e in Edges)
            {
                hash.Add(e.Piece);
                hash.Add(e.Orientation);
            }

            return hash.ToHashCode();
        }
    }
}