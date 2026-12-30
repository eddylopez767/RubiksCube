using System;
using RubiksCube.Core;

namespace RubiksCube.Runtime.Cube
{
    public interface ICubePresenter
    {
        void Bind(CubeSession session);
        void AnimateMove(Move move, float duration, Action onComplete);
        void ApplyInstant(CubeState state);
        bool IsAnimating { get; }
    }
}