namespace GameMathLib;

public static partial class GameMath
{
    [MethodImpl(INLINE)] public static T Clamp01<T>(T value) where T : INumber<T> => T.Clamp(value, T.Zero, T.One);
    [MethodImpl(INLINE)] public static float Clamp01(float value) => float.Clamp(value, 0, 1);
    [MethodImpl(INLINE)] public static double Clamp01(double value) => double.Clamp(value, 0, 1);

    #region Pow
    /// <summary>Square</summary>
    [MethodImpl(INLINE)] public static T Pow2<T>(T value) where T : INumber<T> => value * value;
    /// <summary>Cubic</summary>
    [MethodImpl(INLINE)] public static T Pow3<T>(T value) where T : INumber<T> => value * value * value;
    /// <summary>Quartic</summary>
    [MethodImpl(INLINE)] public static T Pow4<T>(T value) where T : INumber<T> => value * value * value * value;
    /// <summary>Quintic</summary>
    [MethodImpl(INLINE)] public static T Pow5<T>(T value) where T : INumber<T> => value * value * value * value * value;

    /// <summary>Square</summary>
    [MethodImpl(INLINE)] public static float Pow2(float value) => value * value;
    /// <summary>Cubic</summary>
    [MethodImpl(INLINE)] public static float Pow3(float value) => value * value * value;
    /// <summary>Quartic</summary>
    [MethodImpl(INLINE)] public static float Pow4(float value) => value * value * value * value;
    /// <summary>Quintic</summary>
    [MethodImpl(INLINE)] public static float Pow5(float value) => value * value * value * value * value;

    /// <summary>Square</summary>
    [MethodImpl(INLINE)] public static double Pow2(double value) => value * value;
    /// <summary>Cubic</summary>
    [MethodImpl(INLINE)] public static double Pow3(double value) => value * value * value;
    /// <summary>Quartic</summary>
    [MethodImpl(INLINE)] public static double Pow4(double value) => value * value * value * value;
    /// <summary>Quintic</summary>
    [MethodImpl(INLINE)] public static double Pow5(double value) => value * value * value * value * value;

    /// <summary>Square</summary>
    [MethodImpl(INLINE)] public static int Pow2(int value) => value * value;
    /// <summary>Cubic</summary>
    [MethodImpl(INLINE)] public static int Pow3(int value) => value * value * value;
    /// <summary>Quartic</summary>
    [MethodImpl(INLINE)] public static int Pow4(int value) => value * value * value * value;
    /// <summary>Quintic</summary>
    [MethodImpl(INLINE)] public static int Pow5(int value) => value * value * value * value * value;

    #endregion


    #region Bool to Value

    /// <summary>FALSE = 0 | TRUE = 1</summary>
    [MethodImpl(INLINE)] public static T BoolValue01<T>(bool value) where T : INumber<T> => value ? T.Zero : T.One;
    /// <summary>FALSE = 1 | TRUE = 0</summary>
    [MethodImpl(INLINE)] public static T BoolValue10<T>(bool value) where T : INumber<T> => value ? T.One : T.Zero;
    /// <summary>FALSE = -1 | TRUE = 1</summary>
    [MethodImpl(INLINE)] public static T BoolValue11<T>(bool value) where T : ISignedNumber<T> => value ? T.One : T.NegativeOne;

    #endregion

}
