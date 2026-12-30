// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the less travelled paths through fonts, drawing, layout and plottables.</summary>
internal static partial class SharedBranchContractCases
{
    /// <summary>A character from the private use area, which no ordinary font draws.</summary>
    internal const int Unprinted = 0x10FFFD;

    /// <summary>The first preferred font of a made up list.</summary>
    internal const string First = "first";

    /// <summary>The second preferred font of a made up list.</summary>
    internal const string Second = "second";

    /// <summary>A span of days long enough to outgrow every time unit.</summary>
    internal const double Centuries = 100_000;

    /// <summary>A span of days shorter than any time unit.</summary>
    internal const double Instant = 1e-12;

    /// <summary>A quarter.</summary>
    internal const double Quarter = 0.25;

    /// <summary>The spokes of a polar chart.</summary>
    internal const int Spokes = 2;

    /// <summary>Gives minor ticks one at a time, without saying how many there will be.</summary>
    internal sealed class LazyMinorTicks : IMinorTickGenerator
    {
        /// <summary>Gets one minor tick halfway between each pair of major ticks.</summary>
        /// <param name="majorTicks">The major ticks.</param>
        /// <param name="visibleRange">The view.</param>
        /// <returns>The minor ticks.</returns>
        public IEnumerable<double> GetMinorTicks(double[] majorTicks, CoordinateRange visibleRange)
        {
            for (int i = 1; i < majorTicks.Length; i++)
            {
                yield return (majorTicks[i - 1] + majorTicks[i]) / Spokes;
            }
        }
    }

    /// <summary>A step before drawing that counts its runs.</summary>
    internal sealed class CountingAction : IMultiplotPreRenderAction
    {
        /// <summary>Gets the runs.</summary>
        public int Runs { get; private set; }

        /// <summary>Counts a run.</summary>
        public void Invoke() => Runs++;
    }

    /// <summary>A panel that is on no edge of the plot.</summary>
    /// <param name="size">The size of the panel.</param>
    internal sealed class EdgelessPanel(int size) : IPanel
    {
        /// <summary>Gets or sets a value indicating whether the panel shows.</summary>
        public bool IsVisible { get; set; } = true;

        /// <summary>Gets or sets a value indicating whether the panel shows its bounds.</summary>
        public bool ShowDebugInformation { get; set; }

        /// <summary>Gets or sets the smallest size.</summary>
        public float MinimumSize { get; set; }

        /// <summary>Gets or sets the largest size.</summary>
        public float MaximumSize { get; set; } = float.MaxValue;

        /// <summary>Gets an edge that is none of the four.</summary>
        public Edge Edge => (Edge)int.MaxValue;

        /// <summary>Measures the panel.</summary>
        /// <param name="paint">The paint.</param>
        /// <returns>The size.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public float Measure(Paint paint) => size;

        /// <summary>Gets an empty rectangle.</summary>
        /// <param name="dataRect">The data area.</param>
        /// <param name="size">The size.</param>
        /// <param name="offset">The offset.</param>
        /// <param name="paint">The paint.</param>
        /// <returns>The rectangle.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public PixelRect GetPanelRect(PixelRect dataRect, float size, float offset, Paint paint) => PixelRect.Zero;

        /// <summary>Draws nothing.</summary>
        /// <param name="rp">The drawing.</param>
        /// <param name="size">The size.</param>
        /// <param name="offset">The offset.</param>
        public void Render(RenderPack rp, float size, float offset)
        {
        }
    }
}
