// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Data;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Converters;
#else
namespace CrissCross.WinUI.UI.Converters;
#endif

/// <summary>Converts between a Color and its hexadecimal string representation, with optional alpha support.</summary>
[System.Diagnostics.DebuggerDisplay("ColorToHexConverter: {ShowAlpha}")]
public partial class ColorToHexConverter : DependencyObject, IValueConverter
{
    /// <summary>Provides the first RGB character index in a WinUI color string.</summary>
    private const int RgbStartIndex = 3;

    /// <summary>Convert a Color to a hex string without alpha.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The converted value.</returns>
    /// <exception cref="System.ArgumentNullException">value.</exception>
    public static object ConvertNoAlpha(object value)
    {
        ArgumentExceptionHelper.ThrowIfNull(value);

        var colorText = ((Color)value).ToString();
        return string.Concat("#".AsSpan(), colorText.AsSpan(RgbStartIndex, RgbLength));
    }

    /// <inheritdoc />
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is null)
        {
            return DependencyProperty.UnsetValue;
        }

        return !ShowAlpha ? ConvertNoAlpha(value) : ((Color)value).ToString();
    }

    /// <inheritdoc />
    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        if (value is null)
        {
            return DependencyProperty.UnsetValue;
        }

        return ShowAlpha ? ParseColor((string)value, true) : ConvertBackNoAlpha(value);
    }

    /// <summary>Reads typed text as a color.</summary>
    /// <param name="text">The text a user typed.</param>
    /// <param name="allowAlpha">Whether the text can include the opacity.</param>
    /// <returns>The color, or <see cref="DependencyProperty.UnsetValue"/> when the text is not a color.</returns>
    private static object ParseColor(string text, bool allowAlpha) =>
        ToArgbText(text, allowAlpha) is { } argb
            ? Microsoft.UI.Xaml.Markup.XamlBindingHelper.ConvertValue(typeof(Color), argb)
            : DependencyProperty.UnsetValue;
}
