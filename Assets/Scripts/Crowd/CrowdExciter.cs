using UnityEngine;

namespace DominJgon.Crowd
{
    public class CrowdExciter : MonoBehaviour
    {
        private void OnEnable() =>
            CrowdManager.Instance.RegisterCrowdExciter(this);

        private void OnDisable() =>
            CrowdManager.Instance.UnRegisterCrowdExciter(this);
    }
}