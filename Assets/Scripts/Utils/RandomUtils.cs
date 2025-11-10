using UnityEngine;

namespace DominJgon.Utils
{
    public static class RandomUtils
    {
        public static Vector3 RandomPositionInCircle(float maxRadius, float minRadius)
        {
            float distance = Random.Range(minRadius, maxRadius);
            float angle = Random.Range(0f, Mathf.PI * 2f);

            Vector3 returnPosition = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * distance;
            return returnPosition;
        }
    }
}