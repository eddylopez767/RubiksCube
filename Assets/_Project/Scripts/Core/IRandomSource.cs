namespace RubiksCube.Core
{
    public interface IRandomSource
    {
        int Next(int minInclusive, int maxExclusive);
    }
}