// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Converters;
#else
namespace CrissCross.WPF.UI.Converters;
#endif

/// <summary>Converts between a Color and its hexadecimal string representation, with optional alpha support.</summary>
[ValueConversion(typeof(Color), typeof(string))]
[DebuggerDisplay("{ToString(),nq}")]
public partial class ColorToHexConverter : DependencyObject, IValueConverter
{
    /// <summary>Convert a Color to a hex string without alpha.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The converted value.</returns>
    /// <exception cref="System.ArgumentNullException">value.</exception>
    public static object ConvertNoAlpha(object value)
    {
        ArgumentExceptionHelper.ThrowIfNull(value);

        var color = (Color)value;
        return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
    }

    /// <inheritdoc />
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is null)
        {
            return DependencyProperty.UnsetValue;
        }

        return !ShowAlpha ? ConvertNoAlpha(value) : ((Color)value).ToString();
    }

    /// <inheritdoc />
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is null)
        {
            return DependencyProperty.UnsetValue;
        }

        return ShowAlpha ? ParseColor((string)value, true) : ConvertBackNoAlpha(value);
    }

    /// <summary>Turns typed text into a color.</summary>
    /// <param name="text">The text a user typed.</param>
    /// <param name="allowAlpha">Whether the text may hold an alpha channel.</param>
    /// <returns>The color, or <see cref="DependencyProperty.UnsetValue"/> when the text does not describe one.</returns>
    private static object ParseColor(string text, bool allowAlpha) =>
        ToArgbText(text, allowAlpha) is { } argb ? ColorConverter.ConvertFromString(argb) : DependencyProperty.UnsetValue;
}
