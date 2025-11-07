namespace GameMathLib;

public static partial class GameMath
{
    public const float E = float.E;
    public const float LN_2 = (float)0.6931471805599453094172321215;
    public const float SQRT_2 = (float)1.4142135623730950488016887242;
    public const float SQRT_3 = (float)1.7320508075688772935274463415059;
    public const float SQRT_12 = (float)0.7071067811865475244008443621048490;
    public const float SQRT_13 = (float)0.57735026918962576450914878050196;

    /// <summary>Same as PI / 180, used to convert degree to radians</summary>
    public const float TAU_01 = TAU_360 / 360f;
    /// <summary>Same as PI / 6</summary>
    public const float TAU_30 = TAU_360 / 12f;
    /// <summary>Same as PI / 4</summary>
    public const float TAU_45 = TAU_360 / 8f;
    /// <summary>Same as PI / 3</summary>
    public const float TAU_60 = TAU_360 / 6f;
    /// <summary>Same as PI / 2</summary>
    public const float TAU_90 = TAU_360 / 4f;
    /// <summary>Same as 2*PI/3</summary>
    public const float TAU_120 = TAU_360 / 3f;
    /// <summary>Same as 3*PI/4</summary>
    public const float TAU_135 = 3f * TAU_360 / 8f;
    /// <summary>Same as 5*PI/6</summary>
    public const float TAU_150 = 5f * TAU_360 / 12f;
    /// <summary>Same as PI</summary>
    public const float TAU_180 = float.Pi;
    /// <summary>Same as 3*PI/2</summary>
    public const float TAU_270 = 3f * TAU_360 / 4f;
    /// <summary>Same as 2*PI</summary>
    public const float TAU_360 = float.Pi * 2f;
}
