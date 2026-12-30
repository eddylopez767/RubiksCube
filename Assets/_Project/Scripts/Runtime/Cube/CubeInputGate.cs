namespace RubiksCube.Runtime.Cube
{
    public sealed class CubeInputGate : ICubeInputGate
    {
        private bool _blocked;

        public bool AcceptsInput => !_blocked;

        public void SetBlocked(bool blocked) => _blocked = blocked;
    }
}