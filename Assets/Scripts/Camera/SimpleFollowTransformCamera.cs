using UnityEngine;

namespace DominJgon.Camera
{
    [ExecuteInEditMode]
    public class SimpleFollowTransformCamera : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private Transform _rigBase;
        [SerializeField] private Transform _camera;
        [SerializeField] private Vector3 _targetWorldOffset = new (0f, 2f, 0f);

        private void LateUpdate()
        {
            if (!Application.isPlaying)
                if (_target == null || _rigBase == null || _camera == null)
                    return;
            _rigBase.position = _target.position;
            _camera.LookAt(_target.position + _targetWorldOffset, Vector3.up);
        }
    }
}