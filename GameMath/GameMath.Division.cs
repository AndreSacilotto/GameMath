namespace GameMathLib;

public static partial class GameMath
{
    public static int GetDigit(int value, int power, int radix) => (int)(value / float.Pow(radix, power)) % radix;

    #region DivRem

    // Notice: do not trust floating points
    // https://github.com/dotnet/runtime/issues/5213.
    // I tested is also valid with my implementation

    [MethodImpl(INLINE)] public static float ModF(float dividend, float divisor) => dividend - float.Truncate(dividend / divisor) * divisor;
    [MethodImpl(INLINE)] public static double ModF(double dividend, double divisor) => dividend - double.Truncate(dividend / divisor) * divisor;

    [MethodImpl(INLINE)]
    public static float DivRem(float dividend, float divisor, out float remainer)
    {
        var quotient = dividend / divisor;
        //remainer = dividend % divisor;
        remainer = dividend - float.Truncate(quotient) * divisor;
        return quotient;
    }

    [MethodImpl(INLINE)]
    public static double DivRem(double dividend, double divisor, out double remainer)
    {
        var quotient = dividend / divisor;
        //remainer = dividend % divisor;
        remainer = dividend - double.Truncate(quotient) * divisor;
        return quotient;
    }

    #endregion

    public static float Snapped(float s, float step) => step != 0f ? float.Floor(s / step + 0.5f) * step : s;
    public static double Snapped(double s, double step) => step != 0f ? double.Floor(s / step + 0.5) * step : s;

    /// <summary>Canonical Modulus operation (% with negative support) </summary>
    public static int PosMod(int a, int b)
    {
        int num = a % b;
        if ((num < 0 && b > 0) || (num > 0 && b < 0))
            num += b;
        return num;
    }
    public static float PosMod(float a, float b)
    {
        var num = a % b;
        if ((num < 0 && b > 0) || (num > 0 && b < 0))
            num += b;
        return num;
    }
    public static double PosMod(double a, double b)
    {
        var num = a % b;
        if ((num < 0 && b > 0) || (num > 0 && b < 0))
            num += b;
        return num;
    }

}