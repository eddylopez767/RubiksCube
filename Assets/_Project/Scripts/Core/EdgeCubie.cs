namespace RubiksCube.Core
{
    public readonly struct EdgeCubie
    {
        public int Piece { get; }
        public int Orientation { get; }

        public EdgeCubie(int piece, int orientation)
        {
            Piece = piece;
            Orientation = orientation % 2;
            if (Orientation < 0)
            {
                Orientation += 2;
            }
        }

        public EdgeCubie WithOrientation(int delta) => new EdgeCubie(Piece, Orientation + delta);
    }
}