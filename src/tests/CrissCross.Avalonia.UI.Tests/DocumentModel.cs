// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Makes random documents and reads the characters and styles they hold, as the document model sees them.</summary>
internal static class DocumentModel
{
    /// <summary>The marker that ends a paragraph.</summary>
    internal const char ParagraphEnd = '\n';

    /// <summary>Half points in one pixel times two.</summary>
    private const double HalfPointsPerPixel = 1.5;

    /// <summary>The most parts in a generated list.</summary>
    private const int Most = 4;

    /// <summary>Every style bit set.</summary>
    private const int AllStyles = 15;

    /// <summary>The smallest size, in steps.</summary>
    private const int SmallestSize = 2;

    /// <summary>The largest size, in steps.</summary>
    private const int LargestSize = 8;

    /// <summary>The pixels in one size step, chosen so each size is a whole number of half points.</summary>
    private const int SizeStep = 4;

    /// <summary>The value that stands for no color.</summary>
    private const int NoColor = -1;

    /// <summary>The largest color.</summary>
    private const int White = 0xFFFFFF;

    /// <summary>One run of styled text.</summary>
    private static readonly Gen<string> Runs = Gen.Select(
        Gen.OneOf(Gen.Char['a', 'z'], Gen.OneOf('{', '}', '\\', '\u00E9', '\u4E2D', '&')).Array[1, Most], // e acute, CJK character for middle
        Gen.Int[0, AllStyles],
        Gen.OneOf(Gen.Const(0), Gen.Int[SmallestSize, LargestSize]),
        Gen.OneOf(Gen.Const(NoColor), Gen.Int[0, White]),
        static (letters, style, size, color) => Write(new(letters), style, size * SizeStep, color));

    /// <summary>Gets documents of paragraphs of styled runs.</summary>
    internal static Gen<string> Paragraphs { get; } = Runs.Array[1, Most]
        .Select(static runs => $"<p>{string.Concat(runs)}</p>")
        .Array[1, Most]
        .Select(string.Concat);

    /// <summary>Reads each character of a document with its style.</summary>
    /// <param name="html">The document.</param>
    /// <param name="defaultHalfPoints">The size given to text with none, for a format that has a default size.</param>
    /// <returns>One line for each character, with its style.</returns>
    internal static string Characters(string html, int defaultHalfPoints = 0)
    {
        var document = new RichTextDocument();
        document.SetText(html);
        var result = new StringBuilder();
        foreach (var segment in document.Segments)
        {
            if (segment.IsParagraphBreak || segment.IsLineBreak)
            {
                continue;
            }

            var color = (segment.Foreground as ISolidColorBrush)?.Color;
            var halfPoints = segment.FontSize is { } size ? (int)Math.Round(size * HalfPointsPerPixel) : defaultHalfPoints;
            var style = Style(segment.IsBold, segment.IsItalic, segment.IsUnderline, segment.IsStrikethrough, halfPoints, color?.ToUInt32() & 0xFFFFFF);
            foreach (var character in segment.Text)
            {
                Add(result, character, style);
            }
        }

        return result.ToString();
    }

    /// <summary>Adds one character and its style.</summary>
    /// <param name="result">The description.</param>
    /// <param name="character">The character.</param>
    /// <param name="style">The style.</param>
    internal static void Add(StringBuilder result, char character, string style)
    {
        if (character is '\r' or ParagraphEnd)
        {
            return;
        }

        _ = result.Append(character).Append(style).Append(';');
    }

    /// <summary>Describes a style.</summary>
    /// <param name="bold">Whether the text is bold.</param>
    /// <param name="italic">Whether it is italic.</param>
    /// <param name="underline">Whether it is underlined.</param>
    /// <param name="strike">Whether it is struck through.</param>
    /// <param name="halfPoints">The size in half points, or 0 when none is set.</param>
    /// <param name="color">The color, or <see langword="null"/> when none is set.</param>
    /// <returns>The description.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string Style(bool bold, bool italic, bool underline, bool strike, int halfPoints, uint? color) => string.Create(
        CultureInfo.InvariantCulture,
        $"[{(bold ? 'b' : '-')}{(italic ? 'i' : '-')}{(underline ? 'u' : '-')}{(strike ? 's' : '-')} {halfPoints} {color}]");

    /// <summary>Writes one run.</summary>
    /// <param name="text">The text.</param>
    /// <param name="style">Bits choosing bold, italic, underline and strikethrough.</param>
    /// <param name="size">The size in pixels, or 0 for none.</param>
    /// <param name="color">The color, or -1 for none.</param>
    /// <returns>The markup.</returns>
    private static string Write(string text, int style, int size, int color)
    {
        var markup = System.Net.WebUtility.HtmlEncode(text);
        string[] tags = ["b", "i", "u", "s"];
        for (var bit = 0; bit < tags.Length; bit++)
        {
            if ((style & (1 << bit)) != 0)
            {
                markup = $"<{tags[bit]}>{markup}</{tags[bit]}>";
            }
        }

        var css = new StringBuilder();
        if (size > 0)
        {
            _ = css.Append(CultureInfo.InvariantCulture, $"font-size:{size}px;");
        }

        if (color >= 0)
        {
            _ = css.Append(CultureInfo.InvariantCulture, $"color:#{color:x6};");
        }

        return css.Length == 0 ? markup : $"<span style=\"{css}\">{markup}</span>";
    }
}
