// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia;
using Avalonia.Media;
using VerticalAlignment = Avalonia.Layout.VerticalAlignment;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The portable borders, padding and vertical content alignment of a table cell.</summary>
/// <param name="BorderThickness">The border thickness, or <see langword="null"/> when the cell style does not set it.</param>
/// <param name="BorderBrush">The border color, or <see langword="null"/> when the cell style does not set it.</param>
/// <param name="Padding">The space around the cell content, or <see langword="null"/> when the cell style does not set a usable value.</param>
/// <param name="Alignment">The vertical content alignment.</param>
internal readonly record struct RichTableCellStyle(Thickness? BorderThickness, IBrush? BorderBrush, Thickness? Padding, VerticalAlignment Alignment)
{
    /// <summary>The number of sides in a CSS box.</summary>
    private const int SideCount = 4;

    /// <summary>The index of the CSS bottom side.</summary>
    private const int BottomIndex = 2;

    /// <summary>The index of the CSS left side.</summary>
    private const int LeftIndex = 3;

    /// <summary>The number of characters in the longest property that is read, which is vertical-align.</summary>
    private const int LongestName = 14;

    /// <summary>The number of characters before the name of a side.</summary>
    private const int EdgePrefixLength = 7;

    /// <summary>The characters that CSS units are made of.</summary>
    private const string UnitLetters = "%ceimnprtx";

    /// <summary>Gets the style of a cell that sets nothing.</summary>
    private static RichTableCellStyle None => new(null, null, null, VerticalAlignment.Top);

    /// <summary>Reads the style attribute of a cell. A later declaration overrides an earlier one.</summary>
    /// <param name="cell">The source table cell.</param>
    /// <returns>The border, padding and alignment settings that are supported.</returns>
    internal static RichTableCellStyle Read(HtmlNode cell)
    {
        var result = None;
        var rest = cell.GetAttribute("style").AsSpan();
        while (CssDeclaration.TryRead(ref rest, out var name, out var value))
        {
            result = Apply(result, name, value);
        }

        return result;
    }

    /// <summary>Applies one declaration.</summary>
    /// <param name="style">The style.</param>
    /// <param name="name">The property name, in any case.</param>
    /// <param name="value">The CSS value.</param>
    /// <returns>The changed style.</returns>
    private static RichTableCellStyle Apply(in RichTableCellStyle style, ReadOnlySpan<char> name, ReadOnlySpan<char> value)
    {
        if (name.Length > LongestName)
        {
            return style;
        }

        Span<char> lower = stackalloc char[LongestName];
        _ = name.ToLowerInvariant(lower);
        return lower[..name.Length] switch
        {
            "border" => ApplyBorder(style, value),
            "border-left" or "border-top" or "border-right" or "border-bottom" => ApplyEdge(style, lower[EdgePrefixLength], value),
            "border-width" => style with { BorderThickness = ReadBox(value) },
            "border-style" when IsHidden(value) => style with { BorderThickness = default(Thickness) },
            "border-color" when CssDocumentValues.TryParseColor(value, out var color) => style with { BorderBrush = new SolidColorBrush(color) },
            "padding" => style with { Padding = ReadBox(value) },
            "vertical-align" => style with { Alignment = ReadAlignment(value) },
            _ => style,
        };
    }

    /// <summary>Applies an independently authored border edge.</summary>
    /// <param name="style">The style.</param>
    /// <param name="side">The first letter of the side.</param>
    /// <param name="value">The shorthand edge declaration.</param>
    /// <returns>The changed style.</returns>
    private static RichTableCellStyle ApplyEdge(in RichTableCellStyle style, char side, ReadOnlySpan<char> value)
    {
        var edge = ApplyBorder(None, value);
        if (edge.BorderThickness is not { } parsed)
        {
            return style;
        }

        var existing = style.BorderThickness ?? default;
        return style with
        {
            BorderThickness = side switch
            {
                'l' => new(parsed.Left, existing.Top, existing.Right, existing.Bottom),
                't' => new(existing.Left, parsed.Top, existing.Right, existing.Bottom),
                'r' => new(existing.Left, existing.Top, parsed.Right, existing.Bottom),
                _ => new(existing.Left, existing.Top, existing.Right, parsed.Bottom),
            },
            BorderBrush = edge.BorderBrush ?? style.BorderBrush,
        };
    }

    /// <summary>Reads the shorthand border's width and color.</summary>
    /// <param name="style">The style.</param>
    /// <param name="value">The shorthand declaration.</param>
    /// <returns>The changed style.</returns>
    private static RichTableCellStyle ApplyBorder(in RichTableCellStyle style, ReadOnlySpan<char> value)
    {
        var result = style;
        foreach (var range in value.Split(' '))
        {
            var token = value[range];
            if (IsHidden(token))
            {
                return result with { BorderThickness = default(Thickness) };
            }

            if (CssDocumentValues.ParseLength(token, null) is { } width)
            {
                result = result with { BorderThickness = new(width) };
            }
            else if (CssDocumentValues.TryParseColor(token, out var color))
            {
                result = result with { BorderBrush = new SolidColorBrush(color) };
            }
        }

        return result;
    }

    /// <summary>Reads a one-to-four-value CSS box declaration.</summary>
    /// <param name="value">One to four CSS lengths separated by spaces, in the order top, right, bottom, left.</param>
    /// <returns>The thickness of each side, or <see langword="null"/> when there are no values or more than four. A length that cannot be read is 0.</returns>
    private static Thickness? ReadBox(ReadOnlySpan<char> value)
    {
        // One more than a box can have, so that a longer list is seen to be too long.
        Span<Range> values = stackalloc Range[SideCount + 1];
        var count = value.Split(values, ' ', StringSplitOptions.RemoveEmptyEntries);
        if (count is 0 or > SideCount)
        {
            return null;
        }

        var top = ReadLength(value[values[0]]);
        var right = count > 1 ? ReadLength(value[values[1]]) : top;
        var bottom = count > BottomIndex ? ReadLength(value[values[BottomIndex]]) : top;
        var left = count > LeftIndex ? ReadLength(value[values[LeftIndex]]) : right;
        return new(left, top, right, bottom);
    }

    /// <summary>Reads a CSS length including zero.</summary>
    /// <param name="value">The CSS length.</param>
    /// <returns>The length, or 0 when it cannot be read.</returns>
    private static double ReadLength(ReadOnlySpan<char> value) => CssDocumentValues.ParseLength(value, null) ?? 0;

    /// <summary>Determines whether one value of a border means that the border is not drawn.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for a hidden line style, and for a width of zero in any unit.</returns>
    private static bool IsHidden(ReadOnlySpan<char> value) =>
        value.Equals("none", StringComparison.OrdinalIgnoreCase)
        || value.Equals("hidden", StringComparison.OrdinalIgnoreCase)
        || (double.TryParse(value.TrimEnd(UnitLetters), NumberStyles.Float, CultureInfo.InvariantCulture, out var width) && width is 0);

    /// <summary>Reads a vertical content alignment value.</summary>
    /// <param name="value">The CSS alignment.</param>
    /// <returns>Center for <c>middle</c>, bottom for <c>bottom</c>, and top for any other value.</returns>
    private static VerticalAlignment ReadAlignment(ReadOnlySpan<char> value)
    {
        if (value.Equals("middle", StringComparison.OrdinalIgnoreCase))
        {
            return VerticalAlignment.Center;
        }

        return value.Equals("bottom", StringComparison.OrdinalIgnoreCase) ? VerticalAlignment.Bottom : VerticalAlignment.Top;
    }
}
