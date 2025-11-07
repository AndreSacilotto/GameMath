namespace GameMathLib.Extras;

public static class BitMath
{
    #region https://www.Youtube.com/watch?v=ZRNO-ewsNcQ

    /// <summary>Find boolean value of (b)it in n</summary>
    [MethodImpl(INLINE)] public static bool IsBitSet(int n, int b) => ((n >> b) & 1) == 1;

    [MethodImpl(INLINE)] public static int SetBit(int value, int b) => (1 << b) | value;
    [MethodImpl(INLINE)] public static int ClearBit(int value, int b) => ~(1 << b) & value;
    [MethodImpl(INLINE)] public static int FlipBit(int value, int b) => (1 << b) ^ value;
    [MethodImpl(INLINE)] public static int GetLSB(int value) => value & (~value);

    public static int SwapBit(int value, int b1, int b2)
    {
        var p = (value >> b1) ^ (value >> b2) & 1;
        value ^= p << b1;
        value ^= p << b2;
        return value;
    }
    public static int BitCount(int value)
    {
        int count;
        for (count = 0; value != 0; count++)
            value &= value - 1;
        return count;
    }
    public static int CountBitIslands(int value) => (value & 1) + BitCount(value ^ (value >> 1)) / 2;

    #endregion

    [MethodImpl(INLINE)] public static int CombineBytes(byte b1, byte b2) => b1 << 8 | b2;

	[MethodImpl(INLINE)] public static T UnsetFlags<T>(T value, T flags) where T : IBinaryInteger<T> => value &= ~flags;
	[MethodImpl(INLINE)] public static T SetFlags<T>(T value, T flags) where T : IBinaryInteger<T> => value |= flags;
	[MethodImpl(INLINE)] public static T ToggleFlags<T>(T value, T flags) where T : IBinaryInteger<T> => value ^= flags;
	[MethodImpl(INLINE)] public static bool HasFlag<T>(T value, T flags) where T : IBinaryInteger<T> => (value & flags) == flags;
	[MethodImpl(INLINE)] public static bool HasAnyFlag<T>(T value, T flags) where T : IBinaryInteger<T> => (value & flags) != T.Zero;

	[MethodImpl(INLINE)] public static T GetHighOrderBit<T>(T value) where T : IBinaryInteger<T> => value & ~(T.AllBitsSet >>> 1);
	[MethodImpl(INLINE)] public static T GetLowOrderBit<T>(T value) where T : IBinaryInteger<T> => value & T.One;

    #region Bool to Byte
    /// <summary>FALSE = 0 | TRUE = 1</summary>
    [MethodImpl(INLINE)] public static byte BoolValue01(bool value) => (byte)(value ? 1 : 0);
    /// <summary>FALSE = 1 | TRUE = 0</summary>
    [MethodImpl(INLINE)] public static byte BoolValue10(bool value) => (byte)(value ? 0 : 1);
    /// <summary>FALSE = -1 | TRUE = 1</summary>
    [MethodImpl(INLINE)] public static byte BoolValue11(bool value) => (byte)(value ? 1 : -1);

    #endregion

    #region Power of 2
    /// <summary> Make a division using bitwise operator </summary>
    /// <param name="divisor">Needs to be power of two</param>
    [MethodImpl(INLINE)]
    public static int DivisionByPower2(int value, int divisor) => value >> divisor;

    /// <summary> Make a pow using bitwise operator </summary>
    /// <param name="exponent">Needs to be power of two</param>
    [MethodImpl(INLINE)] public static int ExponentByPower2(int exponent) => 1 << exponent;

    /// <summary>IsPowerOfTwo, but it also return true when value is 0</summary>
    [MethodImpl(INLINE)] public static bool IsPowerOfTwoFast(int value) => (value & (value - 1)) == 0;
    [MethodImpl(INLINE)] public static bool IsPowerOfTwo(int value) => (value != 0) && IsPowerOfTwoFast(value);

    /// <summary>Floor(Log2(value)). Return wrong result if value equal or less than 0 </summary>
    public static int IntLog2(int value)
    {
        if (value <= 0)
            return -1;

        int result = 0xFFFF - value >> 31 & 0x10;
        value >>= result;
        int shift = 0xFF - value >> 31 & 0x8;
        value >>= shift;
        result |= shift;
        shift = 0xF - value >> 31 & 0x4;
        value >>= shift;
        result |= shift;
        shift = 0x3 - value >> 31 & 0x2;
        value >>= shift;
        result |= shift;
        result |= value >> 1;
        return result;
    }
    #endregion
}
