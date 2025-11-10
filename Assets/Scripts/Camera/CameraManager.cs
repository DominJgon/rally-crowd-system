using UnityEngine;

namespace DominJgon.Camera
{
    [DefaultExecutionOrder(-50)]
    public class CameraManager : MonoBehaviour
    {
        public static CameraManager Instance;

        private UnityEngine.Camera _mainCamera;
        
        public void SetMainCamera(UnityEngine.Camera mainCamera) => _mainCamera = mainCamera;
        public UnityEngine.Camera MainCamera => _mainCamera;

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