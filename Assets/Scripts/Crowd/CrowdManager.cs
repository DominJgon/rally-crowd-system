using System.Collections.Generic;
using UnityEngine;

namespace DominJgon.Crowd
{
    [DefaultExecutionOrder(-50)]
    public class CrowdManager : MonoBehaviour
    {
        public static CrowdManager Instance { get; private set; }

        //prevents duplicates
        private readonly HashSet<CrowdController> _registeredCrowdControllersHasSet = new ();
        private readonly HashSet<CrowdExciter> _crowdExcitersHasSet = new ();
        private CrowdActiveAudioListener _activeAudioListener;
        
        public void RegisterCrowdController(CrowdController crowdController) =>
            _registeredCrowdControllersHasSet.Add(crowdController);

        public void UnregisterCrowdController(CrowdController crowdController) =>
            _registeredCrowdControllersHasSet.Remove(crowdController);

        public List<CrowdController> GetCrowdControllersInRange(Vector3 point, float checkRadius)
        {
            List<CrowdController> returnControllers = new();
            
            if (_registeredCrowdControllersHasSet.Count == 0)
                return returnControllers;

            foreach (CrowdController crowdController in _registeredCrowdControllersHasSet)
            {
                float distance = Vector3.Distance(point, crowdController.transform.position);
                if (distance - checkRadius <= crowdController.BoundingRadius)
                    returnControllers.Add(crowdController);
            }

            return returnControllers;
        }
        
        public void RegisterCrowdExciter(CrowdExciter crowdExciter) => _crowdExcitersHasSet.Add(crowdExciter);
        public void UnRegisterCrowdExciter(CrowdExciter crowdExciter) => _crowdExcitersHasSet.Remove(crowdExciter);

        public List<CrowdExciter> GetCrowdExcitersInRange(Vector3 point, float checkRadius)
        {
            List<CrowdExciter> returnExciters = new();

            if (_crowdExcitersHasSet.Count == 0)
                return returnExciters;

            foreach (CrowdExciter exciter in _crowdExcitersHasSet)
            {
                float distance = Vector3.Distance(point, exciter.transform.position);
                if (distance < checkRadius)
                    returnExciters.Add(exciter);
            }

            return returnExciters;
        }
        
        public void RegisterAudioSource(CrowdActiveAudioListener crowdActiveAudioListener) => _activeAudioListener = crowdActiveAudioListener;
        public void UnRegisterAudioSource() => _activeAudioListener = null;
        public CrowdActiveAudioListener GetActiveAudioListener() => _activeAudioListener;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                return;
            }
            
            Destroy(gameObject);
        }
    }
}