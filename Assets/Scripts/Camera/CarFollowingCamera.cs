using UnityEngine;

namespace DominJgon.Camera
{
    [ExecuteInEditMode]
    public class CarFollowingCamera : MonoBehaviour
    {
        [SerializeField] private Rigidbody _carRigidbody;
        [SerializeField] private Transform _followPoint;
        [SerializeField] private Transform _cameraRoot;
        [SerializeField] private Transform _cameraAnchor;
        [SerializeField] private Transform _cameraLookTarget;
        [SerializeField] private float _followDistance = 10f;
        [SerializeField] private float _followHeightOffset = 5f;
        [SerializeField] private float _rotationSmoothing = 1f;
        [SerializeField] private float _positionSmoothing = 1f;
        [SerializeField] private float _velocityLookAhead = 0.5f;
        [SerializeField] private float _forwardLookAheadDistance = 3f;
        [SerializeField] private float _minimumRigidbodyVelocityToUpdate = 0.05f;

        private Quaternion _lookRotation = Quaternion.identity;

        private void Update()
        {
            if(Application.isPlaying)
                return;
            
            if (_cameraAnchor != null)
                _cameraAnchor.localPosition = new Vector3(0f, _followHeightOffset, _followDistance);
            if (_cameraAnchor != null && _followPoint != null && _carRigidbody != null)
                _cameraAnchor.rotation =
                    Quaternion.LookRotation(_cameraLookTarget.position - _cameraAnchor.position, Vector3.up);
        }

        private void LateUpdate()
        {
            if(!Application.isPlaying)
                return;
            
            Vector3 planarVelocity = _carRigidbody.linearVelocity;
            planarVelocity.y = 0;

            if(planarVelocity.magnitude < 0.025f)
                return;
            
            Quaternion targetLookRotation = Quaternion.LookRotation(planarVelocity, Vector3.up);
            _lookRotation =
                Quaternion.Slerp(transform.rotation, targetLookRotation, Time.deltaTime / _rotationSmoothing);

            Vector3 smoothedPosition = Vector3.Lerp(_cameraRoot.position, _followPoint.position,
                Time.deltaTime / _positionSmoothing);

            transform.position = smoothedPosition;
            transform.rotation = _lookRotation;

            _cameraLookTarget.position = _followPoint.position + _carRigidbody.linearVelocity * _velocityLookAhead +
                                         _carRigidbody.transform.forward * _forwardLookAheadDistance;

            _cameraAnchor.localPosition = new Vector3(0, _followHeightOffset, -_followDistance);

            if (_carRigidbody.linearVelocity.magnitude > _minimumRigidbodyVelocityToUpdate)
                _cameraAnchor.rotation =
                    Quaternion.LookRotation(_cameraLookTarget.position - _cameraAnchor.position, Vector3.up);
        }
    }
}