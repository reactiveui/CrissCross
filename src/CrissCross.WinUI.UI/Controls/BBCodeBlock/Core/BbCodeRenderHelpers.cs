// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.BBCode;
#else
namespace CrissCross.WinUI.UI.Controls.BBCode;
#endif

/// <summary>Reads sizes, colors, addresses, lists and tables from BBCode tags.</summary>
internal static partial class BbCodeRenderHelpers
{
    /// <summary>The number of digits in a short color without alpha.</summary>
    private const int ShortColorLength = 3;

    /// <summary>The number of digits in a short color with alpha.</summary>
    private const int ShortAlphaColorLength = 4;

    /// <summary>The number of digits in a color without alpha.</summary>
    private const int ColorLength = 6;

    /// <summary>The number of digits in a color with alpha.</summary>
    private const int AlphaColorLength = 8;

    /// <summary>The number of bits in a color channel.</summary>
    private const int ChannelBits = 8;

    /// <summary>Gets the width of an element that is as wide as the control.</summary>
    /// <param name="available">The width that the control can use, or infinity for no limit.</param>
    /// <param name="inset">The space taken by the elements around the element.</param>
    /// <param name="minimum">The width to use when there is no limit.</param>
    /// <returns>The width.</returns>
    internal static double GetWideWidth(double available, double inset, double minimum) =>
        double.IsFinite(available) ? Math.Max(0D, available - inset) : minimum;

    /// <summary>Gets the address of a link tag.</summary>
    /// <param name="node">The link tag. Without a value, its text is the address.</param>
    /// <returns>The address. The address of a mail tag starts with <c>mailto:</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string GetLinkAddress(BbCodeNode node) => BbCodeTags.LinkAddress(node.Name, node.Value ?? node.GetText());

    /// <inheritdoc cref="BbCodeTags.MediaAddress"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string GetMediaAddress(string name, string value) => BbCodeTags.MediaAddress(name, value);

    /// <summary>Gets the text alignment of a tag.</summary>
    /// <param name="node">A tag with the name of an alignment, or an align tag with the alignment as its value.</param>
    /// <returns>The alignment. It is left for an unknown name.</returns>
    internal static TextAlignment GetAlignment(BbCodeNode node) =>
        BbCodeTags.Alignment(node.Name, node.Value) switch
        {
            BbCodeAlignment.Center => TextAlignment.Center,
            BbCodeAlignment.Right => TextAlignment.Right,
            BbCodeAlignment.Justify => TextAlignment.Justify,
            _ => TextAlignment.Left,
        };

    /// <summary>Gets the level of a heading.</summary>
    /// <param name="node">A tag such as h3, or a heading tag with the level as its value.</param>
    /// <returns>The level from 1 to 6. It is 2 when the tag has no valid level.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int GetHeadingLevel(BbCodeNode node) => BbCodeTags.HeadingLevel(node.Name, node.Value);

    /// <inheritdoc cref="BbCodeTags.HeadingFontSize"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static double GetHeadingFontSize(int level) => BbCodeTags.HeadingFontSize(level);

    /// <summary>Reads a rating.</summary>
    /// <param name="node">The rating tag. Its max attribute sets the number of stars.</param>
    /// <returns>The stars to show and a sentence that describes them.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static BbCodeRating GetRating(BbCodeNode node) =>
        BbCodeTags.Rating(node.Value ?? node.GetText(), node.Attributes.TryGetValue("max", out var maximum) ? maximum : null);

    /// <summary>Reads a color.</summary>
    /// <param name="value">A color name, or a number sign with 3, 4, 6 or 8 hexadecimal digits. Alpha comes first.</param>
    /// <param name="color">Receives the color.</param>
    /// <returns><c>true</c> when the text is a color; otherwise, <c>false</c>.</returns>
    internal static bool TryParseColor(string? value, out Color color)
    {
        color = default;
        var text = (value ?? string.Empty).AsSpan().Trim();
        if (text.IsEmpty)
        {
            return false;
        }

        if (text[0] == '#')
        {
            return TryParseHexColor(text[1..], out color);
        }

        var named = System.Drawing.Color.FromName(text.ToString());
        if (!named.IsKnownColor || named.IsSystemColor)
        {
            return false;
        }

        color = Color.FromArgb(named.A, named.R, named.G, named.B);
        return true;
    }

    /// <summary>Reads the digits of a color.</summary>
    /// <param name="digits">The digits without the number sign.</param>
    /// <param name="color">Receives the color.</param>
    /// <returns><c>true</c> when the digits are a color; otherwise, <c>false</c>.</returns>
    private static bool TryParseHexColor(ReadOnlySpan<char> digits, out Color color)
    {
        color = default;
        if (digits.Length is not (ShortColorLength or ShortAlphaColorLength or ColorLength or AlphaColorLength)
            || !uint.TryParse(digits, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var number))
        {
            return false;
        }

        var isShort = digits.Length <= ShortAlphaColorLength;
        var blue = TakeChannel(ref number, isShort);
        var green = TakeChannel(ref number, isShort);
        var red = TakeChannel(ref number, isShort);
        var alpha = digits.Length is ShortColorLength or ColorLength ? byte.MaxValue : TakeChannel(ref number, isShort);
        color = Color.FromArgb(alpha, red, green, blue);
        return true;
    }

    /// <summary>Takes the last channel from a color number.</summary>
    /// <param name="number">The number. The method removes the channel from it.</param>
    /// <param name="isShort">Whether the channel has one digit, which stands for two equal digits.</param>
    /// <returns>The channel.</returns>
    private static byte TakeChannel(ref uint number, bool isShort)
    {
        const uint digitMask = 0xF;
        const uint repeatDigit = 0x11;
        const int digitBits = 4;
        var channel = isShort ? (number & digitMask) * repeatDigit : number & byte.MaxValue;
        number >>= isShort ? digitBits : ChannelBits;
        return (byte)channel;
    }
}
