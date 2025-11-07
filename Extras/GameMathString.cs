using System.Globalization;
using System.Text;

namespace GameMathLib.Extras;

public static class GameMathString
{
    public const string FLOAT_STRING = "0.######";
    public const string DOUBLE_STRING = "0.############";

    public const string NUMBER_WITH_SIGN = "+#;-#;0";

    public const string NUMBERS = "0123456789";
    public const string CHAR_LOWER = "abcdefghijklmnopqrstuvwxyz";
    public const string CHAR_UPPER = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    public static NumberFormatInfo PercentFormat { get; set; } = new()
    {
        PercentGroupSeparator = string.Empty,
        PercentPositivePattern = 1,
        PercentNegativePattern = 1,
        PercentDecimalSeparator = ".",
        PercentSymbol = "%",
    };

    public static string LowPrecisePercentage(float value) => value.ToString("0.##\\%", PercentFormat);
    public static string HighPrecisePercentage(float value, out decimal decimalValue)
    {
        decimalValue = Math.Floor((decimal)value * 100m) / 100m;
        if (Math.Floor(decimalValue) % 1 == 0)
            return decimalValue.ToString("P0", PercentFormat);
        return decimalValue.ToString("P1", PercentFormat);
    }

    public static int SumString(string str)
    {
        int sum = 0;
        for (int i = 0; i < str.Length; i++)
            sum += str[i];
        return sum;
    }

    public static string GenerateID(Random rng, int lenght, bool allowNumbers, bool allowLowerCase, bool allowUpperCase)
    {
        var allowChars = string.Empty;
        if (allowNumbers)
            allowChars += NUMBERS;
        if (allowLowerCase)
            allowChars += CHAR_LOWER;
        if (allowUpperCase)
            allowChars += CHAR_UPPER;

        var sb = new StringBuilder(lenght);
        var len = allowChars.Length;
        for (int i = 0; i < lenght; i++)
            sb.Append(allowChars[rng.Next(len)]);
        return sb.ToString();
    }


}
