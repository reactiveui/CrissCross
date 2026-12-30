// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Plottables;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the parts of plot items that drawing and scaling alone do not reach.</summary>
internal static class PlottableMemberCases
{
    /// <summary>The width and height of a picture.</summary>
    internal const int Size = 200;

    /// <summary>The largest coordinate.</summary>
    internal const int Largest = 40;

    /// <summary>The number of values in a small set.</summary>
    internal const int Few = 4;

    /// <summary>The number of halves in one.</summary>
    internal const int Two = 2;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-6;

    /// <summary>The degrees in a quarter turn.</summary>
    internal const int RightAngle = 90;

    /// <summary>How many values each step on the view's height stands for.</summary>
    internal const double Thousands = 1000;

    /// <summary>Makes small positive whole numbers.</summary>
    internal static readonly Gen<int> Number = Gen.Int[1, Largest];

    /// <summary>Makes the usual pair of axes of a plot.</summary>
    /// <param name="plot">The plot.</param>
    /// <returns>The axes.</returns>
    internal static Axes Defaults(Plot plot) => new() { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left };

    /// <summary>Drags a span by its middle.</summary>
    /// <param name="span">The span.</param>
    /// <param name="start">Where the span starts.</param>
    /// <param name="move">How far to drag.</param>
    internal static void Drag(IAxisSpan span, int start, int move)
    {
        AxisSpanUnderMouse under = new() { Span = span, MouseStart = new(start, start), OriginalRange = new(start, start + Few) };
        span.DragTo(under, new(start + move, start + move));
    }

    /// <summary>Draws onto an empty canvas laid out for a plot.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="draw">What to draw.</param>
    /// <returns>Whether anything was drawn.</returns>
    internal static bool Paints(Plot plot, Action<RenderPack> draw)
    {
        using SKBitmap bitmap = new(Size, Size);
        using SKCanvas canvas = new(bitmap);
        PixelRect figure = new(0, Size, Size, 0);
        using var pack = new RenderPack(plot, figure, canvas);
        pack.CalculateLayout();
        draw(pack);
        return bitmap.GetPixelSpan().ContainsAnyExcept((byte)0);
    }

    /// <summary>Counts items.</summary>
    /// <typeparam name="T">The kind of item.</typeparam>
    /// <param name="items">The items.</param>
    /// <returns>The number.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int CountOf<T>(IEnumerable<T> items) => new List<T>(items).Count;

    /// <summary>Checks two numbers are the same.</summary>
    /// <param name="actual">The number found.</param>
    /// <param name="expected">The number wanted.</param>
    /// <returns>Whether they are.</returns>
    internal static bool Near(double actual, double expected) => Math.Abs(actual - expected) < Tolerance;

    /// <summary>A span that lets its drawing of a given area be called.</summary>
    internal sealed class ExposedSpan : HorizontalSpan
    {
        /// <summary>Draws the span over the middle of the data.</summary>
        /// <param name="pack">The render pack.</param>
        internal void Draw(RenderPack pack)
        {
            FillStyle.Color = Colors.Red;
            Render(pack, pack.DataRect);
        }
    }

    /// <summary>An ellipse that counts which of its drawing steps run.</summary>
    internal sealed class ExposedEllipse : Ellipse
    {
        /// <summary>Gets the number of rings drawn.</summary>
        public int Annuli { get; private set; }

        /// <summary>Gets the number of ellipses drawn.</summary>
        public int Ellipses { get; private set; }

        /// <inheritdoc/>
        protected override void RenderAnnulus(RenderPack rp, Paint paint, PixelRect rect)
        {
            Annuli++;
            base.RenderAnnulus(rp, paint, rect);
        }

        /// <inheritdoc/>
        protected override void RenderEllipse(RenderPack rp, Paint paint, PixelRect rect)
        {
            Ellipses++;
            base.RenderEllipse(rp, paint, rect);
        }
    }

    /// <summary>A pie that counts which of its drawing steps run.</summary>
    /// <param name="slices">The slices.</param>
    internal sealed class ExposedPie(IList<PieSlice> slices) : Pie(slices)
    {
        /// <summary>Gets the number of ring slices drawn.</summary>
        public int Donuts { get; private set; }

        /// <summary>Gets the number of whole slices drawn.</summary>
        public int Slices_ { get; private set; }

        /// <inheritdoc/>
        protected override void RenderDonutSlice(RenderPack rp, Paint paint, LineStyle lineStyle, FillStyle fillStyle, float radius, float sliceAngle, float startAngle)
        {
            Donuts++;
            base.RenderDonutSlice(rp, paint, lineStyle, fillStyle, radius, sliceAngle, startAngle);
        }

        /// <inheritdoc/>
        protected override void RenderSlice(RenderPack rp, Paint paint, LineStyle lineStyle, FillStyle fillStyle, float radius, float sliceAngle, float startAngle)
        {
            Slices_++;
            base.RenderSlice(rp, paint, lineStyle, fillStyle, radius, sliceAngle, startAngle);
        }
    }

    /// <summary>A polar axis that counts its background being drawn.</summary>
    internal sealed class ExposedPolar : PolarAxis
    {
        /// <summary>Gets the number of backgrounds drawn.</summary>
        public int Backgrounds { get; private set; }

        /// <inheritdoc/>
        protected override void RenderBackgroundColor(RenderPack rp, Paint paint)
        {
            Backgrounds++;
            base.RenderBackgroundColor(rp, paint);
        }
    }

    /// <summary>A decorator that counts its drawing and disposal.</summary>
    /// <param name="plottable">The item decorated.</param>
    internal sealed class ExposedDecorator(IPlottable plottable) : HittablePlottableDecorator(plottable)
    {
        /// <summary>Gets the number of renders.</summary>
        public int Renders { get; private set; }

        /// <summary>Gets the number of disposals.</summary>
        public int Disposals { get; private set; }

        /// <inheritdoc/>
        public override void Render(RenderPack rp)
        {
            Renders++;
            base.Render(rp);
        }

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            Disposals++;
            base.Dispose(disposing);
        }
    }
}
