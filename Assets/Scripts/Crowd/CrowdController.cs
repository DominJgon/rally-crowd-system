using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DominJgon.Camera;
using DominJgon.Utils;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using Random = UnityEngine.Random;

namespace DominJgon.Crowd
{
    public class CrowdController : MonoBehaviour
    {
        [SerializeField] private List<CrowdCharacter> _crowdCharacterList = new ();

        [Header("Grounding")] 
        [SerializeField] private float _characterGroundTestRange = 300f;
        [SerializeField] private LayerMask _characterGroundLayerMask = int.MaxValue;
        [Header("Self Collision")]
        [SerializeField] private float _characterSelfCollisionRadius = 1f;
        [SerializeField] private float _collisionCellSize = 1f;

        [Header("Behaviour")] 
        [SerializeField] private float _timeoutAfterCarInfluence = 0.2f;
        
        [Header("Randomization")]
        [SerializeField] private CrowdColorDefinitionSO _crowdColorDefinitionSo;

        [SerializeField, Range(0f, 100f)] private float _randomCharacterJumpChancePercent = 5f;
        [SerializeField, Range(0f, 100f)] private float _exitedRandomCharacterJumpChancePercent = 20f;
        [SerializeField] private Vector2 _exitedRandomCharacterJumpRange = new (10f, 20f);
        
        private int _nextCharacterUid;
        private float _boundingRadius;
        private float _excitementNormalizedValue;
        
        private readonly Dictionary<Vector2Int, CrowdCell> _crowdCellsDictionary = new ();
        public float BoundingRadius => _boundingRadius;
        public float ExcitementNormalizedValue => _excitementNormalizedValue;

        public void AddCharacter(CrowdCharacter crowdCharacter)
        {
            _crowdCharacterList.Add(crowdCharacter);
            crowdCharacter.transform.SetParent(transform);
            crowdCharacter.Initialize(_nextCharacterUid++, _crowdColorDefinitionSo);
            crowdCharacter.IsDirty = true;
            CompareAndUpdateBoundingRadiusWithCharacterPosition(crowdCharacter);
        }

        public void RemoveCharacter(CrowdCharacter crowdCharacter) => _crowdCharacterList.Remove(crowdCharacter);
        
        public CrowdCharacter[] GetCharacters() => _crowdCharacterList.ToArray();

        private void Awake() =>
            CrowdManager.Instance.RegisterCrowdController(this);
        
        private void OnDestroy() =>
            CrowdManager.Instance.UnregisterCrowdController(this);

        private void Update()
        {
            //still needed after out of screen
            UpdateExcitement();
            
            if(!IsVisible())
                return;
            
            UpdateCharacterCells();
            MoveTowardsPointOfInterest();
            CharacterSelfCollision();
            SnapCharactersToGround();
            UpdateBoundingRadius();
            PerformAnimations();
        }

        private bool IsVisible()
        {
            UnityEngine.Camera mainCamera = CameraManager.Instance.MainCamera;
            Plane[] planes = GeometryUtility.CalculateFrustumPlanes(mainCamera);
            foreach (Plane plane in planes)
            {
                if (plane.GetDistanceToPoint(transform.position) < -_boundingRadius)
                    return false;
            }

            return true;
        }

        private void UpdateCharacterCells()
        {
            foreach (CrowdCharacter character in _crowdCharacterList)
            {
                if (character.IsDirty)
                    ReassignCharacterCell(character);
            }
        }

        private void MoveTowardsPointOfInterest()
        {
            float influenceNowTime = Time.time - _timeoutAfterCarInfluence;
            
            foreach (CrowdCharacter character in _crowdCharacterList)
            {
                if(character.LastCarInfluenceTime > influenceNowTime)
                    return;
                
                Vector2 pointOfInterest = character.PointOfInterest;

                if (pointOfInterest == Vector2.zero)
                    continue;

                Vector2 charPositon = character.PlanarPosition();
                Vector2 moveVector = pointOfInterest - charPositon;

                float moveDelta = character.WalkSpeed * Time.deltaTime;
                if (moveVector.magnitude > moveDelta)
                    moveVector = moveVector.normalized * moveDelta;

                character.SimpleMove(moveVector);
            }
        }

        private void CharacterSelfCollision()
        {
            foreach (CrowdCell cell in _crowdCellsDictionary.Values)
                HandleCollisionInNeighbouringCells(cell).FireAndForget();
        }

        private async Task HandleCollisionInNeighbouringCells(CrowdCell cell)
        {
            List<CrowdCell> validCells = new() { Capacity = 9 };
            validCells.Add(cell);
            foreach (Vector2Int neighbourCellOffset in CrowdCell.NeighbourCellIndices)
                if (_crowdCellsDictionary.TryGetValue(neighbourCellOffset + cell.CellIndex, out var neighbourCell))
                    validCells.Add(neighbourCell);

            List<CrowdCharacter> validCharacters =
                validCells.SelectMany(item => item.CrowdCharactersInCell).ToList();

            foreach (CrowdCharacter character in validCharacters)
            {
                foreach (CrowdCharacter otherCharacter in validCharacters)
                {
                    float distance = Vector2.Distance(character.PlanarPosition(), otherCharacter.PlanarPosition());

                    if (distance > _characterSelfCollisionRadius)
                        continue;

                    Vector2 planarMoveVector = character.PlanarPosition() - otherCharacter.PlanarPosition();
                    Vector3 moveVector = new Vector3(planarMoveVector.x, 0f, planarMoveVector.y);
                    moveVector.Normalize();
                    moveVector *= (_characterSelfCollisionRadius - distance) / 2f;

                    character.SimpleMove(moveVector);
                    otherCharacter.SimpleMove(-moveVector);
                }
            }

            await Task.CompletedTask;
        }

        private void SnapCharactersToGround()
        {
            for (int index = 0; index < _crowdCharacterList.Count; index++)
            {
                var character = _crowdCharacterList[index];

                if (!character.IsDirty)
                    return;

                Vector2 characterPlanarPosition = character.PlanarPosition();

                Ray ray = new Ray(
                    new Vector3(characterPlanarPosition.x, _characterGroundTestRange, characterPlanarPosition.y),
                    Vector3.down);
                if (!Physics.Raycast(ray, out RaycastHit hit, _characterGroundTestRange * 2f,
                        _characterGroundLayerMask))
                    return;

                character.SetPosition(new Vector3(characterPlanarPosition.x, hit.point.y, characterPlanarPosition.y));
            }
        }

        private void UpdateBoundingRadius()
        {
            _boundingRadius = -1;
            
            foreach (CrowdCharacter character in _crowdCharacterList)
                CompareAndUpdateBoundingRadiusWithCharacterPosition(character);
        }

        private void CompareAndUpdateBoundingRadiusWithCharacterPosition(CrowdCharacter character)
        {
            float distance = Vector2.Distance(character.PlanarPosition(),
                new Vector2(transform.position.x, transform.position.z));
            if (distance > _boundingRadius)
                _boundingRadius = distance;
        }

        private void ReassignCharacterCell(CrowdCharacter character)
        {
            Vector2 position = character.PlanarPosition();
            int xCell = Mathf.FloorToInt(position.x / _collisionCellSize);
            int yCell = Mathf.FloorToInt(position.y / _collisionCellSize);

            if (character.AssignedCrowdCell != null)
                character.AssignedCrowdCell.RemoveCrowdCharacter(character);
            var cell = GetOrCreateCrowdCell(new Vector2Int(xCell, yCell));
            cell.AddCrowdCharacter(character);
            character.SetAssignedCrowdCell(cell);
            character.IsDirty = true;
        }

        private CrowdCell GetOrCreateCrowdCell(Vector2Int index)
        {
            if (_crowdCellsDictionary.TryGetValue(index, out var cell))
                return cell;

            var returnCell = _crowdCellsDictionary[index] = new CrowdCell(index);
            return returnCell;
        }

        private void UpdateExcitement()
        {
            List<CrowdExciter> crowdExciters =
                CrowdManager.Instance.GetCrowdExcitersInRange(transform.position, _exitedRandomCharacterJumpRange.y);

            if (!crowdExciters.Any())
            {
                _excitementNormalizedValue = 0f;
                return;
            }

            float closestExciterDistance = float.MaxValue;
            foreach (CrowdExciter exciter in crowdExciters)
            {
                float distanceToExciter = Vector3.Distance(transform.position, exciter.transform.position);
                
                if (distanceToExciter < closestExciterDistance)
                    closestExciterDistance = distanceToExciter;
            }

            _excitementNormalizedValue = FloatUtils.Remap(closestExciterDistance, _exitedRandomCharacterJumpRange.x,
                _exitedRandomCharacterJumpRange.y, 1f,
                0f);
            _excitementNormalizedValue = Mathf.Clamp01(_excitementNormalizedValue);
        }

        private void PerformAnimations()
        {
            float jumpChancePercent = FloatUtils.Remap(_excitementNormalizedValue, 1f,
                0f, _exitedRandomCharacterJumpChancePercent,
                _randomCharacterJumpChancePercent);

            jumpChancePercent = Mathf.Clamp(jumpChancePercent, _randomCharacterJumpChancePercent,
                _exitedRandomCharacterJumpChancePercent);

            float randomChanceForCharacterJump = Random.Range(0f, 1f + jumpChancePercent / 100f);
            if (randomChanceForCharacterJump <= 1f)
                return;

            int randomCharacter = Random.Range(0, _crowdCharacterList.Count);
            _crowdCharacterList[randomCharacter].PerformJumpAnimation();
        }

        private void OnValidate()
        {
            if (_exitedRandomCharacterJumpRange.x > _exitedRandomCharacterJumpRange.y)
                _exitedRandomCharacterJumpRange.y = _exitedRandomCharacterJumpRange.x + 0.1f;
        }

        #if UNITY_EDITOR
        public void OnDrawGizmos()
        {
            Handles.color = new Color(1f, 0.5f, 0f);
            Handles.DrawWireDisc(transform.position, Vector3.up, _exitedRandomCharacterJumpRange.x);
            Handles.DrawWireDisc(transform.position, Vector3.up, _exitedRandomCharacterJumpRange.y);
        }
        #endif
    }
}