// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>A series a user wrote that has no plot item.</summary>
internal sealed class UnplottedSeries : IPlottableUI
{
    /// <inheritdoc/>
    public bool AutoScale { get; set; }

    /// <inheritdoc/>
    public bool ManualScale { get; set; }

    /// <inheritdoc/>
    public int Mode { get; set; }

    /// <inheritdoc/>
    public int NumberPointsPlotted { get; set; }

    /// <inheritdoc/>
    public bool UseFixedNumberOfPoints { get; set; }

    /// <inheritdoc/>
    public ChartObjects ChartSettings { get; set; } = new();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() => ChartSettings.Dispose();
}
