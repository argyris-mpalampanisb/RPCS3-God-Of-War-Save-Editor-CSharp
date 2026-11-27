using System.Globalization;

namespace GodOfWarCSharpSE.ViewModels;

/// <summary>
/// Float text formatting shared by the GoW1/2/3 editors.
/// Uses the shortest text that converts back to the exact same float, so saving
/// without touching a field writes back the identical bits. (The old "0.##"
/// format cut every value to 2 decimals on each save.)
/// </summary>
internal static class Num
{
    private static readonly CultureInfo Culture = CultureInfo.CurrentCulture;

    public static string F(float value) => value.ToString(Culture);

    public static bool TryF(string text, out float value) =>
        float.TryParse(text, NumberStyles.Float | NumberStyles.AllowThousands, Culture, out value);
}
