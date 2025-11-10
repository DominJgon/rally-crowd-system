using System.Linq;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DominJgon.Crowd
{
    public class CrowdPusher : MonoBehaviour
    {
        [SerializeField] private float _pushDistance = 2.5f;
        [SerializeField] private bool _isCar;

        public void Update()
        {
            CrowdCharacter[] crowdCharacterArray = CrowdManager.Instance
                .GetCrowdControllersInRange(transform.position, _pushDistance)
                .SelectMany(item => item.GetCharacters()).ToArray();

            Vector2 planarPosition = new Vector2(transform.position.x, transform.position.z);

            foreach (CrowdCharacter character in crowdCharacterArray)
            {
                Vector2 characterPlanarPosition = character.PlanarPosition();
                float distance = Vector2.Distance(characterPlanarPosition, planarPosition);

                if (distance > _pushDistance)
                    continue;

                Vector2 pushDelta = characterPlanarPosition - planarPosition;
                pushDelta *= _pushDistance - distance;
                character.SimpleMove(new Vector3(pushDelta.x, 0, pushDelta.y));

                if (_isCar)
                    character.ResetCarInfluenceTimer();
            }
        }

        #if UNITY_EDITOR
        public void OnDrawGizmos()
        {
            Handles.color = Color.red;
            Handles.DrawWireDisc(transform.position, Vector3.up, _pushDistance);
        }
        #endif
    }
}