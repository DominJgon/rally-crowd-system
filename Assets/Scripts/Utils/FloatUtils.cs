namespace DominJgon.Utils
{
    public static class FloatUtils
    {
        public static float Remap(float value, float fromIn, float toIn, float fromOut, float toOut) =>
            (value - fromIn) / (toIn - fromIn) * (toOut - fromOut) + fromOut;
    }
}