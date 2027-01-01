// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Layout;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="TextSegment"/>.</summary>
public sealed class TextSegmentPropertyTests
{
    /// <summary>The largest offset generated.</summary>
    private const int Largest = 1000;

    /// <summary>The table one of the changes puts a segment in.</summary>
    private static readonly RichTextTable SharedTable = new();

    /// <summary>Changes that each alter one part of the formatting.</summary>
    private static readonly Action<TextSegment>[] Changes =
    [
        static s => s.IsBold = true,
        static s => s.IsItalic = true,
        static s => s.IsUnderline = true,
        static s => s.IsStrikethrough = true,
        static s => s.Foreground = Brushes.Red,
        static s => s.Background = Brushes.Red,
        static s => s.FontSize = 1,
        static s => s.FontFamily = new("Arial"),
        static s => s.HyperlinkNavigationUri = "https://example.test/",
        static s => s.HyperlinkTarget = "_blank",
        static s => s.Table = SharedTable,
        static s => s.ListMarker = "-",
        static s => s.IsLineBreak = true,
        static s => s.IsParagraphBreak = true,
        static s => s.IsPageBreak = true,
        static s => s.BreakPageBefore = true,
        static s => s.IsImage = true,
        static s => s.ImageAlignment = HorizontalAlignment.Right,
    ];

    /// <summary>Checks a segment covers its text from where it starts, and has decorations only when asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Positions_AndStyles_FollowTheContent()
    {
        Gen.Select(Gen.String, Gen.Int[0, Largest], Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (text, start, bold, italic, underline, strike) =>
            {
                var segment = new TextSegment(text, start) { IsBold = bold, IsItalic = italic, IsUnderline = underline, IsStrikethrough = strike };
                var decorations = segment.TextDecorations;
                return segment.Length == text.Length
                    && segment.EndIndex == start + text.Length
                    && segment.HasRenderableText == (text.Length > 0)
                    && segment.FontWeight == (bold ? FontWeight.Bold : FontWeight.Normal)
                    && segment.FontStyle == (italic ? FontStyle.Italic : FontStyle.Normal)
                    && (segment.TextDecorations is null) == (!underline && !strike)
                    && Has(decorations, TextDecorationLocation.Underline) == underline
                    && Has(decorations, TextDecorationLocation.Strikethrough) == strike;
            },
            threads: 1);

        await Assert.That(new TextSegment(null!, 0).Text).IsEqualTo(string.Empty);
    }

    /// <summary>Checks each factory makes a segment of its own kind at the given place.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Factories_MakeTheirKind()
    {
        Gen.Select(Gen.Int[0, Largest], Gen.Enum<TextAlignment>(), Gen.Enum<HorizontalAlignment>(), Gen.Double[1, Largest], Drawn.Of).Sample(
            static (offset, alignment, horizontal, size) =>
            {
                var line = TextSegment.CreateLineBreak(offset);
                var plain = TextSegment.CreateParagraphBreak(offset);
                var aligned = TextSegment.CreateParagraphBreak(offset, alignment);
                var image = TextSegment.CreateImage(offset, "picture.png", horizontal, size, null);
                return line is { IsLineBreak: true, IsParagraphBreak: false }
                    && line.StartIndex == offset
                    && line.Text == Environment.NewLine
                    && plain is { IsParagraphBreak: true, ParagraphAlignment: null }
                    && aligned.ParagraphAlignment == alignment
                    && image is { IsImage: true, Length: 1, ImageSource: "picture.png", ImageHeight: null }
                    && image.ImageAlignment == horizontal
                    && image.ImageWidth?.CompareTo(size) == 0;
            },
            threads: 1);

        await Assert.That(TextSegment.CreateLineBreak(1).EndIndex).IsEqualTo(1 + Environment.NewLine.Length);
    }

    /// <summary>Checks the parts of a link and of a picture are each kept apart, whichever is set and however often.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Details_AreKeptApart()
    {
        const int passes = 2;
        var text = Gen.OneOf(null, "a", "b");
        var number = Gen.OneOf<double?>(null, 1, Largest);
        Gen.Select(text, text, text, number, number, Drawn.Of).Sample(
            static (address, target, description, width, height) =>
            {
                var link = TextSegment.CreateText("c", 1, address, target);
                var image = TextSegment.CreateImage(1, HorizontalAlignment.Right, new(ImageAlternativeText: description, ImageWidth: width, ImageHeight: height));
                var both = new TextSegment("c", 1);
                for (var pass = 0; pass < passes; pass++)
                {
                    both.HyperlinkNavigationUri = address;
                    both.HyperlinkTarget = target;
                    both.Table = description is null ? null : SharedTable;
                    both.ListMarker = description;
                    both.ImageSource = description;
                    both.ImageAlternativeText = description;
                    both.ImageWidth = width;
                    both.ImageHeight = height;
                }

                return link.HyperlinkNavigationUri == both.HyperlinkNavigationUri
                    && link.HyperlinkTarget == both.HyperlinkTarget
                    && link.HasSameFormatting(both) == (description is null)
                    && both.ListMarker == description
                    && both.Table is null == description is null
                    && image is { IsImage: true, ImageAlignment: HorizontalAlignment.Right, HyperlinkNavigationUri: null, Table: null, ListMarker: null }
                    && both.ImageSource == description
                    && both.ImageAlternativeText == image.ImageAlternativeText
                    && Nullable.Equals(both.ImageWidth, image.ImageWidth)
                    && Nullable.Equals(both.ImageHeight, image.ImageHeight);
            },
            threads: 1);

        await Assert.That(TextSegmentDetails.None).IsEqualTo(new());
    }

    /// <summary>Checks a copy has the same formatting, and any one change to it is seen.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Clone_HasTheSameFormattingUntilChanged()
    {
        Gen.Select(Gen.String, Gen.Int[0, Largest], Gen.Int[0, Changes.Length - 1], Gen.Int[0, Changes.Length - 1], Drawn.Of).Sample(
            static (text, start, first, second) =>
            {
                var segment = new TextSegment(text, start) { ImageSource = "a.png", ImageAlternativeText = "a", ImageWidth = 1, ImageHeight = 1 };
                Changes[first](segment);
                var copy = segment.Clone();
                var isCopied = !ReferenceEquals(copy, segment)
                    && copy.Text == segment.Text
                    && copy.StartIndex == start
                    && copy.ImageSource == segment.ImageSource
                    && copy.ImageAlternativeText == segment.ImageAlternativeText
                    && copy.HasSameFormatting(segment)
                    && segment.HasSameFormatting(copy);
                Changes[second](copy);
                return isCopied && copy.HasSameFormatting(segment) == (first == second || IsUnchanged(segment, second));
            },
            threads: 1);

        await Assert.That(new TextSegment("a", 0).HasSameFormatting(null!)).IsFalse();
        await Assert.That(new TextSegment("a", 0) { FontSize = 1 }.HasSameFormatting(new("a", 0) { FontSize = Largest })).IsFalse();
    }

    /// <summary>Determines whether decorations include one place.</summary>
    /// <param name="decorations">The decorations.</param>
    /// <param name="location">The place.</param>
    /// <returns>Whether they do.</returns>
    private static bool Has(TextDecorationCollection? decorations, TextDecorationLocation location)
    {
        foreach (var decoration in decorations ?? [])
        {
            if (decoration.Location == location)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Determines whether applying a change leaves a segment's formatting as it was.</summary>
    /// <param name="segment">The segment.</param>
    /// <param name="change">The change.</param>
    /// <returns>Whether it does.</returns>
    private static bool IsUnchanged(TextSegment segment, int change)
    {
        var changed = segment.Clone();
        Changes[change](changed);
        return changed.HasSameFormatting(segment);
    }
}
