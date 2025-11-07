namespace GameMathLib.Extras;

public static partial class GameMathFormula
{
    public static T Confine<T>(T value, T min, T max, out T excess) where T : INumber<T>, ISignedNumber<T>
    {
        if (value < min)
        {
            excess = -T.Abs(value - min);
            return min;
        }
        if (value > max)
        {
            excess = T.Abs(value - max);
            return max;
        }
        excess = T.Zero;
        return value;
    }


    #region Average
    // https://math.stackexchange.com/questions/22348/how-to-add-and-subtract-values-from-an-average
    // size = number of elements that already exist

    [MethodImpl(INLINE)]
    public static float AddToAverage(float average, float newValue, int newSize) => average + (newValue - average) / newSize;
    [MethodImpl(INLINE)]
    public static float SubtractFromAverage(float average, float newValue, int newSize) => average + (-newValue - average) / newSize;
    [MethodImpl(INLINE)]
    public static float ReplaceInAverage(float average, int size, float oldValue, float newValue) => (size * average - oldValue + newValue) / size;
    [MethodImpl(INLINE)]
    public static float MergeAverages(float average1, int size1, float average2, int size2) => (size1 * average1 + size2 * average2) / (size1 + size2);

    #endregion


    [MethodImpl(INLINE)]
    public static void BiggerSmaller<T>(T v1, T v2, out T smaller, out T bigger) where T : IComparable<T>
    {
        if (v1.CompareTo(v2) > 0)
        {
            bigger = v1;
            smaller = v2;
        }
        else
        {
            bigger = v2;
            smaller = v1;
        }
    }

    #region Percent
    [MethodImpl(INLINE)] public static float ValuePercent(float value, float max) => max != 0f ? value / max : default;
    [MethodImpl(INLINE)] public static float ValuePercent(float value, float min, float max) => max != min ? (value - min) / (max - min) : default;

    [MethodImpl(INLINE)] public static T ValuePercent<T>(T value, T max) where T : INumber<T> => max != T.Zero ? value / max : T.Zero;
    [MethodImpl(INLINE)] public static T ValuePercent<T>(T value, T min, T max) where T : INumber<T> => max != min ? (value - min) / (max - min) : T.Zero;

    #endregion


    #region GCD
    /// <summary>
    /// https://www.Geeksforgeeks.org/steins-algorithm-for-finding-gcd/
    /// </summary>
    public static int BinaryGCD(int a, int b)
    {
        if (a == 0)
            return b;
        if (b == 0)
            return a;

        int k;
        for (k = 0; ((a | b) & 1) == 0; ++k)
        {
            a >>= 1;
            b >>= 1;
        }

        while ((a & 1) == 0)
            a >>= 1;

        do
        {
            while ((b & 1) == 0)
                b >>= 1;
            if (a > b)
                (b, a) = (a, b);
            b -= a;
        } while (b != 0);

        return a << k;
    }

    /// <summary>Greatest common divisor</summary>
    public static int GCD(int a, int b)
    {
        while (a != 0 && b != 0)
        {
            if (a > b)
                a %= b;
            else
                b %= a;
        }
        return a | b;
    }
    #endregion

}
