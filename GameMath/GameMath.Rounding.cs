namespace GameMathLib;

public static partial class GameMath
{
    public const float EPSILON_FLOAT = 1E-06f;
    public const double EPSILON_DOUBLE = 1E-12f;

    public const int DIGITS_FLOAT = 6;
    public const int DIGITS_DOUBLE = DIGITS_FLOAT * 2;

    #region Precision

    [MethodImpl(INLINE)] public static float CorrectPrecision(float value) => MathF.Round(value, DIGITS_FLOAT);
    [MethodImpl(INLINE)] public static double CorrectPrecision(double value) => Math.Round(value, DIGITS_DOUBLE);

    #endregion

    #region Approx

    [MethodImpl(INLINE)] public static bool IsZeroApprox(float val) => Math.Abs(val) < EPSILON_FLOAT;
    [MethodImpl(INLINE)] public static bool IsZeroApprox(double val) => Math.Abs(val) < EPSILON_DOUBLE;

    [MethodImpl(INLINE)]
    public static bool IsEqualApprox(float a, float b)
    {
        if (a == b) return true;
        return Math.Abs(a - b) < EPSILON_FLOAT;
    }

    [MethodImpl(INLINE)]
    public static bool IsEqualApprox(double a, double b)
    {
        if (a == b) return true;
        return Math.Abs(a - b) < EPSILON_DOUBLE;
    }

    #endregion

    #region Rounding
    [MethodImpl(INLINE)] public static int EvenCeil(int value) => value % 2 != 0 ? ++value : value;
    [MethodImpl(INLINE)] public static int EvenFloor(int value) => value % 2 != 0 ? --value : value;
    [MethodImpl(INLINE)] public static int OddCeil(int value) => value % 2 == 0 ? ++value : value;
    [MethodImpl(INLINE)] public static int OddFloor(int value) => value % 2 == 0 ? --value : value;

    [MethodImpl(INLINE)] public static float Fract(float x) => x - MathF.Truncate(x);
    [MethodImpl(INLINE)] public static double Fract(double x) => x - Math.Truncate(x);

    [MethodImpl(INLINE)] public static float RoundToNearestHalf(float value) => MathF.Round(value * 2) / 2;
    [MethodImpl(INLINE)] public static double RoundToNearestHalf(double value) => Math.Round(value * 2) / 2;

    [MethodImpl(INLINE)] public static int FloorToInt(float value) => (int)MathF.Floor(value);
    [MethodImpl(INLINE)] public static int FloorToInt(double value) => (int)Math.Floor(value);
    [MethodImpl(INLINE)] public static int RoundToInt(float value) => (int)MathF.Round(value);
    [MethodImpl(INLINE)] public static int RoundToInt(double value) => (int)Math.Round(value);
    [MethodImpl(INLINE)] public static int CeilToInt(float value) => (int)MathF.Ceiling(value);
    [MethodImpl(INLINE)] public static int CeilToInt(double value) => (int)Math.Ceiling(value);

    [MethodImpl(INLINE)] public static int TruncateToInt(float value) => (int)MathF.Truncate(value);
    [MethodImpl(INLINE)] public static int TruncateToInt(double value) => (int)Math.Truncate(value);

    #endregion
}