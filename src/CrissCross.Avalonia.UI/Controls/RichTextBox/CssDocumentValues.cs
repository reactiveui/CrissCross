// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Converts the CSS values commonly exported by word processors.</summary>
internal static class CssDocumentValues
{
    /// <summary>Default font size used by relative CSS units.</summary>
    private const double DefaultFontSize = 14;

    /// <summary>Percentage divisor.</summary>
    private const double PercentDivisor = 100;

    /// <summary>Number of RGB channels.</summary>
    private const int RgbChannels = 3;

    /// <summary>Number of RGBA channels.</summary>
    private const int RgbaChannels = 4;

    /// <summary>Maximum color channel value.</summary>
    private const byte MaximumChannel = 255;

    /// <summary>The number of characters in a unit that is not a percentage or relative to the root.</summary>
    private const int UnitLength = 2;

    /// <summary>The unit that is relative to the font size of the document.</summary>
    private const string RootFontUnit = "rem";

    /// <summary>The pixels in a point.</summary>
    private const double PixelsPerPoint = 96D / 72;

    /// <summary>The pixels in a pica.</summary>
    private const double PixelsPerPica = 16;

    /// <summary>The pixels in an inch.</summary>
    private const double PixelsPerInch = 96;

    /// <summary>The pixels in a centimetre.</summary>
    private const double PixelsPerCentimetre = 96D / 2.54;

    /// <summary>The pixels in a millimetre.</summary>
    private const double PixelsPerMillimetre = 96D / 25.4;

    /// <summary>Converts a CSS length to device independent pixels. Supports px, pt, pc, in, cm, mm, em, rem, % and plain numbers.</summary>
    /// <param name="value">The CSS length.</param>
    /// <param name="inherited">The font size for em and % units. If <see langword="null"/>, 14 is used. The rem unit always uses 14.</param>
    /// <returns>The length, or <see langword="null"/> if the text is not a finite number greater than zero.</returns>
    internal static double? ParseLength(ReadOnlySpan<char> value, double? inherited)
    {
        var text = value.Trim();
        var multiplier = GetUnitMultiplier(ref text, inherited);
        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
        {
            return null;
        }

        var length = number * multiplier;
        return double.IsFinite(length) && length > 0 ? length : null;
    }

    /// <summary>Parses named, hexadecimal and RGB CSS colors.</summary>
    /// <param name="value">The CSS color.</param>
    /// <param name="color">The parsed color. Use it only when the method returns <see langword="true"/>.</param>
    /// <returns><see langword="true"/> if the color is supported; otherwise, <see langword="false"/>.</returns>
    internal static bool TryParseColor(ReadOnlySpan<char> value, out Color color)
    {
        if (Color.TryParse(value, out color))
        {
            return true;
        }

        var start = value.IndexOf('(');
        return start >= 0
            && value is [.., ')']
            && value.StartsWith("rgb", StringComparison.OrdinalIgnoreCase)
            && TryParseChannels(value[(start + 1)..^1], out color);
    }

    /// <summary>Reads and removes a supported unit suffix.</summary>
    /// <param name="text">The CSS number and unit.</param>
    /// <param name="inherited">The inherited font size.</param>
    /// <returns>The number that converts a value in that unit to pixels. The value is 1 if there is no supported unit.</returns>
    private static double GetUnitMultiplier(ref ReadOnlySpan<char> text, double? inherited)
    {
        if (text is [.., '%'])
        {
            text = text[..^1];
            return (inherited ?? DefaultFontSize) / PercentDivisor;
        }

        if (text.EndsWith(RootFontUnit, StringComparison.OrdinalIgnoreCase))
        {
            text = text[..^RootFontUnit.Length];
            return DefaultFontSize;
        }

        if (text.Length < UnitLength || GetMultiplier(text[^UnitLength..], inherited) is not { } multiplier)
        {
            return 1;
        }

        text = text[..^UnitLength];
        return multiplier;
    }

    /// <summary>Gets the number of pixels in a unit of two letters.</summary>
    /// <param name="unit">The unit, in any case.</param>
    /// <param name="inherited">The inherited font size.</param>
    /// <returns>The pixels, or <see langword="null"/> when the text is not a unit.</returns>
    private static double? GetMultiplier(ReadOnlySpan<char> unit, double? inherited)
    {
        Span<char> lower = stackalloc char[UnitLength];
        _ = unit.ToLowerInvariant(lower);
        return lower switch
        {
            "px" => 1,
            "pt" => PixelsPerPoint,
            "pc" => PixelsPerPica,
            "in" => PixelsPerInch,
            "cm" => PixelsPerCentimetre,
            "mm" => PixelsPerMillimetre,
            "em" => inherited ?? DefaultFontSize,
            _ => null,
        };
    }

    /// <summary>Parses RGB or RGBA component lists.</summary>
    /// <param name="text">The components, separated by commas.</param>
    /// <param name="color">The parsed color.</param>
    /// <returns>Whether all components are valid.</returns>
    private static bool TryParseChannels(ReadOnlySpan<char> text, out Color color)
    {
        color = default;

        // One more than a color can have, so that a longer list is seen to be too long.
        Span<Range> parts = stackalloc Range[RgbaChannels + 1];
        var count = text.Split(parts, ',', StringSplitOptions.TrimEntries);
        if (count is not (RgbChannels or RgbaChannels))
        {
            return false;
        }

        Span<byte> channels = stackalloc byte[RgbaChannels];
        channels[RgbChannels] = MaximumChannel;
        for (var index = 0; index < count; index++)
        {
            if (!TryParseChannel(text[parts[index]], index == RgbChannels, out channels[index]))
            {
                return false;
            }
        }

        color = Color.FromArgb(channels[RgbChannels], channels[0], channels[1], channels[2]);
        return true;
    }

    /// <summary>Parses one CSS channel, including percentages.</summary>
    /// <param name="text">The component value.</param>
    /// <param name="alpha">Whether the value is alpha.</param>
    /// <param name="channel">The converted channel.</param>
    /// <returns>Whether the component is finite and numeric.</returns>
    private static bool TryParseChannel(ReadOnlySpan<char> text, bool alpha, out byte channel)
    {
        channel = 0;
        var percentage = text is [.., '%'];
        var number = percentage ? text[..^1] : text;
        if (!double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out var component) || !double.IsFinite(component))
        {
            return false;
        }

        var multiplier = alpha ? MaximumChannel : 1D;
        if (percentage)
        {
            multiplier = MaximumChannel / PercentDivisor;
        }

        channel = (byte)Math.Clamp(Math.Round(component * multiplier), 0, MaximumChannel);
        return true;
    }
}
