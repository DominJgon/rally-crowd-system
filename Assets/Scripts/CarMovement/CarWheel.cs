using UnityEngine;

namespace DominJgon.CarMovement
{
    public class CarWheel : MonoBehaviour
    {
        [SerializeField] private WheelCollider _wheelCollider;
        [SerializeField] private Transform _wheelGraphicsAnchor;

        [SerializeField] private bool _isDriving = true;
        [SerializeField] private bool _isSteering = true;
        [SerializeField] private float _maxSteerAngle;
        [SerializeField] private float _wheelRadius = 0.25f;

        public void SetTorque(float torque)
        {
            if(!_isDriving)
                return;
            
            _wheelCollider.motorTorque = torque;
        }

        public void SetSteer(float steerNormalizedValue)
        {
            if(!_isSteering)
                return;
            
            _wheelCollider.steerAngle = steerNormalizedValue * _maxSteerAngle;
        }
        
        public void LateUpdate()
        {
            _wheelCollider.GetWorldPose(out var position, out var rotation);
            _wheelGraphicsAnchor.position = position;
            _wheelGraphicsAnchor.rotation = rotation;
        }

        public void OnValidate()
        {
            if (_wheelCollider == null || _wheelGraphicsAnchor == null)
                return;

            _wheelCollider.radius = _wheelRadius;
            _wheelGraphicsAnchor.localScale = Vector3.one * _wheelRadius;
        }
    }
}