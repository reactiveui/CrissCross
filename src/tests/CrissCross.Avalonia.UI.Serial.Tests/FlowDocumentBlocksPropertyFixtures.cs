// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Text;
using Avalonia.Layout;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the flow document blocks tests share.</summary>
internal static class FlowDocumentBlocksPropertyFixtures
{
    /// <summary>The most paragraphs, or pieces in one paragraph.</summary>
    internal const int Most = 4;

    /// <summary>The flag of bold.</summary>
    internal const int Bold = 1;

    /// <summary>The flag of italic.</summary>
    internal const int Italic = 2;

    /// <summary>The flag of underline.</summary>
    internal const int Underline = 4;

    /// <summary>The number of format combinations.</summary>
    internal const int Combinations = 8;

    /// <summary>The number of kinds of piece.</summary>
    internal const int Kinds = 3;

    /// <summary>The kind of a line break.</summary>
    internal const int BreakKind = 1;

    /// <summary>The kind of a picture.</summary>
    internal const int PictureKind = 2;

    /// <summary>The smallest written size.</summary>
    internal const int SmallestSize = 8;

    /// <summary>The largest written size.</summary>
    internal const int LargestSize = 72;

    /// <summary>A piece of a paragraph.</summary>
    internal static readonly Gen<Piece> Pieces = Gen.Select(
        Gen.Int[0, Kinds - 1],
        Gen.Int[0, Combinations - 1],
        Gen.Int[SmallestSize, LargestSize],
        Gen.Int[0, byte.MaxValue],
        Gen.Bool,
        static (kind, flags, size, shade, isStyled) => new Piece(kind, flags, size, (byte)shade, isStyled));

    /// <summary>A paragraph with its alignment.</summary>
    internal static readonly Gen<Drawn<int, Piece[]>> Paragraphs =
        Gen.Select(Gen.Int[0, Alignments.Count - 1], Pieces.Array[1, Most], Drawn.Of);

    /// <summary>Gets the paragraph alignments and how they are written.</summary>
    internal static IReadOnlyList<Drawn<string, TextAlignment>> Alignments =>
    [
        new("left", TextAlignment.Left),
        new("center", TextAlignment.Center),
        new("right", TextAlignment.Right),
        new("justify", TextAlignment.Justify),
    ];

    /// <summary>Writes paragraphs as HTML.</summary>
    /// <param name="paragraphs">The paragraphs.</param>
    /// <returns>The source.</returns>
    internal static string Write(Drawn<int, Piece[]>[] paragraphs)
    {
        var html = new StringBuilder();
        foreach (var (alignment, pieces) in paragraphs)
        {
            _ = html.Append("<p style=\"text-align:").Append(Alignments[alignment].First).Append("\">");
            foreach (var piece in pieces)
            {
                _ = piece.Kind switch
                {
                    BreakKind => html.Append("<br>"),
                    PictureKind => WritePicture(html, piece),
                    _ => WriteRun(html, piece),
                };
            }

            _ = html.Append("</p>");
        }

        return html.ToString();
    }

    /// <summary>Appends the image element of a piece.</summary>
    /// <param name="html">The source being written.</param>
    /// <param name="piece">The image.</param>
    /// <returns>The same source.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static StringBuilder WritePicture(StringBuilder html, Piece piece) => html
        .Append(CultureInfo.InvariantCulture, $"<img src=\"p{piece.Shade}.png\" width=\"{piece.Size}\" height=\"{piece.Shade + 1}\"")
        .Append(piece.IsStyled ? " align=\"right\">" : " align=\"left\">");

    /// <summary>Writes a run of text with its formats.</summary>
    /// <param name="html">Receives the run.</param>
    /// <param name="piece">The piece to write.</param>
    /// <returns>The builder that was given.</returns>
    internal static StringBuilder WriteRun(StringBuilder html, Piece piece)
    {
        _ = html.Append("<span style=\"");
        if (piece.IsStyled)
        {
            _ = html.Append(CultureInfo.InvariantCulture, $"color:#{piece.Shade:x2}0000;background-color:#0000{piece.Shade:x2};font-size:{piece.Size}px;font-family:Consolas");
        }

        _ = html.Append("\">")
            .Append((piece.Flags & Bold) != 0 ? "<b>" : string.Empty)
            .Append((piece.Flags & Italic) != 0 ? "<i>" : string.Empty)
            .Append((piece.Flags & Underline) != 0 ? "<u>" : string.Empty)
            .Append('t').Append(piece.Shade)
            .Append((piece.Flags & Underline) != 0 ? "</u>" : string.Empty)
            .Append((piece.Flags & Italic) != 0 ? "</i>" : string.Empty)
            .Append((piece.Flags & Bold) != 0 ? "</b>" : string.Empty);
        return html.Append("</span>");
    }

    /// <summary>Writes out the blocks the paragraphs ought to give.</summary>
    /// <param name="paragraphs">The paragraphs.</param>
    /// <returns>The description.</returns>
    internal static string Expect(Drawn<int, Piece[]>[] paragraphs)
    {
        var expected = new StringBuilder();
        foreach (var (alignment, pieces) in paragraphs)
        {
            _ = expected.Append('[').Append(Alignments[alignment].Second);
            foreach (var piece in pieces)
            {
                _ = piece.Kind switch
                {
                    BreakKind => expected.Append("(break)"),
                    PictureKind => expected.Append(CultureInfo.InvariantCulture, $"(picture p{piece.Shade}.png {piece.Size} {piece.Shade + 1} {Side(piece)})"),
                    _ => expected.Append(CultureInfo.InvariantCulture, $"(t{piece.Shade} {piece.Flags} {Expected(piece)})"),
                };
            }

            _ = expected.Append(']');
        }

        return expected.ToString();
    }

    /// <summary>Gets the side a picture is written on.</summary>
    /// <param name="piece">The picture.</param>
    /// <returns>The side.</returns>
    internal static HorizontalAlignment Side(Piece piece) => piece.IsStyled ? HorizontalAlignment.Right : HorizontalAlignment.Left;

    /// <summary>Writes out the colours and font a run ought to have.</summary>
    /// <param name="piece">The run that was written.</param>
    /// <returns>What it ought to be described as.</returns>
    internal static string Expected(Piece piece) => piece.IsStyled
        ? string.Create(CultureInfo.InvariantCulture, $"{Color.FromRgb(piece.Shade, 0, 0)} {Color.FromRgb(0, 0, piece.Shade)} {piece.Size} Consolas")
        : "   ";

    /// <summary>Writes out the blocks of a document.</summary>
    /// <param name="blocks">The blocks.</param>
    /// <returns>The description.</returns>
    internal static string Describe(IReadOnlyList<IFlowBlock> blocks)
    {
        var described = new StringBuilder();
        foreach (var block in blocks)
        {
            var paragraph = (FlowDocument.Paragraph)block;
            _ = described.Append('[').Append(paragraph.TextAlignment);
            foreach (var inline in paragraph.Inlines)
            {
                _ = inline switch
                {
                    FlowDocument.LineBreakInline => described.Append("(break)"),
                    FlowDocument.ImageInline image => described.Append(CultureInfo.InvariantCulture, $"(picture {image.Source} {image.Width} {image.Height} {image.Alignment})"),
                    FlowDocument.RunInline run => described.Append(CultureInfo.InvariantCulture, $"({run.Text} {Flags(run)} {Colours(run)})"),
                    _ => described.Append("(other)"),
                };
            }

            _ = described.Append(']');
        }

        return described.ToString();
    }

    /// <summary>Reads the formats of a run.</summary>
    /// <param name="run">The run.</param>
    /// <returns>The flags.</returns>
    internal static int Flags(FlowDocument.RunInline run)
    {
        var flags = run.FontWeight == FontWeight.Bold ? Bold : 0;
        flags |= run.FontStyle == FontStyle.Italic ? Italic : 0;
        foreach (var decoration in run.TextDecorations)
        {
            flags |= decoration.Location == TextDecorationLocation.Underline ? Underline : 0;
        }

        return flags;
    }

    /// <summary>Reads the colours and font of a run.</summary>
    /// <param name="run">The run.</param>
    /// <returns>The description.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static string Colours(FlowDocument.RunInline run) => string.Create(
        CultureInfo.InvariantCulture,
        $"{(run.Foreground as ISolidColorBrush)?.Color} {(run.Background as ISolidColorBrush)?.Color} {run.FontSize} {run.FontFamily?.Name}");

    /// <summary>One piece of a paragraph.</summary>
    /// <param name="Kind">A run, a line break or a picture.</param>
    /// <param name="Flags">The formats of a run.</param>
    /// <param name="Size">The font size of a run, or the width of a picture.</param>
    /// <param name="Shade">What tells one piece from another.</param>
    /// <param name="IsStyled">Whether a run has colours and a font, or a picture is on the right.</param>
    [System.Diagnostics.DebuggerDisplay("Piece: {Kind}")]
    internal sealed record Piece(int Kind, int Flags, int Size, byte Shade, bool IsStyled);
}
