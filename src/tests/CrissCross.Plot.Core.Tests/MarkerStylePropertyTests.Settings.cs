// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Plottables;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.SettingExpect;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>MarkerStyle</c>.</summary>
public sealed partial class MarkerStylePropertyTests
{
    /// <summary>The largest position, width and value.</summary>
    private const int Maximum = 20;

    /// <summary>Halves a width.</summary>
    private const double Half = 0.5;

    /// <summary>The largest rounding error allowed in pixels.</summary>
    private const float PixelTolerance = 0.01F;

    /// <summary>Makes a position, a width, and the part of the width that is used.</summary>
    private static readonly Gen<Drawn<int, double, double, HorizontalAlignment>> _layouts =
        Gen.Select(Gen.Int[-Maximum, Maximum], Gen.Double[0.05, Maximum], Gen.Double[0.05, 1], Gen.Enum<HorizontalAlignment>(), Drawn.Of);

    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<MarkerStyle>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks the markers stay in their space, and follow the symbol when it is moved, resized and aligned again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Markers_FollowTheSymbol() =>
        await Assert.That(static () => Gen.Select(_layouts, _layouts, Gen.Double[0, Maximum].Array[1, Maximum], Drawn.Of).Sample(static input =>
        {
            var (before, after, values) = input;
            using var plot = new Plot();
            var symbol = plot.Add.Population(values);
            var recorder = new MarkerRecorder();
            symbol.Marker.MarkerStyle.CustomRenderer = recorder;
            foreach (var layout in new[] { before, after })
            {
                symbol.X = layout.First;
                symbol.Width = layout.Second;
                symbol.MarkerWidthFraction = layout.Third;
                symbol.MarkerAlignment = layout.Fourth;
                recorder.Centers.Clear();
                plot.Axes.AutoScale();
                plot.DrawLayout();
                var space = GetSpace(layout.First, layout.Second, layout.Fourth);
                var reach = space.Span * layout.Third * Half;
                var left = plot.GetPixel(new(space.Center - reach, 0)).X;
                var right = plot.GetPixel(new(space.Center + reach, 0)).X;

                // A plot draws again when its limits change, so only the last drawing uses the final layout.
                var centers = recorder.Centers[^values.Length..];
                if (recorder.Centers.Count % values.Length != 0 || !centers.TrueForAll(center => center.X >= left - PixelTolerance && center.X <= right + PixelTolerance))
                {
                    return false;
                }
            }

            return true;
        })).ThrowsNothing();

    /// <summary>Sets every setting of <c>MarkerStyle</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(MarkerStyle o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "MarkerStyle.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "MarkerStyle.Shape", Member<MarkerShape>(values), x => o.Shape = x, () => o.Shape);
        Expect(problems, "MarkerStyle.Size", AsSingle(values), x => o.Size = x, () => o.Size);
        Expect(problems, "MarkerStyle.MarkerColor", Tint(values), x => o.MarkerColor = x, () => o.MarkerColor);
        Expect(problems, "MarkerStyle.LineWidth", AsSingle(values), x => o.LineWidth = x, () => o.LineWidth);
        Reach(problems, "MarkerStyle.LineWidth", AsSingle(values), () => o.LineStyle.Width);
        Expect(problems, "MarkerStyle.LinePattern", Pattern(values), x => o.LinePattern = x, () => o.LinePattern);
        Reach(problems, "MarkerStyle.LinePattern", Pattern(values), () => o.LineStyle.Pattern);
        Expect(problems, "MarkerStyle.LineColor", Tint(values), x => o.LineColor = x, () => o.LineColor);
        Reach(problems, "MarkerStyle.LineColor", Tint(values), () => o.LineStyle.Color);
        Expect(problems, "MarkerStyle.FillColor", Tint(values), x => o.FillColor = x, () => o.FillColor);
        Reach(problems, "MarkerStyle.FillColor", Tint(values), () => o.FillStyle.Color);
        Expect(problems, "MarkerStyle.FillHatchColor", Tint(values), x => o.FillHatchColor = x, () => o.FillHatchColor);
        Reach(problems, "MarkerStyle.FillHatchColor", Tint(values), () => o.FillStyle.HatchColor);
        Expect(problems, "MarkerStyle.FillHatch", (IHatch)Hatch(values), x => o.FillHatch = x, () => o.FillHatch);
        Expect(problems, "MarkerStyle.OutlineWidth", AsSingle(values), x => o.OutlineWidth = x, () => o.OutlineWidth);
        Expect(problems, "MarkerStyle.OutlinePattern", Pattern(values), x => o.OutlinePattern = x, () => o.OutlinePattern);
        Expect(problems, "MarkerStyle.OutlineColor", Tint(values), x => o.OutlineColor = x, () => o.OutlineColor);
    }

    /// <summary>Gets the space for one side of a symbol.</summary>
    /// <param name="x">The center of the symbol.</param>
    /// <param name="width">The width of the symbol.</param>
    /// <param name="alignment">The side.</param>
    /// <returns>The space.</returns>
    private static CoordinateRange GetSpace(double x, double width, HorizontalAlignment alignment) => new(
        alignment is HorizontalAlignment.Right ? x : x - (width * Half),
        alignment is HorizontalAlignment.Left ? x : x + (width * Half));

    /// <summary>Records where markers are drawn.</summary>
    private sealed class MarkerRecorder : IMarker
    {
        /// <summary>Gets the center of each marker.</summary>
        internal List<Pixel> Centers { get; } = [];

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Render(SKCanvas canvas, Paint paint, Pixel center, float size, MarkerStyle markerStyle) => Centers.Add(center);
    }
}
