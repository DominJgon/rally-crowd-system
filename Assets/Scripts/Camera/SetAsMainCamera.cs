using UnityEngine;

namespace DominJgon.Camera
{
    [RequireComponent(typeof(UnityEngine.Camera))]
    public class SetAsMainCamera : MonoBehaviour
    {
        private void Awake()
        {
            CameraManager.Instance.SetMainCamera(gameObject.GetComponent<UnityEngine.Camera>());
        }
    }
}