using System;
using System.Collections;
using RubiksCube.Core;
using UnityEngine;

namespace RubiksCube.Runtime.Cube
{
    public sealed class CubePresenter : MonoBehaviour, ICubePresenter
    {
        [SerializeField] private float _moveDuration = 0.18f;
        private CubeSession _session;
        private bool _animating;

        public bool IsAnimating => _animating;

        public void Bind(CubeSession session) => _session = session;

        public void ApplyInstant(CubeState state)
        {
            _session?.Reset(state);
            // Visual sync hook for cubie prefab layout (phase 2 polish).
        }

        public void AnimateMove(Move move, float duration, Action onComplete)
        {
            if (_animating)
            {
                onComplete?.Invoke();
                return;
            }

            StartCoroutine(AnimateRoutine(move, duration <= 0 ? _moveDuration : duration, onComplete));
        }

        private IEnumerator AnimateRoutine(Move move, float duration, Action onComplete)
        {
            _animating = true;
            // Domain state is applied by mode controllers before animation; presenter drives visuals only.
            yield return new WaitForSeconds(duration);
            _animating = false;
            onComplete?.Invoke();
        }
    }
}