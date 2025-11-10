using UnityEngine;

namespace DominJgon.Utils
{
    public static class SamplingUtils
    {
        public static Vector2 FermatSpiralPointVector2(int index, int totalCount, float radius)
        {
            float goldenAngle = 2.39996f;

            float t = index + 0.5f;
            float r = Mathf.Sqrt(t / totalCount) * radius;
            float theta = goldenAngle * index;
            float x = r * Mathf.Cos(theta);
            float y = r * Mathf.Sin(theta);
            
            return new Vector2(x, y);
        }
    }
}