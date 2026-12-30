// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.ValueCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks where labels put their text, points and pictures.</summary>
public sealed partial class LabelStylePropertyTests
{
    /// <summary>The width and height of the picture.</summary>
    private const int Size = 300;

    /// <summary>The position of the label in both directions.</summary>
    private const int Middle = 150;

    /// <summary>The number of bytes in a pixel.</summary>
    private const int BytesPerPixel = 4;

    /// <summary>The distance that a smooth edge or a slanted letter can reach outside its area.</summary>
    private const int Edge = 2;

    /// <summary>The radius of the point.</summary>
    private const int Radius = 8;

    /// <summary>A line of text with gaps between its letters.</summary>
    private const string Line = "Hq H";

    /// <summary>Makes any alignment.</summary>
    private static readonly Gen<Alignment> Alignments = Gen.Enum<Alignment>();

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new LabelStyle(),
                SettingCheck.Of<LabelStyle, Color>(
                    nameof(LabelStyle.PointColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.PointColor = value,
                    static owner => owner.PointColor),
                SettingCheck.Of<LabelStyle, float>(
                    nameof(LabelStyle.BorderRadiusX),
                    ValidValues.Number.Select(static value => (float)value),
                    static (owner, value) => owner.BorderRadiusX = value,
                    static owner => owner.BorderRadiusX),
                SettingCheck.Of<LabelStyle, float>(
                    nameof(LabelStyle.BorderRadiusY),
                    ValidValues.Number.Select(static value => (float)value),
                    static (owner, value) => owner.BorderRadiusY = value,
                    static owner => owner.BorderRadiusY),
                SettingCheck.Of<LabelStyle, PixelOffset>(
                    nameof(LabelStyle.ShadowOffset),
                    Gen.Select(ValidValues.Number.Select(static value => (float)value), ValidValues.Number.Select(static value => (float)value), static (x, y) => new PixelOffset(x, y)),
                    static (owner, value) => owner.ShadowOffset = value,
                    static owner => owner.ShadowOffset),
                SettingCheck.Of<LabelStyle, bool>(
                    nameof(LabelStyle.AntiAliasBackground),
                    Gen.Bool,
                    static (owner, value) => owner.AntiAliasBackground = value,
                    static owner => owner.AntiAliasBackground),
                SettingCheck.Of<LabelStyle, bool>(nameof(LabelStyle.AntiAliasText), Gen.Bool, static (owner, value) => owner.AntiAliasText = value, static owner => owner.AntiAliasText),
                SettingCheck.Of<LabelStyle, double>(
                    nameof(LabelStyle.UnderlineOffset),
                    ValidValues.Number,
                    static (owner, value) => owner.UnderlineOffset = value,
                    static owner => owner.UnderlineOffset)) > 0).IsTrue();

    /// <summary>Checks text stays in the area that is reported, and the area is on the right side of the label's position.</summary>
    /// <param name="font">A font. One with letters that reach far below its lines still sits in its area. A missing font gives the default one.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("")]
    [Arguments("Noto Sans CJK JP")]
    [Arguments("Latin Modern Math")]
    [Arguments("Helvetica")]
    public async Task Text_StaysInItsArea(string font) =>
        await Assert.That(() => Gen.Select(Alignments, Gen.Int[1, 4].Array[1, 4], Gen.Int[8, 30].Nullable(), Gen.Int[0, 9], Drawn.Of).Sample(input =>
        {
            var (alignment, lines, spacing, padding) = input;
            var style = new LabelStyle
            {
                FontName = font.Length == 0 ? LabelStyle.Default.FontName : font,
                Alignment = alignment,
                LineSpacing = spacing,
                PixelPadding = new(padding),
                Text = string.Join('\n', Array.ConvertAll(lines, static repeats => string.Concat(Enumerable.Repeat(Line, repeats)))),
            };
            var ink = GetInk(style);
            var text = style.LastRenderPixelRect.Contract(padding);
            return ink is { } box
                && box.Left >= text.Left - Edge && box.Right <= text.Right + Edge && box.Top >= text.Top - Edge && box.Bottom <= text.Bottom + Edge
                && Math.Abs(text.Left + (text.Width * alignment.HorizontalFraction()) - Middle) < 1
                && Math.Abs(text.Top + (text.Height * (1 - alignment.VerticalFraction())) - Middle) < 1;
        })).ThrowsNothing();

    /// <summary>Checks the point is around the label's position, wherever the text moves to.</summary>
    /// <param name="isFilled">Whether the point is filled.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Point_MarksThePosition(bool isFilled) =>
        await Assert.That(() => Gen.Select(Alignments, Gen.Int[-40, 40], Gen.Int[0, 359], Drawn.Of).Sample(input =>
        {
            var (alignment, offset, rotation) = input;
            var style = new LabelStyle
            {
                Alignment = alignment,
                OffsetX = offset,
                OffsetY = -offset,
                Rotation = rotation,
                Text = Line,
                ForeColor = Colors.Transparent,
                PointSize = Radius,
                PointFilled = isFilled,
            };
            var pixels = Draw(style);
            var ink = FindInk(pixels);
            return ink is { } box
                && Math.Abs(box.Left - (Middle - Radius)) <= Edge && Math.Abs(box.Right - (Middle + Radius)) <= Edge
                && Math.Abs(box.Top - (Middle - Radius)) <= Edge && Math.Abs(box.Bottom - (Middle + Radius)) <= Edge
                && IsInk(pixels, Middle, Middle) == isFilled;
        })).ThrowsNothing();

    /// <summary>Checks an underline runs under the whole of the text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Underline_RunsUnderTheText()
    {
        var plain = new LabelStyle { Text = Line };
        var underlined = new LabelStyle { Text = Line, Underline = true };
        var hidden = new LabelStyle { Text = Line, Underline = true, UnderlineWidth = 0 };

        await Assert.That(HasFullRow(plain)).IsFalse();
        await Assert.That(HasFullRow(underlined)).IsTrue();
        await Assert.That(HasFullRow(hidden)).IsFalse();
    }

    /// <summary>Checks every line of an underlined label looks the same.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Underline_LeavesLaterLinesAlone()
    {
        const int Spacing = 20;
        const int RowLength = Size * BytesPerPixel;
        var pixels = Draw(new() { Text = $"{Line}\n{Line}", Underline = true, LineSpacing = Spacing });
        var first = pixels.AsSpan(Middle * RowLength, Spacing * RowLength).ToArray();
        var second = pixels.AsSpan((Middle + Spacing) * RowLength, Spacing * RowLength).ToArray();

        await Assert.That(first.AsSpan().SequenceEqual(second)).IsTrue();
    }

    /// <summary>Checks the background, border and shadow surround the text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Box_SurroundsTheText()
    {
        var filled = new LabelStyle { Text = Line, ForeColor = Colors.Transparent, BackgroundColor = Colors.Red, Padding = Radius, BorderWidth = 0 };
        var bordered = new LabelStyle { Text = Line, ForeColor = Colors.Transparent, BorderColor = Colors.Red, Padding = Radius };
        var shadowed = new LabelStyle { Text = Line, ForeColor = Colors.Transparent, ShadowColor = Colors.Red, Padding = Radius };
        var box = GetInk(filled)!.Value;

        await Assert.That(Math.Abs(box.Left - (Middle - Radius))).IsLessThanOrEqualTo(Edge);
        await Assert.That(Math.Abs(box.Top - (Middle - Radius))).IsLessThanOrEqualTo(Edge);
        await Assert.That(Math.Abs(GetInk(bordered)!.Value.Left - box.Left)).IsLessThanOrEqualTo(Edge);
        await Assert.That(IsInk(Draw(bordered), Middle, Middle)).IsFalse();
        await Assert.That(GetInk(shadowed)!.Value.Left).IsGreaterThan(box.Left);
        await Assert.That(shadowed.LastRenderPixelRect.Right).IsGreaterThan(filled.LastRenderPixelRect.Right);
    }

    /// <summary>Checks a picture replaces the text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Image_ReplacesTheText()
    {
        const int Width = 30;
        const int Height = 20;
        using var paint = Paint.NewDisposablePaint();
        var style = new LabelStyle { Text = Line, Image = new(Width, Height, Colors.Red) };
        var ink = GetInk(style)!.Value;

        await Assert.That(style.Measure(paint).Size).IsEqualTo(new(Width, Height));
        await Assert.That(Math.Abs(ink.Left - Middle)).IsLessThanOrEqualTo(1);
        await Assert.That(Math.Abs(ink.Right - (Middle + Width))).IsLessThanOrEqualTo(1);
        await Assert.That(Math.Abs(ink.Bottom - (Middle + Height))).IsLessThanOrEqualTo(1);
    }

    /// <summary>Checks labels with nothing to show draw nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HiddenLabel_DrawsNothing()
    {
        await Assert.That(GetInk(new() { Text = Line, IsVisible = false })).IsNull();
        await Assert.That(GetInk(new() { BackgroundColor = Colors.Red })).IsNull();
        await Assert.That(GetInk(new() { Text = Line }, bottom: false)).IsNotNull();
    }

    /// <summary>Checks the widest and highest text are found.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Measuring_FindsTheLargest()
    {
        const string High = "H\nH";
        string[] texts = ["H", Line, High, string.Empty];
        using var paint = Paint.NewDisposablePaint();
        var style = new LabelStyle();
        var (widest, width) = style.MeasureWidestString(texts, paint);
        var (highest, height) = style.MeasureHighestString(texts, paint);

        await Assert.That(widest).IsEqualTo(Line);
        await Assert.That(width.Length).IsEqualTo(style.Measure(Line, paint).Width);
        await Assert.That(highest).IsEqualTo(High);
        await Assert.That(height).IsEqualTo(style.Measure(High, paint).Height);
        await Assert.That(style.MeasureWidestString([], paint).Text).IsEmpty();
    }

    /// <summary>Checks text can be placed against each edge of an area.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RenderLocation_IsAgainstTheEdge()
    {
        var area = new PixelRect(0, Size, Size, 0);
        using var paint = Paint.NewDisposablePaint();
        var style = new LabelStyle { Text = Line };
        var text = style.Measure(paint).Size;
        foreach (var alignment in Enum.GetValues<Alignment>())
        {
            var location = style.GetRenderLocation(area, alignment, Edge, Edge, paint);
            var across = alignment.HorizontalFraction();
            var down = 1 - alignment.VerticalFraction();
            var expected = new Pixel(GetEdge(across, text.Width), GetEdge(down, text.Height));
            await Assert.That(location.DistanceFrom(expected)).IsLessThan(1);
        }

        await Assert.That(() => style.GetRenderLocation(area, (Alignment)(-1), 0, 0, paint)).Throws<ArgumentOutOfRangeException>();
        style.Alignment = Alignment.LowerRight;
        await Assert.That(() => style.GetRenderLocation(area, Alignment.UpperLeft, 0, 0, paint)).Throws<NotSupportedException>();

        static float GetEdge(float fraction, float length) => (fraction * (Size - length)) + (fraction switch { 0 => Edge, 1 => -Edge, _ => 0 });
    }

    /// <summary>Checks the text found is the first with the largest measured extent.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FindLargestText_MatchesMeasuringEach()
    {
        var strings = Gen.String[Gen.Char["iW \n"], 0, 4].Array[0, 6];

        await Assert.That(PropertyCheck.Holds(Gen.Select(strings, Gen.Bool, Drawn.Of), static input =>
        {
            var (texts, byHeight) = input;
            LabelStyle style = new();
            using var paint = Paint.NewDisposablePaint();
            var expected = string.Empty;
            var largest = 0F;
            foreach (var text in texts)
            {
                var size = style.Measure(text, paint).Size;
                var extent = byHeight ? size.Height : size.Width;
                if (extent <= largest)
                {
                    continue;
                }

                expected = text;
                largest = extent;
            }

            var actual = LabelStyle.FindLargestText(style, texts, paint, byHeight);
            return actual.Text == expected && actual.Extent.CompareTo(largest) == 0;
        })).IsGreaterThan(0);
    }

    /// <summary>Checks a label finds a font, places itself and draws where it says.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Labels_DrawWhereTheyArePlaced()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, ValueCases.Most], Gen.Bool, Drawn.Of), static input =>
        {
            var (offset, bottom) = input;
            using var paint = Paint.NewDisposablePaint();
            using var image = SampleImages.NoiseGrayscale(offset, offset, 0);
            LabelStyle style = new() { Text = Words, Image = image, Alignment = Alignment.UpperLeft };
            style.SetBestFont();
            PixelRect area = new(0, ValueCases.Side, ValueCases.Side, 0);
            var at = style.GetRenderLocation(area, Alignment.UpperLeft, offset, offset, paint);
            using SKBitmap bitmap = new(ValueCases.Side, ValueCases.Side);
            bitmap.Erase(SKColors.Transparent);
            using (SKCanvas canvas = new(bitmap))
            {
                style.Render(canvas, at, paint, Words, bottom);
                style.Image = null;
                style.Render(canvas, at, paint, Words, bottom);
            }

            return ValueCases.Near(at.X, offset) && ValueCases.Near(at.Y, offset) && !string.IsNullOrEmpty(style.FontName) && style.LastRenderPixelRect.HasArea;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Finds the area that a label draws on.</summary>
    /// <param name="style">The label.</param>
    /// <param name="bottom">Whether the text is placed by its lowest letters.</param>
    /// <returns>The area, or <see langword="null"/> when nothing is drawn.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static PixelRect? GetInk(LabelStyle style, bool bottom = true) => FindInk(Draw(style, bottom));

    /// <summary>Finds the area with ink.</summary>
    /// <param name="pixels">The bytes of the picture.</param>
    /// <returns>The area, or <see langword="null"/> when the picture is empty.</returns>
    private static PixelRect? FindInk(byte[] pixels)
    {
        var left = Size;
        var right = -1;
        var top = Size;
        var bottom = -1;
        for (var index = 0; index < Size * Size; index++)
        {
            var row = index / Size;
            var column = index % Size;
            if (!IsInk(pixels, column, row))
            {
                continue;
            }

            left = Math.Min(left, column);
            right = Math.Max(right, column + 1);
            top = Math.Min(top, row);
            bottom = Math.Max(bottom, row + 1);
        }

        return right < 0 ? null : new PixelRect(left, right, bottom, top);
    }

    /// <summary>Looks for a row with ink all the way along the text.</summary>
    /// <param name="style">The label.</param>
    /// <returns>Whether there is one.</returns>
    private static bool HasFullRow(LabelStyle style)
    {
        var pixels = Draw(style);
        var area = FindInk(pixels)!.Value;
        for (var row = (int)area.Top; row < area.Bottom; row++)
        {
            var column = (int)area.Left + 1;
            while (column < area.Right - 1 && IsInk(pixels, column, row))
            {
                column++;
            }

            if (column >= area.Right - 1)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Checks a pixel has ink.</summary>
    /// <param name="pixels">The bytes of the picture.</param>
    /// <param name="column">The column.</param>
    /// <param name="row">The row.</param>
    /// <returns>Whether it is not empty.</returns>
    private static bool IsInk(byte[] pixels, int column, int row) => pixels[(((row * Size) + column + 1) * BytesPerPixel) - 1] != 0;

    /// <summary>Draws a label in the middle of an empty picture.</summary>
    /// <param name="style">The label.</param>
    /// <param name="bottom">Whether the text is placed by its lowest letters.</param>
    /// <returns>The bytes of the picture.</returns>
    private static byte[] Draw(LabelStyle style, bool bottom = true)
    {
        using var bitmap = new SKBitmap(Size, Size, SKColorType.Rgba8888, SKAlphaType.Premul);
        using var canvas = new SKCanvas(bitmap);
        using var paint = Paint.NewDisposablePaint();
        canvas.Clear();
        style.Render(canvas, new(Middle, Middle), paint, bottom);
        canvas.Flush();
        return bitmap.Bytes;
    }
}
