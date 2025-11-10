using DominJgon.Utils;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using Random = UnityEngine.Random;

namespace DominJgon.Crowd
{
    public class CrowdSpawner : MonoBehaviour
    {
        [SerializeField] private CrowdCharacter _crowdCharacterPrefab;
        [SerializeField] private int _spawnCount = 50;
        [SerializeField] private float _spawnRadius = 10f;
        [SerializeField] private float _additionalRandomSpacing = 0.5f;

        [SerializeField] private CrowdController _crowdController;

        [SerializeField] private int _distributionSeed;

        private Vector3[] _spawnPositions;
        private Vector3 _position;
        private int _lastDistributionSeed;

        private void Start()
        {
            CrowdCharacter[] crowdCharacterArray = new CrowdCharacter[_spawnCount];

            RecalculateSpawnPositions();

            for (int index = 0; index < _spawnCount; ++index)
            {
                Vector3 randomPosition = _spawnPositions[index];
                Quaternion randomAngle = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
                var crowdCharacter = Instantiate(_crowdCharacterPrefab, randomPosition, randomAngle)
                    .GetComponent<CrowdCharacter>();
                crowdCharacter.gameObject.name = $"character :: {index}";
                crowdCharacterArray[index] = crowdCharacter;

                crowdCharacter.PointOfInterest = new Vector2(randomPosition.x, randomPosition.z);
            }

            foreach (CrowdCharacter character in crowdCharacterArray)
                _crowdController.AddCharacter(character);
        }

        private void RecalculateSpawnPositions()
        {
            if (_distributionSeed == 0)
                _distributionSeed = Random.Range(0, int.MaxValue);

            _lastDistributionSeed = _distributionSeed;
            _position = transform.position;
            _spawnPositions = new Vector3[_spawnCount];

            Random.InitState(_distributionSeed);

            for (int index = 0; index < _spawnCount; ++index)
            {
                Vector2 planarSpawnPoint = GetNextSpawnPosition(index);
                _spawnPositions[index] = transform.position + new Vector3(planarSpawnPoint.x, 0f, planarSpawnPoint.y);
                Vector2 additionalRandomPosition = Random.insideUnitCircle * _additionalRandomSpacing;
                _spawnPositions[index] += new Vector3(additionalRandomPosition.x, 0f, additionalRandomPosition.y);
            }

            //possible further improvements by poisson sampling, shapes or density
        }

        private Vector2 GetNextSpawnPosition(int index) =>
            SamplingUtils.FermatSpiralPointVector2(index, _spawnCount, _spawnRadius);

        #if UNITY_EDITOR
        public void OnDrawGizmos()
        {
            if (_spawnPositions == null || transform.position != _position ||
                _lastDistributionSeed != _distributionSeed)
                RecalculateSpawnPositions();

            Handles.color = Color.white;
            Handles.DrawWireDisc(transform.position, Vector3.up, _spawnRadius);
            foreach (Vector3 spawnPosition in _spawnPositions)
                Handles.DrawLine(spawnPosition, spawnPosition + Vector3.up);
        }
        #endif
    }
}