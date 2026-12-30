using UnityEngine;

namespace RubiksCube.Runtime.Camera
{
    public sealed class OrbitCameraController : MonoBehaviour, IOrbitCamera
    {
        [SerializeField] private Transform _target;
        [SerializeField] private float _orbitSpeed = 0.25f;

        private float _yaw;
        private float _pitch;

        public void Orbit(Vector2 delta)
        {
            _yaw += delta.x * _orbitSpeed;
            _pitch = Mathf.Clamp(_pitch - delta.y * _orbitSpeed, -80f, 80f);
            ApplyRotation();
        }

        public void SnapTo(SnapView view)
        {
            switch (view)
            {
                case SnapView.U: _pitch = -89f; _yaw = 0f; break;
                case SnapView.D: _pitch = 89f; _yaw = 0f; break;
                case SnapView.R: _pitch = 0f; _yaw = 90f; break;
                case SnapView.L: _pitch = 0f; _yaw = -90f; break;
                case SnapView.F: _pitch = 0f; _yaw = 0f; break;
                case SnapView.B: _pitch = 0f; _yaw = 180f; break;
                default: _pitch = -25f; _yaw = 35f; break;
            }

            ApplyRotation();
        }

        private void ApplyRotation()
        {
            if (_target == null) return;
            var rot = Quaternion.Euler(_pitch, _yaw, 0f);
            transform.position = _target.position + rot * new Vector3(0f, 0f, -6f);
            transform.LookAt(_target.position);
        }
    }
}