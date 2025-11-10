using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
using Utils;

namespace DominJgon.Crowd
{
    public class MovingBodyCrowdPusher : MonoBehaviour
    {
        [SerializeField] private Rigidbody _rigidbody;
        [SerializeField] private float _velocityDistanceMultiplier = 0.2f;
        [SerializeField] private float _maxDistance = 10f;
        [SerializeField] private float _radius = 2.5f;
        [SerializeField] private float _turnSpeculativeMultiplier = 0.5f;
        [SerializeField] private int _turnSpeculativeSampleCount = 20;
        //Prevents environment objects to lock crowd movement
        [SerializeField] private bool _isCar;

        private Queue<Vector2> _lastPlanarVelocityList;
        private HandlesCircle _extraHandlesCircle = HandlesCircle.Null;
        private Vector2 _lastPlanarVelocityForHandles = Vector2.zero;
        private Vector2 _startPointForHandles = Vector2.zero;
        private Vector2 _endPointForHandles = Vector2.zero;

        private void Awake()
        {
            _lastPlanarVelocityList = new Queue<Vector2>();
            for (int i = 0; i < _turnSpeculativeSampleCount; ++i)
                _lastPlanarVelocityList.Enqueue(new Vector2());
        }

        private void Update()
        {
            Vector2 startPoint = new Vector2(transform.position.x, transform.position.z);
            Vector2 planarVelocity = new Vector2(_rigidbody.linearVelocity.x, _rigidbody.linearVelocity.z);

            Vector2 lastPlanarVelocityProduct = new Vector2();
            foreach (Vector2 velocity in _lastPlanarVelocityList)
                lastPlanarVelocityProduct += velocity;
            lastPlanarVelocityProduct /= _lastPlanarVelocityList.Count;

            Vector2 planarVelocityChange = planarVelocity - lastPlanarVelocityProduct;
            planarVelocityChange *= _turnSpeculativeMultiplier;
            if (planarVelocityChange.magnitude > 1f)
                planarVelocityChange.Normalize();

            Vector2 originalPlanarVelocity = planarVelocity;

            planarVelocity =
                Vector2.Lerp(planarVelocity.normalized, planarVelocityChange.normalized,
                    planarVelocityChange.magnitude) * planarVelocity.magnitude;

            if (planarVelocity.magnitude < 0.01f)
                return;

            float checkRange = Mathf.Min(planarVelocity.magnitude * _velocityDistanceMultiplier, _maxDistance);
            Vector2 endPoint = startPoint + planarVelocity.normalized * checkRange;

            Line pusherLine = new Line(new Vector3(startPoint.x, 0f, startPoint.y),
                new Vector3(endPoint.x, 0, endPoint.y));

            List<CrowdController> crowdControllerList =
                CrowdManager.Instance.GetCrowdControllersInRange(transform.position, _radius + _maxDistance);
            foreach (CrowdController crowdController in crowdControllerList)
            {
                foreach (CrowdCharacter character in crowdController.GetCharacters())
                {
                    Vector2 characterPlanarPosition = character.PlanarPosition();
                    Vector3 characterPosition = new Vector3(characterPlanarPosition.x, 0f, characterPlanarPosition.y);
                    float distance = pusherLine.DistanceToSegment(characterPosition);

                    if (distance > _radius)
                        continue;

                    float distanceToLine = pusherLine.DistanceToPoint(characterPosition);
                    Vector3 pointOnLine = pusherLine.ClosestPointOnLine(characterPosition);
                    Vector2 moveVector = characterPlanarPosition - new Vector2(pointOnLine.x, pointOnLine.z);
                    moveVector.Normalize();
                    moveVector *= _radius - distanceToLine;

                    character.SimpleMove(moveVector * (character.RunSpeed * Time.deltaTime));

                    if (_isCar)
                        character.ResetCarInfluenceTimer();
                }
            }

            _lastPlanarVelocityList.Enqueue(originalPlanarVelocity);
            _lastPlanarVelocityList.Dequeue();

            _startPointForHandles = startPoint;
            _endPointForHandles = endPoint;
            _lastPlanarVelocityForHandles = planarVelocity;
        }

        private void OnDrawGizmos()
        {
#if UNITY_EDITOR
            Handles.color = Color.cyan;
            Handles.DrawWireDisc(transform.position, Vector3.up, _radius);

            if (Application.isPlaying && _lastPlanarVelocityForHandles.magnitude > 0.01f)
            {
                float checkRange = Mathf.Min(_lastPlanarVelocityForHandles.magnitude * _velocityDistanceMultiplier,
                    _maxDistance);

                for (int step = 0; step <= 10; ++step)
                {
                    Vector2 lerped = Vector2.Lerp(_startPointForHandles, _endPointForHandles, step / 10f);
                    Handles.color = new Color(0.7f, 0.8f, 1f, 0.5f);
                    Handles.DrawWireDisc(new Vector3(lerped.x, transform.position.y, lerped.y), Vector3.up, _radius);
                }

                Vector3 origin = new Vector3(_startPointForHandles.x, transform.position.y, _startPointForHandles.y);
                Vector3 direction = new Vector3(_endPointForHandles.x, transform.position.y, _endPointForHandles.y) -
                                    origin;
                Handles.color = Color.lightCoral;
                Handles.DrawLine(origin, origin + direction);
            }

            if (_rigidbody != null && !Application.isPlaying)
            {
                Handles.DrawWireDisc(transform.position + _rigidbody.transform.forward * _maxDistance, Vector3.up,
                    _radius);
            }

            if (!_extraHandlesCircle.IsNull)
            {
                Handles.color = _extraHandlesCircle.Color;
                Handles.DrawWireDisc(transform.position + _extraHandlesCircle.Offset, Vector3.up,
                    _extraHandlesCircle.Radius);
            }
#endif
        }

        [System.Serializable]
        public struct HandlesCircle
        {
            public float Radius;
            public Color Color;
            public Vector3 Offset;

            public static HandlesCircle Null => new()
            {
                Radius = 0f,
                Color = Color.clear,
                Offset = Vector3.zero
            };

            public bool IsNull => Radius == 0f && Color.a == 0f && Offset == Vector3.zero;
        }
    }
}
