// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.DataSources;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks data sources, layouts and markers through their contracts, and what can be derived from.</summary>
internal static class SharedRemainingContractCases
{
    /// <summary>The side of a drawing.</summary>
    internal const int Side = 100;

    /// <summary>The largest generated number.</summary>
    internal const int Most = 30;

    /// <summary>The number of halves in a whole.</summary>
    internal const int Half = 2;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-4;

    /// <summary>The longest a background task may take.</summary>
    internal const int TimeoutSeconds = 30;

    /// <summary>A signal source that shows the array it holds.</summary>
    /// <param name="ys">The values.</param>
    internal sealed class ExposedSignal(double[] ys) : SignalSourceGenericArray<double>(ys, 1)
    {
        /// <summary>Checks the source reads the given array itself and not a copy.</summary>
        /// <param name="values">The array.</param>
        /// <returns>Whether it does.</returns>
        internal bool Holds(double[] values) => Ys.Overlaps(values, out var offset) && offset == 0 && Ys.Length == values.Length;
    }

    /// <summary>A drawing that can be released as a finalizer would.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="figure">The area.</param>
    /// <param name="canvas">The canvas.</param>
    internal sealed class ReleasedPack(Plot plot, PixelRect figure, SKCanvas canvas) : RenderPack(plot, figure, canvas)
    {
        /// <summary>Releases as a finalizer would.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void ReleaseUnmanagedOnly() => Dispose(false);
    }

    /// <summary>A background that can be released as a finalizer would.</summary>
    internal sealed class ReleasedBackground : BackgroundStyle
    {
        /// <summary>Releases as a finalizer would.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void ReleaseUnmanagedOnly() => Dispose(false);
    }

    /// <summary>A picture that can be released as a finalizer would.</summary>
    /// <param name="size">The side.</param>
    internal sealed class ReleasedImage(int size) : Image(new SKBitmap(size, size))
    {
        /// <summary>Releases as a finalizer would.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void ReleaseUnmanagedOnly() => Dispose(false);
    }

    /// <summary>A plot that can be released as a finalizer would.</summary>
    internal sealed class ReleasedPlot : Plot
    {
        /// <summary>Releases as a finalizer would.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void ReleaseUnmanagedOnly() => Dispose(false);
    }

    /// <summary>An axis made by deriving from the horizontal axis.</summary>
    internal sealed class DerivedAxis : AxisPanels.XAxisBase
    {
        /// <summary>Gets or sets the tick maker.</summary>
        public override ITickGenerator TickGenerator { get; set; } = new TickGenerators.NumericAutomatic();

        /// <summary>Gets the edge it sits on.</summary>
        public override Edge Edge => Edge.Bottom;
    }

    /// <summary>Something drawn after everything else.</summary>
    internal sealed class LastDrawn : IRenderLast
    {
        /// <summary>Marks the drawing.</summary>
        /// <param name="rp">The drawing.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void RenderLast(RenderPack rp) => rp.Canvas.DrawPoint(0, 0, SKColors.Black);
    }
}
