using System.Runtime.InteropServices;

namespace GameMathLib.Extras;

[StructLayout(LayoutKind.Explicit)]
public readonly struct DoubleLongUnion
{
    [FieldOffset(0)] public readonly double DoubleValue;
    [FieldOffset(0)] public readonly long LongValue;

    public DoubleLongUnion(double value) => DoubleValue = value;
    public DoubleLongUnion(long value) => LongValue = value;

    public static long Convert(long value) => new DoubleLongUnion(value).LongValue;
    public static double Convert(double value) => new DoubleLongUnion(value).LongValue;
}

[StructLayout(LayoutKind.Explicit)]
public readonly struct FloatIntUnion
{
    [FieldOffset(0)] public readonly float FloatValue;
    [FieldOffset(0)] public readonly int IntValue;

    public FloatIntUnion(float value) => FloatValue = value;
    public FloatIntUnion(int value) => IntValue = value;

    public static int Convert(int value) => new FloatIntUnion(value).IntValue;
    public static float Convert(float value) => new FloatIntUnion(value).FloatValue;
}
