using UnityEngine;

namespace DominJgon.CarMovement
{
    public class CarController : MonoBehaviour
    {
        [SerializeField] private CarWheel[] _carWheelArray;
        [SerializeField] private Rigidbody _carRigidbody;
        [SerializeField] private Transform _centerOfMass;

        [Header("Engine")] 
        [SerializeField] private float _maxTorque = 400f;
        
        private float _throttle;
        private float _steer;
        
        public void SetThrottle(float throttleValue) => _throttle = throttleValue;
        public void SetSteer(float steerValue) => _steer = steerValue;

        private void Update()
        {
            if(_centerOfMass != null)
                _carRigidbody.centerOfMass = _centerOfMass.localPosition;
            
            float appliedTorque = _throttle * _maxTorque;
            
            foreach (CarWheel wheel in _carWheelArray)
            {
                wheel.SetTorque(appliedTorque);
                wheel.SetSteer(_steer);
            }
        }
    }
}