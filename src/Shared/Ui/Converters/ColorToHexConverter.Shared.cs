// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.ControlRules;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using Microsoft.UI.Xaml.Data;

namespace CrissCross.Reactive.WinUI.UI.Converters;
#elif CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Data;

namespace CrissCross.WinUI.UI.Converters;
#elif REACTIVELIST_REACTIVE
using System.Windows.Data;

namespace CrissCross.Reactive.WPF.UI.Converters;
#else
using System.Windows.Data;

namespace CrissCross.WPF.UI.Converters;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class ColorToHexConverter
{
    /// <summary>DependencyProperty to control whether alpha should be included.</summary>
    public static readonly DependencyProperty ShowAlphaProperty = DependencyProperty.Register(
        nameof(ShowAlpha),
        typeof(bool),
        typeof(ColorToHexConverter),
        new(
            true,
            static (dependencyObject, _) => ((ColorToHexConverter)dependencyObject).RaiseShowAlphaChange()));

    /// <summary>Provides the character count of a short RGB color.</summary>
    private const int ShortRgbLength = 3;

    /// <summary>Provides the character count of a short ARGB color.</summary>
    private const int ShortArgbLength = 4;

    /// <summary>Provides the character count of a full RGB color.</summary>
    private const int RgbLength = 6;

    /// <summary>Provides the character count of a full ARGB color.</summary>
    private const int ArgbLength = 8;

    /// <summary>Raised when ShowAlpha changes.</summary>
    public event EventHandler? OnShowAlphaChange;

    /// <summary>Gets or sets a value indicating whether the alpha channel should be included.</summary>
    public bool ShowAlpha
    {
        get => (bool)GetValue(ShowAlphaProperty);
        set => SetValue(ShowAlphaProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Convert a hex string (without alpha) to a Color.</summary>
    /// <param name="value">The value.</param>
    /// <returns>
    /// The converted value.
    /// </returns>
    /// <exception cref="System.ArgumentNullException">value.</exception>
    public static object ConvertBackNoAlpha(object value)
    {
        ArgumentExceptionHelper.ThrowIfNull(value);

        return ParseColor((string)value, false);
    }

    /// <summary>Raise the ShowAlpha changed event.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RaiseShowAlphaChange() => OnShowAlphaChange?.Invoke(this, EventArgs.Empty);

    /// <summary>Writes typed text as a color in the <c>#AARRGGBB</c> form.</summary>
    /// <param name="text">The text a user typed. Characters that are not hexadecimal digits are ignored.</param>
    /// <param name="allowAlpha">Whether the text may hold an alpha channel.</param>
    /// <returns>The color text, or null when the digit count does not describe a color.</returns>
    internal static string? ToArgbText(string text, bool allowAlpha)
    {
        var digits = KeepHexDigits(text);
        return digits.Length switch
        {
            ShortRgbLength => $"#FF{digits[0]}{digits[0]}{digits[1]}{digits[1]}{digits[2]}{digits[2]}",
            ShortArgbLength when allowAlpha => $"#{digits[0]}{digits[0]}{digits[1]}{digits[1]}{digits[2]}{digits[2]}{digits[3]}{digits[3]}",
            RgbLength => $"#FF{digits}",
            ArgbLength when allowAlpha => $"#{digits}",
            _ => null,
        };
    }

    /// <summary>Removes everything except hexadecimal digits, and makes the digits upper case.</summary>
    /// <param name="text">The text a user typed.</param>
    /// <returns>The digits, in order.</returns>
    internal static string KeepHexDigits(string text)
    {
        // Text that is already only upper case digits is returned as it is.
        var kept = 0;
        while (kept < text.Length && IsUpperHexDigit(text[kept]))
        {
            kept++;
        }

        if (kept == text.Length)
        {
            return text;
        }

        var digits = new StringBuilder(text.Length).Append(text, 0, kept);
        for (var index = kept; index < text.Length; index++)
        {
            var upper = char.ToUpperInvariant(text[index]);
            if (IsUpperHexDigit(upper))
            {
                _ = digits.Append(upper);
            }
        }

        return digits.ToString();
    }

    /// <summary>Determines whether a character is a digit or one of the letters A to F.</summary>
    /// <param name="character">The character.</param>
    /// <returns>Whether it is an upper case hexadecimal digit.</returns>
    private static bool IsUpperHexDigit(char character) => character is (>= '0' and <= '9') or (>= 'A' and <= 'F');
}
