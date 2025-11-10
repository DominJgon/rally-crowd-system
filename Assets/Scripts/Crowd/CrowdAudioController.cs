using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DominJgon.Crowd
{
    public class CrowdAudioController : MonoBehaviour
    {
        [SerializeField] private CrowdController _crowdController;
        [SerializeField] private AudioSource _crowdCheerAudioSource;
        [SerializeField] private float _sourceRadius = 10f;
        [SerializeField] private float _maxAudibleDistanceToSource = 30f;
        [SerializeField] private float _crowdExcitementMinLoudness = 0.3f;
        [SerializeField] private float _crowdExcitementMaxLoudness = 1.0f;

        public static bool _audioErrorDisplayed;
        
        private void Start()
        {
            if (_crowdCheerAudioSource.clip == null && !_audioErrorDisplayed)
            {
                Debug.LogError(
                    "Missing crowd cheering audio clip - crowd will work without it - for full experience please download sound and attach to audio source in prefab",
                    _crowdCheerAudioSource);
                _audioErrorDisplayed = true;
            }
        }
        
        private void Update()
        {
            var activeAudioListener = CrowdManager.Instance.GetActiveAudioListener();

            float distanceToAudioTrigger = activeAudioListener == null ? float.MaxValue :
                Vector3.Distance(transform.position, activeAudioListener.AudioTriggerTransform.position);

            if (distanceToAudioTrigger > _maxAudibleDistanceToSource)
                SetCheerLoudness(0f);

            float cheerLoudness = Mathf.Lerp(_crowdExcitementMinLoudness, _crowdExcitementMaxLoudness,
                _crowdController.ExcitementNormalizedValue);

            float distanceLoudnessMultiplier =
                (distanceToAudioTrigger - _sourceRadius) / (_maxAudibleDistanceToSource - _sourceRadius);

            distanceLoudnessMultiplier = Mathf.Clamp01(distanceLoudnessMultiplier);
            distanceLoudnessMultiplier = LinearToLogarithmic(distanceLoudnessMultiplier);
            cheerLoudness *= distanceLoudnessMultiplier;
            SetCheerLoudness(cheerLoudness);
        }

        private float LinearToLogarithmic(float linear)
        {
            linear = Mathf.Clamp01(linear);
            float logarithmic = -Mathf.Log(linear) / 2f;
            logarithmic = Mathf.Clamp01(logarithmic);
            return logarithmic;
        }

        private void SetCheerLoudness(float cheerLoudness)
        {
            if (cheerLoudness <= 0)
            {
                _crowdCheerAudioSource.mute = true;
                return;
            }

            _crowdCheerAudioSource.mute = false;
            _crowdCheerAudioSource.volume = Mathf.Clamp01(cheerLoudness);
        }

#if UNITY_EDITOR
        public void OnDrawGizmos()
        {
            Handles.color = Color.brown;
            Handles.DrawWireDisc(transform.position, Vector3.up, _sourceRadius);
            Handles.DrawWireDisc(transform.position, Vector3.up, _maxAudibleDistanceToSource);
        }
#endif
    }
}