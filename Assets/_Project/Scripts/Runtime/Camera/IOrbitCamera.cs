using UnityEngine;

namespace RubiksCube.Runtime.Camera
{
    public enum SnapView
    {
        U,
        D,
        R,
        L,
        F,
        B,
        DefaultThreeQuarter
    }

    public interface IOrbitCamera
    {
        void Orbit(Vector2 delta);
        void SnapTo(SnapView view);
    }
}