namespace RubiksCube.Runtime.Cube
{
    public interface ICubeInputGate
    {
        bool AcceptsInput { get; }
        void SetBlocked(bool blocked);
    }
}