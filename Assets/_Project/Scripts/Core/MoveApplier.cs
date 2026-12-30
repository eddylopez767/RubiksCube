namespace RubiksCube.Core
{
    /// <summary>
    /// Face-turn moves using Kociemba cubie multiplication (cp/co/ep/eo at each position).
    /// </summary>
    public static class MoveApplier
    {
        // Corner positions: 0 URF, 1 UFL, 2 ULB, 3 UBR, 4 DFR, 5 DFL, 6 DLB, 7 DBR
        private static readonly int[][] Cp =
        {
            new[] { 3, 0, 1, 2, 4, 5, 6, 7 }, // U
            new[] { 4, 1, 2, 0, 7, 5, 6, 3 }, // R
            new[] { 1, 5, 2, 3, 0, 4, 6, 7 }, // F
            new[] { 0, 1, 2, 3, 5, 6, 7, 4 }, // D
            new[] { 0, 2, 6, 3, 4, 1, 5, 7 }, // L
            new[] { 0, 1, 3, 7, 4, 5, 2, 6 }  // B
        };

        private static readonly int[][] Co =
        {
            new[] { 0, 0, 0, 0, 0, 0, 0, 0 },
            new[] { 2, 0, 0, 1, 1, 0, 0, 2 },
            new[] { 1, 2, 0, 0, 2, 1, 0, 0 },
            new[] { 0, 0, 0, 0, 0, 0, 0, 0 },
            new[] { 0, 1, 2, 0, 0, 2, 1, 0 },
            new[] { 0, 0, 1, 2, 0, 0, 2, 1 }
        };

        private static readonly int[][] Ep =
        {
            new[] { 3, 0, 1, 2, 4, 5, 6, 7, 8, 9, 10, 11 }, // U
            new[] { 11, 1, 2, 3, 8, 5, 6, 7, 4, 9, 10, 0 }, // R
            new[] { 0, 9, 2, 3, 4, 8, 6, 7, 1, 5, 10, 11 }, // F
            new[] { 0, 1, 2, 3, 5, 6, 7, 4, 8, 9, 10, 11 }, // D
            new[] { 0, 10, 2, 3, 4, 5, 9, 7, 8, 6, 1, 11 }, // L
            new[] { 0, 1, 11, 2, 4, 5, 6, 10, 8, 9, 3, 7 }  // B
        };

        private static readonly int[][] Eo =
        {
            new[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            new[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            new[] { 0, 1, 0, 0, 0, 1, 0, 0, 1, 1, 0, 0 },
            new[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            new[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            new[] { 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 1, 1 }
        };

        public static void Apply(CubeState state, Face face, int quarterTurns)
        {
            int idx = FaceIndex(face);
            for (int t = 0; t < quarterTurns; t++)
            {
                ApplyOnce(state, idx);
            }
        }

        public static void Apply(CubeState state, Move move) => Apply(state, move.Face, move.QuarterTurns);

        private static int FaceIndex(Face face) => face switch
        {
            Face.U => 0,
            Face.R => 1,
            Face.F => 2,
            Face.D => 3,
            Face.L => 4,
            Face.B => 5,
            _ => 0
        };

        private static void ApplyOnce(CubeState state, int faceIdx)
        {
            var cp = Cp[faceIdx];
            var co = Co[faceIdx];
            var ep = Ep[faceIdx];
            var eo = Eo[faceIdx];

            var oldC = (CornerCubie[])state.Corners.Clone();
            var oldE = (EdgeCubie[])state.Edges.Clone();

            for (int pos = 0; pos < 8; pos++)
            {
                int src = cp[pos];
                int ori = (oldC[src].Orientation + co[pos]) % 3;
                state.Corners[pos] = new CornerCubie(oldC[src].Piece, ori);
            }

            for (int pos = 0; pos < 12; pos++)
            {
                int src = ep[pos];
                int ori = (oldE[src].Orientation + eo[pos]) % 2;
                state.Edges[pos] = new EdgeCubie(oldE[src].Piece, ori);
            }
        }
    }
}