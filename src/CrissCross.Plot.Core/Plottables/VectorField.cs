// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Buffers;
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Plottables;

/// <summary>Renders a field of rooted vectors as arrows.</summary>
/// <param name="source">The vector field data source.</param>
[System.Diagnostics.DebuggerDisplay("VectorField: {IsVisible}")]
public class VectorField(IVectorFieldSource source) : IPlottable, IHasArrow, IHasLegendText, ISingleLegendItem
{
    /// <summary>The vectors of each color, or <see langword="null"/> before a color map is used.</summary>
    private VectorGroups? _groups;

    /// <summary>Gets or sets whether this vector field is visible.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets the axes used to position and render this vector field.</summary>
    public IAxes Axes { get; set; } = new Axes();

    /// <summary>Gets or sets the text displayed for this vector field in the legend.</summary>
    public string LegendText { get; set; } = string.Empty;

    /// <summary>Gets or sets the style applied to vector arrows.</summary>
    public ArrowStyle ArrowStyle { get; set; } = new() { LineWidth = Constants.DefaultArrowLineWidth, LineColor = Colors.Black };

    /// <summary>Gets or sets the arrow outline color.</summary>
    public Color ArrowLineColor { get => ArrowStyle.LineStyle.Color; set => ArrowStyle.LineStyle.Color = value; }

    /// <summary>Gets or sets the arrow outline width.</summary>
    public float ArrowLineWidth { get => ArrowStyle.LineStyle.Width; set => ArrowStyle.LineStyle.Width = value; }

    /// <summary>Gets or sets the arrow fill color.</summary>
    public Color ArrowFillColor { get => ArrowStyle.FillStyle.Color; set => ArrowStyle.FillStyle.Color = value; }

    /// <summary>Gets or sets the minimum arrow length in pixels.</summary>
    public float ArrowMinimumLength { get => ArrowStyle.MinimumLength; set => ArrowStyle.MinimumLength = value; }

    /// <summary>Gets or sets the maximum arrow length in pixels.</summary>
    public float ArrowMaximumLength { get => ArrowStyle.MaximumLength; set => ArrowStyle.MaximumLength = value; }

    /// <summary>Gets or sets the arrow offset.</summary>
    public float ArrowOffset { get => ArrowStyle.Offset; set => ArrowStyle.Offset = value; }

    /// <summary>Gets or sets the arrow anchor position.</summary>
    public ArrowAnchor ArrowAnchor { get => ArrowStyle.Anchor; set => ArrowStyle.Anchor = value; }

    /// <summary>Gets or sets the arrow width.</summary>
    public float ArrowWidth { get => ArrowStyle.ArrowWidth; set => ArrowStyle.ArrowWidth = value; }

    /// <summary>Gets or sets the arrowhead axis length.</summary>
    public float ArrowheadAxisLength { get => ArrowStyle.ArrowheadAxisLength; set => ArrowStyle.ArrowheadAxisLength = value; }

    /// <summary>Gets or sets the arrowhead length.</summary>
    public float ArrowheadLength { get => ArrowStyle.ArrowheadLength; set => ArrowStyle.ArrowheadLength = value; }

    /// <summary>Gets or sets the arrowhead width.</summary>
    public float ArrowheadWidth { get => ArrowStyle.ArrowheadWidth; set => ArrowStyle.ArrowheadWidth = value; }

    /// <summary>Gets or sets the colormap used to color arrows by magnitude.</summary>
    public IColormap? Colormap { get; set; }

    /// <summary>Gets the legend item for this vector field.</summary>
    public IEnumerable<LegendItem> LegendItems => [new LegendItem { LabelText = LegendText, ArrowStyle = ArrowStyle }];

    /// <summary>Gets or sets the maximum arrow length in pixels.</summary>
    public float MaximumArrowLength { get; set; } = Constants.DefaultMaximumArrowLength;

    /// <summary>Gets the source of the vector data.</summary>
    private IVectorFieldSource Source { get; } = source;

    /// <summary>Gets the axis limits occupied by this vector field.</summary>
    /// <returns>The axis limits of the vector source.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetAxisLimits() => Source.GetLimits();

    /// <summary>Renders this vector field.</summary>
    /// <param name="rp">The render context.</param>
    public virtual void Render(RenderPack rp)
    {
        if (!IsVisible)
        {
            return;
        }

        var rooted = Source.GetRootedVectors();
        var count = rooted.Count;
        if (count == 0)
        {
            return;
        }

        // The second half of the buffer is for the vectors in order of color.
        var buffer = ArrayPool<RootedPixelVector>.Shared.Rent(count + count);
        try
        {
            var vectors = buffer.AsSpan(0, count);
            PlaceVectors(rooted, vectors);
            Helpers.ScaleVectors(vectors, Helpers.GetMagnitudeRange(vectors), MaximumArrowLength);
            ArrowStyle.LineStyle.ApplyToPaint(rp.Paint);
            rp.Paint.SKPaintStyle = SKPaintStyle.StrokeAndFill;

            if (Colormap is { } colormap)
            {
                RenderColoredVectors(rp, vectors, colormap, buffer.AsSpan(count, count));
            }
            else
            {
                Helpers.RenderVectors(rp.Paint, rp.Canvas, vectors, ArrowStyle);
            }
        }
        finally
        {
            ArrayPool<RootedPixelVector>.Shared.Return(buffer);
        }
    }

    /// <summary>Converts source vectors to pixel-space vectors, pointing the way that the axes run.</summary>
    /// <param name="rooted">The source vectors.</param>
    /// <param name="vectors">Receives a vector for each of them.</param>
    private void PlaceVectors(IReadOnlyList<RootedCoordinateVector> rooted, Span<RootedPixelVector> vectors)
    {
        System.Numerics.Vector2 direction = new(Axes.XAxis.Min > Axes.XAxis.Max ? -1 : 1, Axes.YAxis.Min > Axes.YAxis.Max ? 1 : -1);
        for (var i = 0; i < vectors.Length; i++)
        {
            var vector = rooted[i];
            vectors[i] = new(Axes.GetPixel(vector.Point), vector.Vector * direction);
        }
    }

    /// <summary>Renders vectors grouped by their colormap color while preserving input order.</summary>
    /// <param name="rp">The render context.</param>
    /// <param name="vectors">The scaled vectors to render.</param>
    /// <param name="colormap">The colormap used to choose each vector color.</param>
    /// <param name="arranged">A buffer as long as the vectors.</param>
    private void RenderColoredVectors(RenderPack rp, ReadOnlySpan<RootedPixelVector> vectors, IColormap colormap, Span<RootedPixelVector> arranged)
    {
        _groups ??= new([], []);
        VectorGroups.Arrange(_groups, vectors, new(0, MaximumArrowLength), colormap, arranged);

        var originalColor = ArrowStyle.LineColor;
        try
        {
            foreach (var group in _groups.Groups)
            {
                ArrowStyle.LineColor = group.Color;
                Helpers.RenderVectors(rp.Paint, rp.Canvas, arranged.Slice(group.Start, group.Count), ArrowStyle);
            }
        }
        finally
        {
            ArrowStyle.LineColor = originalColor;
        }
    }

    /// <summary>Contains constants used by vector field plots.</summary>
    internal static class Constants
    {
        /// <summary>The default width of an arrow line.</summary>
        internal const float DefaultArrowLineWidth = 2;

        /// <summary>The default maximum arrow length in pixels.</summary>
        internal const float DefaultMaximumArrowLength = 25;

        /// <summary>The tolerance for detecting equal vector magnitude bounds.</summary>
        internal const double MagnitudeTolerance = 1e-10;
    }

    /// <summary>Contains static calculations and rendering helpers for vector fields.</summary>
    private static class Helpers
    {
        /// <summary>Gets the magnitude range of the source vectors.</summary>
        /// <param name="vectors">The vectors to measure.</param>
        /// <returns>The range used to normalize vector magnitudes.</returns>
        internal static Range GetMagnitudeRange(ReadOnlySpan<RootedPixelVector> vectors)
        {
            var minimumMagnitudeSquared = double.PositiveInfinity;
            var maximumMagnitudeSquared = double.NegativeInfinity;
            foreach (var vector in vectors)
            {
                minimumMagnitudeSquared = Math.Min(minimumMagnitudeSquared, vector.MagnitudeSquared);
                maximumMagnitudeSquared = Math.Max(maximumMagnitudeSquared, vector.MagnitudeSquared);
            }

            var minimumMagnitude = Math.Sqrt(minimumMagnitudeSquared);
            var maximumMagnitude = Math.Sqrt(maximumMagnitudeSquared);
            if (Math.Abs(minimumMagnitude - maximumMagnitude) <= Constants.MagnitudeTolerance)
            {
                return maximumMagnitude <= Constants.MagnitudeTolerance
                    ? new(0, Constants.MagnitudeTolerance)
                    : new(0, maximumMagnitude);
            }

            return new(minimumMagnitude, maximumMagnitude);
        }

        /// <summary>Scales vector lengths to between 0 and the longest arrow. A vector without a length points right.</summary>
        /// <param name="vectors">The vectors to scale.</param>
        /// <param name="magnitudeRange">The original magnitude range.</param>
        /// <param name="maximumLength">The maximum rendered arrow length.</param>
        internal static void ScaleVectors(Span<RootedPixelVector> vectors, Range magnitudeRange, float maximumLength)
        {
            for (int i = 0; i < vectors.Length; i++)
            {
                var vector = vectors[i];
                double magnitude = vector.Magnitude;
                var newMagnitude = magnitudeRange.Normalize(magnitude) * maximumLength;
                vectors[i] = vector with
                {
                    Vector = magnitude > 0
                        ? new((float)(vector.Vector.X / magnitude * newMagnitude), (float)(vector.Vector.Y / magnitude * newMagnitude))
                        : new((float)newMagnitude, 0),
                };
            }
        }

        /// <summary>Renders a collection of arrow vectors using the provided style.</summary>
        /// <param name="paint">The paint used for drawing.</param>
        /// <param name="canvas">The canvas to draw on.</param>
        /// <param name="vectors">The vectors to render.</param>
        /// <param name="arrowStyle">The arrow appearance.</param>
        internal static void RenderVectors(Paint paint, SKCanvas canvas, ReadOnlySpan<RootedPixelVector> vectors, ArrowStyle arrowStyle)
        {
            using var path = PathStrategies.Arrows.CreatePath(vectors, arrowStyle, float.PositiveInfinity);
            Drawing.DrawArrow(canvas, paint, path, arrowStyle);
        }
    }
}
