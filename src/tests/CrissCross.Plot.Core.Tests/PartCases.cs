// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the parts a plot is put together from.</summary>
internal static class PartCases
{
    /// <summary>The side of a drawing.</summary>
    internal const int Side = 100;

    /// <summary>The largest generated number.</summary>
    internal const int Most = 40;

    /// <summary>The number of halves in a whole.</summary>
    internal const int Half = 2;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-4;

    /// <summary>Makes two positions.</summary>
    internal static readonly Gen<Drawn<int, int>> Numbers = Gen.Select(Gen.Int[1, Most], Gen.Int[1, Most], Drawn.Of);

    /// <summary>Gets whether two numbers are the same.</summary>
    /// <param name="actual">The number found.</param>
    /// <param name="expected">The number wanted.</param>
    /// <returns>Whether they agree.</returns>
    internal static bool Near(double actual, double expected) => Math.Abs(actual - expected) < Tolerance;

    /// <summary>A lock that only remembers whether it is held.</summary>
    internal sealed class CountingLocks : IMultiThreadedPlotControl
    {
        /// <summary>One while the lock is held.</summary>
        private int _held;

        /// <summary>Takes the lock.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Lock() => Interlocked.Exchange(ref _held, 1);

        /// <summary>Releases the lock.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void UnLock() => Interlocked.Exchange(ref _held, 0);

        /// <summary>Takes the lock when it is free.</summary>
        /// <returns>Whether it was taken.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryLock() => Interlocked.CompareExchange(ref _held, 1, 0) == 0;

        /// <summary>Does nothing further.</summary>
        public void IsLocked()
        {
        }

        /// <summary>Does nothing further.</summary>
        public void IsEntered()
        {
        }
    }

    /// <summary>A graphics card plot that only records what it is told.</summary>
    /// <param name="control">The control it belongs to.</param>
    /// <param name="calls">Where to record.</param>
    internal sealed class RecordingGraphics(IPlotControl control, List<string> calls) : IPlottableGL
    {
        /// <summary>Gets the control.</summary>
        public IPlotControl PlotControl => control;

        /// <summary>Gets or sets a value indicating whether it is drawn.</summary>
        public bool IsVisible { get; set; } = true;

        /// <summary>Gets or sets its axes.</summary>
        public IAxes Axes { get; set; } = new Axes();

        /// <summary>Gets no legend entries.</summary>
        public IEnumerable<LegendItem> LegendItems => [];

        /// <summary>Gets no limits.</summary>
        /// <returns>The limits.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public AxisLimits GetAxisLimits() => AxisLimits.NoLimits;

        /// <summary>Records drawing.</summary>
        /// <param name="rp">The drawing.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Render(RenderPack rp) => calls.Add(nameof(Render));

        /// <summary>Records finishing.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void GLFinish() => calls.Add(nameof(GLFinish));

        /// <summary>Records storing.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void StoreGLState() => calls.Add(nameof(StoreGLState));

        /// <summary>Records restoring.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void RestoreGLState() => calls.Add(nameof(RestoreGLState));
    }
}
