namespace RubiksCube.Core
{
    public readonly struct CornerCubie
    {
        public int Piece { get; }
        public int Orientation { get; }

        public CornerCubie(int piece, int orientation)
        {
            Piece = piece;
            Orientation = orientation % 3;
            if (Orientation < 0)
            {
                Orientation += 3;
            }
        }

        public CornerCubie WithOrientation(int delta) => new CornerCubie(Piece, Orientation + delta);
    }
}