using System;
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;

namespace GodOfWarCSharpSE.Converters;

/// <summary>
/// Binds a group of RadioButtons to one int property. Each button's value comes from
/// its ConverterParameter (e.g. ConverterParameter=10), falling back to TargetValue
/// when no parameter is given.
/// The shared "IntToRadio" resource used to ignore the parameter and compare everything
/// to TargetValue = 0, so the GoW1/2/3 costume, difficulty and weapon radios showed the
/// wrong selection and clicking any of them wrote 0.
/// </summary>
public class IntToRadioConverter : IValueConverter
{
    public int TargetValue { get; set; }

    private int Target(object? parameter) =>
        parameter is not null && int.TryParse(parameter.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int p)
            ? p
            : TargetValue;

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is null) return false;
        try { return System.Convert.ToInt32(value, CultureInfo.InvariantCulture) == Target(parameter); }
        catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException) { return false; }
    }

    // Only the button being checked writes its value; unchecking writes nothing.
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is true ? Target(parameter) : AvaloniaProperty.UnsetValue;
}
