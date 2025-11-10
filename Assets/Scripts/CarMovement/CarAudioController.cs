using System;
using UnityEngine;

namespace DominJgon.CarMovement
{
    public class CarAudioController : MonoBehaviour
    {
        [SerializeField] private AudioSource _engineAudioSource;

        [SerializeField] private Rigidbody _rigidbody;

        [SerializeField] private float _minEngineLoudness = 0.5f;
        [SerializeField] private float _maxEngineLoudness = 1.0f;
        
        [SerializeField] private float _minEnginePitch = 0.8f;
        [SerializeField] private float _maxEnginePitch = 1.4f;

        [SerializeField] private float _maxSpeed = 40f;

        private void Awake()
        {
            if(_engineAudioSource.clip == null)
                Debug.LogError("Missing engine audio clip - crowd will work without it - for full experience please download sound and attach to audio source in prefab", _engineAudioSource);
        }

        private void Update()
        {
            float normalizedSpeedValue = _rigidbody.linearVelocity.magnitude / _maxSpeed;
            normalizedSpeedValue = Mathf.Clamp01(normalizedSpeedValue);
            
            _engineAudioSource.pitch = Mathf.Lerp(_minEnginePitch, _maxEnginePitch, normalizedSpeedValue);
            _engineAudioSource.volume = Mathf.Lerp(_minEngineLoudness, _maxEngineLoudness, normalizedSpeedValue);
        }
    }
}