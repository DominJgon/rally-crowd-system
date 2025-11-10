using UnityEngine;

namespace DominJgon.Crowd
{
    public class CrowdActiveAudioListener : MonoBehaviour
    {
        [SerializeField] private AudioListener _audioListener;
        [SerializeField] private Transform _audioTriggerTransform;

        public AudioListener AudioListener => _audioListener;
        public Transform AudioTriggerTransform => _audioTriggerTransform;
        
        private void OnEnable() =>
            CrowdManager.Instance.RegisterAudioSource(this);

        private void OnDisable() => 
            CrowdManager.Instance.UnRegisterAudioSource();
    }
}