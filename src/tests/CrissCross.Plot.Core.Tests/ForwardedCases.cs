// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;
using CrissCross.Plot.AxisPanels.Experimental;
using CrissCross.Plot.Plottables;
using CrissCross.Plot.Plottables.Interactive;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>
/// Checks the members that are shortcuts to a style read and write that style, on every type that has them, including
/// the classes users derive from.
/// </summary>
internal static class ForwardedCases
{
    /// <summary>The largest generated size.</summary>
    internal const int Largest = 100;

    /// <summary>Makes the values written through the shortcuts.</summary>
    internal static readonly Gen<Values> SampleValues = Gen.Select(
        Gen.Int[1, Largest],
        Gen.UInt,
        Gen.String[Gen.Char['a', 'z'], 1, Largest],
        Gen.Bool,
        static (number, color, text, flag) => new Values(number, Color.FromARGB(color), text, flag));

    /// <summary>Gets the only legend item.</summary>
    /// <param name="items">The legend items.</param>
    /// <returns>The first item.</returns>
    internal static LegendItem Only(IEnumerable<LegendItem> items)
    {
        List<LegendItem> list = [.. items];
        return list[0];
    }

    /// <summary>Makes one of every item with a label.</summary>
    /// <returns>The items.</returns>
    internal static IHasLabel[] Labelled() =>
    [
        new PlainLabel(),
        new PlainPanelAxis(),
        new PlainHorizontal(),
        new PlainVertical(),
        new BottomAxis(),
        new TopAxis(),
        new LeftAxis(),
        new RightAxis(),
        new DateTimeXAxis(),
        new LeftAxisWithSubtitle(),
        new MirroredXAxis(new BottomAxis(), Edge.Top),
        new MirroredYAxis(new LeftAxis(), Edge.Right),
        new PlainLine(),
        new VerticalLine(),
        new HorizontalLine(),
        new InteractiveVerticalLine(),
        new Annotation(),
        new Benchmark(),
        new Callout(),
        new Text(),
        new Tooltip(),
        new LegendItem(),
        new PieSlice(),
        new RadarSeries(),
    ];

    /// <summary>Checks each label shortcut writes to the label style and reads it back.</summary>
    /// <param name="item">The item with a label.</param>
    /// <param name="v">The values to write.</param>
    /// <returns><see langword="true"/> when every shortcut follows the style.</returns>
    internal static bool LabelFollows(IHasLabel item, Values v)
    {
        bool[] outcomes = [PlacingFollows(item, v), FontFollows(item, v), BoxFollows(item, v)];
        return !outcomes.AsSpan().Contains(false);
    }

    /// <summary>Checks the shortcuts that place a label.</summary>
    /// <param name="item">The item with a label.</param>
    /// <param name="v">The values to write.</param>
    /// <returns><see langword="true"/> when every shortcut follows the style.</returns>
    internal static bool PlacingFollows(IHasLabel item, Values v)
    {
        var style = item.LabelStyle;
        item.LabelOffsetX = v.Number;
        item.LabelOffsetY = v.Number;
        item.LabelRotation = v.Number;
        item.LabelPixelPadding = new(v.Number);
        var padded = Exactly.Same(style.PixelPadding.Top, v.Number) && Exactly.Same(item.LabelPixelPadding.Left, v.Number);
        item.LabelPadding = v.Number + 1;
        item.LabelAlignment = Alignment.UpperRight;

        bool[] outcomes =
        [
            padded,
            Exactly.Same(item.LabelOffsetX, style.OffsetX),
            Exactly.Same(style.OffsetX, v.Number),
            Exactly.Same(item.LabelOffsetY, style.OffsetY),
            Exactly.Same(style.OffsetY, v.Number),
            Exactly.Same(item.LabelRotation, style.Rotation),
            Exactly.Same(style.Rotation, v.Number),
            Exactly.Same(item.LabelPadding, v.Number + 1),
            Exactly.Same(style.PixelPadding.Bottom, v.Number + 1),
            item.LabelLastRenderPixelRect.Equals(style.LastRenderPixelRect),
            item.LabelAlignment == style.Alignment,
            style.Alignment == Alignment.UpperRight,
        ];
        return !outcomes.AsSpan().Contains(false);
    }

    /// <summary>Checks the shortcuts for the text and its font.</summary>
    /// <param name="item">The item with a label.</param>
    /// <param name="v">The values to write.</param>
    /// <returns><see langword="true"/> when every shortcut follows the style.</returns>
    internal static bool FontFollows(IHasLabel item, Values v)
    {
        var style = item.LabelStyle;
        item.LabelText = v.Text;
        item.LabelFontName = v.Text;
        item.LabelFontSize = v.Number;
        item.LabelLineSpacing = v.Number;
        item.LabelItalic = v.Flag;
        item.LabelBold = v.Flag;
        item.LabelUnderline = v.Flag;
        item.LabelUnderlineWidth = v.Number;
        item.LabelUnderlineOffset = v.Number;
        item.LabelFontColor = v.Color;

        bool[] outcomes =
        [
            item.LabelText == v.Text,
            style.Text == v.Text,
            item.LabelFontName == v.Text,
            style.FontName == v.Text,
            Exactly.Same(item.LabelFontSize, style.FontSize),
            Exactly.Same(style.FontSize, v.Number),
            item.LabelLineSpacing.Equals(style.LineSpacing),
            style.LineSpacing is not null,
            item.LabelItalic == v.Flag,
            style.Italic == v.Flag,
            item.LabelBold == v.Flag,
            style.Bold == v.Flag,
            item.LabelUnderline == v.Flag,
            style.Underline == v.Flag,
            Exactly.Same(item.LabelUnderlineWidth, style.UnderlineWidth),
            Exactly.Same(style.UnderlineWidth, v.Number),
            Exactly.Same(item.LabelUnderlineOffset, style.UnderlineOffset),
            Exactly.Same(style.UnderlineOffset, v.Number),
            item.LabelFontColor == v.Color,
            style.ForeColor == v.Color,
        ];
        return !outcomes.AsSpan().Contains(false);
    }

    /// <summary>Checks the shortcuts for the box around a label and its shadow.</summary>
    /// <param name="item">The item with a label.</param>
    /// <param name="v">The values to write.</param>
    /// <returns><see langword="true"/> when every shortcut follows the style.</returns>
    internal static bool BoxFollows(IHasLabel item, Values v)
    {
        var style = item.LabelStyle;
        item.LabelBackgroundColor = v.Color;
        item.LabelBorderRadius = v.Number;
        var rounded = Exactly.Same(item.LabelBorderRadius, style.BorderRadius) && Exactly.Same(style.BorderRadius, v.Number);
        item.LabelBorderRadiusX = v.Number;
        item.LabelBorderRadiusY = v.Number;
        item.LabelBorderWidth = v.Number;
        item.LabelBorderColor = v.Color;
        item.LabelShadowColor = v.Color;
        item.LabelShadowOffset = new(v.Number, v.Number);

        bool[] outcomes =
        [
            rounded,
            item.LabelBackgroundColor == v.Color,
            style.BackgroundColor == v.Color,
            Exactly.Same(item.LabelBorderRadiusX, style.BorderRadiusX),
            Exactly.Same(style.BorderRadiusX, v.Number),
            Exactly.Same(item.LabelBorderRadiusY, style.BorderRadiusY),
            Exactly.Same(style.BorderRadiusY, v.Number),
            Exactly.Same(item.LabelBorderWidth, style.BorderWidth),
            Exactly.Same(style.BorderWidth, v.Number),
            item.LabelBorderColor == v.Color,
            style.BorderColor == v.Color,
            item.LabelShadowColor == v.Color,
            style.ShadowColor == v.Color,
            item.LabelShadowOffset.Equals(style.ShadowOffset),
            Exactly.Same(style.ShadowOffset.X, v.Number),
        ];
        return !outcomes.AsSpan().Contains(false);
    }

    /// <summary>Checks each line shortcut writes to the line style and reads it back.</summary>
    /// <param name="item">The item with a line.</param>
    /// <param name="v">The values to write.</param>
    /// <returns><see langword="true"/> when every shortcut follows the style.</returns>
    internal static bool LineFollows(IHasLine item, Values v)
    {
        item.LineWidth = v.Number;
        item.LinePattern = LinePattern.Dashed;
        item.LineColor = v.Color;

        return Exactly.Same(item.LineStyle.Width, v.Number) && Exactly.Same(item.LineWidth, v.Number)
            && item.LineStyle.Pattern == LinePattern.Dashed && item.LinePattern == LinePattern.Dashed
            && item.LineStyle.Color == v.Color && item.LineColor == v.Color;
    }

    /// <summary>Checks two axes turn positions into pixels and back the same way.</summary>
    /// <param name="derived">The derived axis.</param>
    /// <param name="standard">The standard axis of the same direction.</param>
    /// <param name="area">The data area.</param>
    /// <param name="v">The values.</param>
    /// <returns><see langword="true"/> when they agree.</returns>
    internal static bool SamePlaces(IAxis derived, IAxis standard, PixelRect area, Values v) =>
        Exactly.Same(derived.GetPixel(v.Number, area), standard.GetPixel(v.Number, area))
        && Exactly.Same(derived.GetCoordinate(v.Number, area), standard.GetCoordinate(v.Number, area))
        && Exactly.Same(derived.GetPixelDistance(v.Number, area), standard.GetPixelDistance(v.Number, area))
        && Exactly.Same(derived.GetCoordinateDistance(v.Number, area), standard.GetCoordinateDistance(v.Number, area));

    /// <summary>Checks an axis takes fixed ticks and a color, and draws them.</summary>
    /// <param name="axis">The axis.</param>
    /// <param name="v">The values.</param>
    /// <returns><see langword="true"/> when both are taken.</returns>
    internal static bool SetsTicks(IStandardAxis axis, Values v)
    {
        using var paint = Paint.NewDisposablePaint();
        if (axis is PlainHorizontal across)
        {
            across.Color(v.Color);
            across.SetTicks([v.Number], [v.Text]);
        }
        else
        {
            var up = (PlainVertical)axis;
            up.Color(v.Color);
            up.SetTicks([v.Number], [v.Text]);
        }

        axis.RegenerateTicks(new(Largest), paint);
        var size = axis.Measure(paint);

        bool[] outcomes =
        [
            axis.LabelFontColor == v.Color,
            axis.TickGenerator.Ticks[0].Label == v.Text,
            size > 0,
            axis.GetPanelRect(new(0, Largest, Largest, 0), size, 0, paint).HasArea,
            axis.ToString()!.Contains(' ', StringComparison.Ordinal),
        ];
        return !outcomes.AsSpan().Contains(false);
    }

    /// <summary>The values written through the shortcuts.</summary>
    /// <param name="Number">A size.</param>
    /// <param name="Color">A color.</param>
    /// <param name="Text">Some text.</param>
    /// <param name="Flag">A setting.</param>
    internal readonly record struct Values(int Number, Color Color, string Text, bool Flag);

    /// <summary>A label a user might add.</summary>
    internal sealed class PlainLabel : LabelStyleProperties
    {
        /// <inheritdoc/>
        public override LabelStyle LabelStyle { get; set; } = new();
    }

    /// <summary>A panel axis a user might add.</summary>
    internal sealed class PlainPanelAxis : AxisBase
    {
        /// <inheritdoc/>
        public override Edge Edge => Edge.Left;
    }

    /// <summary>A horizontal axis a user might add.</summary>
    internal sealed class PlainHorizontal : XAxisBase
    {
        /// <inheritdoc/>
        public override Edge Edge => Edge.Bottom;
    }

    /// <summary>A vertical axis a user might add.</summary>
    internal sealed class PlainVertical : YAxisBase
    {
        /// <inheritdoc/>
        public override Edge Edge => Edge.Left;
    }

    /// <summary>A line a user might add.</summary>
    internal sealed class PlainLine : AxisLine
    {
        /// <inheritdoc/>
        public override bool IsUnderMouse(CoordinateRect rect) => false;

        /// <inheritdoc/>
        public override AxisLimits GetAxisLimits() => AxisLimits.NoLimits;

        /// <inheritdoc/>
        public override void Render(RenderPack rp)
        {
        }

        /// <inheritdoc/>
        public override void RenderLast(RenderPack rp)
        {
        }
    }

    /// <summary>A span a user might add.</summary>
    internal sealed class PlainSpan : AxisSpan
    {
        /// <inheritdoc/>
        public override AxisLimits GetAxisLimits() => AxisLimits.NoLimits;

        /// <inheritdoc/>
        public override void Render(RenderPack rp)
        {
        }

        /// <inheritdoc/>
        public override AxisSpanUnderMouse? UnderMouse(CoordinateRect rect) => null;

        /// <inheritdoc/>
        public override void DragTo(AxisSpanUnderMouse start, Coordinates mouseNow)
        {
        }

        /// <summary>Draws a span's rectangle with the drawing a derived span is given.</summary>
        /// <param name="rp">The render.</param>
        /// <param name="rect">The rectangle.</param>
        /// <returns><see langword="true"/> once drawn.</returns>
        internal static bool Draws(RenderPack rp, PixelRect rect)
        {
            new PlainSpan().Render(rp, rect);
            return true;
        }
    }

    /// <summary>A panel a user might add.</summary>
    internal sealed class PlainPanel : Panels.PanelBase
    {
        /// <inheritdoc/>
        public override float Measure(Paint paint) => MinimumSize;

        /// <inheritdoc/>
        public override void Render(RenderPack rp, float size, float offset)
        {
        }
    }

    /// <summary>A pie a user might add.</summary>
    internal sealed class PlainPie : PieBase
    {
        /// <inheritdoc/>
        public override AxisLimits GetAxisLimits() => AxisLimits.NoLimits;

        /// <inheritdoc/>
        public override void Render(RenderPack rp)
        {
        }
    }
}
