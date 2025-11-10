using UnityEngine;

namespace DominJgon.CarMovement
{
    public class CarPlayerInput : MonoBehaviour
    {
        [SerializeField] private float _steerSpeed = 30f;
        [SerializeField] private CarController _carController;
        
        private InputSystem_Actions _input;

        private float _throttleRawValue;
        private float _steerRawValue;

        private float _throttleValue;
        private float _steerValue;
        
        private void Awake()
        {
            _input = new InputSystem_Actions();
        }
        
        private void OnEnable()
        {
            _input.Car.Enable();
        }

        private void OnDisable()
        {
            _input.Car.Disable();
        }

        private void Update()
        {
            HandleInputGather();
            HandleInputUpdate();
            UpdateCarInput();
        }
        
        private void HandleInputGather()
        {
            _throttleRawValue = _input.Car.Throttle.ReadValue<float>();
            _steerRawValue = _input.Car.Steer.ReadValue<float>();
        }

        private void HandleInputUpdate()
        {
            _throttleValue = _throttleRawValue;
            _steerValue = Mathf.MoveTowards(_steerValue, _steerRawValue, Time.deltaTime * _steerSpeed);
        }

        private void UpdateCarInput()
        {
            _carController.SetThrottle(_throttleValue);
            _carController.SetSteer(_steerValue);
        }
    }
}