using DG.Tweening;
using UnityEngine;

namespace DominJgon.Crowd
{
    public class CrowdCharacter : MonoBehaviour
    {
        [SerializeField] private Renderer _crowdCharacterRenderer;

        [SerializeField] private float _characterWalkSpeed = 3f;
        [SerializeField] private float _characterRunSpeed = 7f;
        [SerializeField] private float _characterSpeedVariation = 0.25f;
        
        public bool IsDirty { get; set; }
        private Vector2 _pointOfInterest;
        private int _uid;
        private float _lastCarInfluenceTime;
        private CrowdCell _assignedCrowdCell;
        private bool _isAnimating;
        
        private CrowdColorDefinitionSO _crowdColorDefinition;

        public int UID => _uid;
        public float WalkSpeed => _characterWalkSpeed;
        public float RunSpeed => _characterRunSpeed;
        public float LastCarInfluenceTime => _lastCarInfluenceTime;
        public bool IsVisible => _crowdCharacterRenderer.isVisible;
        public CrowdCell AssignedCrowdCell => _assignedCrowdCell;
        public void SetAssignedCrowdCell(CrowdCell crowdCell) => _assignedCrowdCell = crowdCell;
        
        
        public Vector2 PointOfInterest
        {
            get => _pointOfInterest;
            set => _pointOfInterest = value;
        }

        public Vector2 PlanarPosition() => new(transform.position.x, transform.position.z);

        public void Initialize(int uid, CrowdColorDefinitionSO crowdColorDefinition)
        {
            _uid = uid;
            _crowdColorDefinition = crowdColorDefinition;
            SetRandomColors(uid, crowdColorDefinition);

            float characterSpeedVariationValue = 1f + Random.Range(-_characterSpeedVariation, _characterSpeedVariation);
            _characterWalkSpeed = _characterWalkSpeed * characterSpeedVariationValue;
            _characterRunSpeed = _characterRunSpeed * characterSpeedVariationValue;
        }

        private void SetRandomColors(int uid, CrowdColorDefinitionSO crowdColorDefinitionSo)
        {
            var materialInstance = _crowdCharacterRenderer.sharedMaterial =
                new Material(_crowdCharacterRenderer.sharedMaterial);
            
            int hash = _uid.GetHashCode();
            int skinIndex = Mathf.Abs(hash) % _crowdColorDefinition.GetSkinColorCount();
            int shirtIndex = Mathf.Abs(hash / 7) % _crowdColorDefinition.GetShirtColorCount();
            int pantsIndex = Mathf.Abs(hash / 17) % _crowdColorDefinition.GetPantsColorCount();
            
            materialInstance.SetColor("_SkinColor", crowdColorDefinitionSo.GetSkinColorByIndex(skinIndex));
            materialInstance.SetColor("_ShirtColor", crowdColorDefinitionSo.GetShirtColorByIndex(shirtIndex));
            materialInstance.SetColor("_PantsColor", crowdColorDefinitionSo.GetPantsColorByIndex(pantsIndex));
        }

        public void SimpleMove(Vector3 delta)
        {
            transform.position += delta;
            IsDirty = true;
        }

        public void SimpleMove(Vector2 moveDelta)
        {
            transform.position += new Vector3(moveDelta.x, 0f, moveDelta.y);
            IsDirty = true;
        }

        public void SetPosition(Vector3 position)
        {
            transform.position = position;
            IsDirty = true;
        }

        public void SetPosition(Vector2 position)
        {
            transform.position = new Vector3(position.x, transform.position.y, position.y);
            IsDirty = true;
        }

        public void ResetCarInfluenceTimer()
        {
            _lastCarInfluenceTime = Time.time;
            IsDirty = true;
        }

        public void PerformJumpAnimation()
        {
            if(_isAnimating)
                return;

            _isAnimating = true;
            _crowdCharacterRenderer.transform.DOLocalJump(Vector3.up * 0.7f, 1f, 1, 0.5f)
                .onComplete += UnlockAnimation;
        }

        private void UnlockAnimation() =>
            _isAnimating = false;
    }
}