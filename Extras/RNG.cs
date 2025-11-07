namespace GameMathLib.Extras;

public class RNG
{
    public static RNG Instance { get; } = new();
    public static RNG InstanceShared { get; } = new(Random.Shared);

    protected Random rng;
    private int _seed;

    public RNG() => rng = new();
    public RNG(Random rng) => this.rng = rng;
    public RNG(int seed)
    {
        _seed = seed;
        rng = new(seed);
    }

    public int Seed
    {
        get => _seed; set
        {
            if (rng == Random.Shared)
                return;
            _seed = value;
            rng = new(_seed);
        }
    }

    [MethodImpl(INLINE)] public void Next(byte[] buffer) => rng.NextBytes(buffer);
    [MethodImpl(INLINE)] public void Next(Span<byte> buffer) => rng.NextBytes(buffer);

    [MethodImpl(INLINE)] public int Next() => rng.Next();
    [MethodImpl(INLINE)] public int Next(int max) => rng.Next(max);
    [MethodImpl(INLINE)] public int Next(int min, int max) => rng.Next(min, max);
    [MethodImpl(INLINE)] public int NextInclusive(int max) => rng.Next(0, max + 1);
    [MethodImpl(INLINE)] public int NextInclusive(int min, int max) => rng.Next(min, max + 1);

    [MethodImpl(INLINE)] public long Next(long max) => rng.NextInt64(max);
    [MethodImpl(INLINE)] public long Next(long min, long max) => rng.NextInt64(min, max);
    [MethodImpl(INLINE)] public long NextInclusive(long max) => rng.NextInt64(0L, max + 1L);
    [MethodImpl(INLINE)] public long NextInclusive(long min, long max) => rng.NextInt64(min, max + 1L);

    [MethodImpl(INLINE)] public float Next01() => rng.NextSingle();
    [MethodImpl(INLINE)] public float Next11() => rng.NextSingle() * 2f - 1f;
    [MethodImpl(INLINE)] public float Next(float max) => rng.NextSingle() * max;
    [MethodImpl(INLINE)] public float Next(float min, float max) => rng.NextSingle() * (max - min) + min;

    [MethodImpl(INLINE)] public double Next01d() => rng.NextDouble();
    [MethodImpl(INLINE)] public double Next11d() => rng.NextDouble() * 2d - 1d;
    [MethodImpl(INLINE)] public double Next(double max) => rng.NextDouble() * max;
    [MethodImpl(INLINE)] public double Next(double min, double max) => rng.NextDouble() * (max - min) + min;
}
