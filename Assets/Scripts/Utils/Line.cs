using UnityEngine;

namespace Utils
{
    public class Line
    {
        private Vector3 _point1;
        private Vector3 _point2;
        private Vector3 _direction;
        
        public Vector3 LineDirection => _direction;
        public Vector3 LineOrigin => _point1;

        public Line() =>
            SetPoints(Vector3.zero, Vector3.forward);
        
        public Line(Vector3 point1, Vector3 point2) =>
            SetPoints(point1, point2);

        public void SetPoints(Vector3 point1, Vector3 point2)
        {
            _point1 = point1;
            _point2 = point2;
            _direction = (_point2 - _point1).normalized;
        }

        public float DistanceToPoint(Vector3 point)
        {
            Vector3 closest = ClosestPointOnLine(point);
            return Vector3.Distance(point, closest);
        }
        
        public Vector3 ClosestPointOnLine(Vector3 point)
        {
            Vector3 direction = LineDirection;
            var v = point - _point1;
            var d = Vector3.Dot(v, direction);
            return _point1 + direction * d;
        }

        public float DistanceToSegment(Vector3 point)
        {
            Vector3 segmentVector = _point2 - _point1;
            Vector3 pointVector = point - _point1;

            float dotProduct = Vector3.Dot(pointVector, segmentVector) / segmentVector.sqrMagnitude;
            dotProduct = Mathf.Clamp01(dotProduct);
            Vector3 projection = _point1 + dotProduct * segmentVector;
            return Vector3.Distance(point, projection);
        }
    }
}