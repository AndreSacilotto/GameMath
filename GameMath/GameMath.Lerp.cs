namespace GameMathLib;

public static partial class GameMath
{
    [MethodImpl(INLINE)] public static float Lerp(float a, float b, float t) => (1 - t) * a + t * b;
    [MethodImpl(INLINE)] public static float InverseLerp(float a, float b, float value) => (value - a) / (b - a);
    [MethodImpl(INLINE)] public static float Remap(float iMin, float iMax, float oMin, float oMax, float value) => Lerp(oMin, oMax, InverseLerp(iMin, iMax, value));

    [MethodImpl(INLINE)] public static double Lerp(double a, double b, double t) => (1 - t) * a + t * b;
    [MethodImpl(INLINE)] public static double InverseLerp(double a, double b, double value) => (value - a) / (b - a);
    [MethodImpl(INLINE)] public static double Remap(double iMin, double iMax, double oMin, double oMax, double value) => Lerp(oMin, oMax, InverseLerp(iMin, iMax, value));

    /// <summary>Exponential interpolation, the multiplicative version of lerp, useful for values such as scaling or zooming</summary>
    /// <param name="t">The t-value from 0 to 1 representing position along the eerp</param>
    [MethodImpl(INLINE)]
    public static float Eerp(float start, float end, float t) => t switch
    {
        0f => start,
        1f => end,
        _ => MathF.Pow(start, 1 - t) * MathF.Pow(end, t)
    };

    /// <summary>Inverse exponential interpolation, the multiplicative version of InverseLerp, useful for values such as scaling or zooming</summary>
    /// <param name="v">A value between a and b. Note: values outside this range are still valid, and will be extrapolated</param>
    [MethodImpl(INLINE)] public static float InverseEerp(float start, float end, float v) => MathF.Log(start / v) / MathF.Log(start / end);


    #region Movement helpers (From FreyaHolmer Mathfs)

    /// <summary>Moves a value <c>current</c> towards <c>target</c></summary>
    /// <param name="current">The current value</param>
    /// <param name="target">The value to move towards</param>
    /// <param name="maxDelta">The maximum change that should be applied to the value</param>
    public static float MoveTowards(float current, float target, float maxDelta)
    {
        if (float.Abs(target - current) <= maxDelta)
            return target;
        return current + float.Sign(target - current) * maxDelta;
    }

    /// <summary>Gradually changes a value towards a desired goal over time.
    /// The value is smoothed by some spring-damper like function, which will never overshoot.
    /// The function can be used to smooth any kind of value, positions, colors, scalars</summary>
    /// <param name="current">The current position</param>
    /// <param name="target">The position we are trying to reach</param>
    /// <param name="currentVelocity">The current velocity, this value is modified by the function every time you call it</param>
    /// <param name="smoothTime">Approximately the time it will take to reach the target. A smaller value will reach the target faster</param>
    /// <param name="maxSpeed">	Optionally allows you to clamp the maximum speed</param>
    /// <param name="deltaTime">The time since the last call to this function. By default Time.deltaTime</param>
    public static float SmoothDamp(float current, float target, ref float currentVelocity, float smoothTime, float deltaTime, float maxSpeed = float.PositiveInfinity)
    {
        // Based on Game Programming Gems 4 Chapter 1.10
        smoothTime = float.Max(0.0001f, smoothTime);
        float omega = 2 / smoothTime;

        float x = omega * deltaTime;
        float exp = 1 / (1 + x + 0.48f * x * x + 0.235f * x * x * x);
        float change = current - target;
        float originalTo = target;

        // Clamp maximum speed
        float maxChange = maxSpeed * smoothTime;
        change = float.Clamp(change, -maxChange, maxChange);
        target = current - change;

        float temp = (currentVelocity + omega * change) * deltaTime;
        currentVelocity = (currentVelocity - omega * temp) * exp;
        float output = target + (change + temp) * exp;

        // Prevent overshooting
        if (originalTo - current > 0 == output > originalTo)
        {
            output = originalTo;
            currentVelocity = (output - originalTo) / deltaTime;
        }

        return output;
    }

    #endregion
}
