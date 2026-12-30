// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using CrissCross.Plot.Plottables;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.Plot;
#else
using CrissCross.Avalonia.Plot;
#endif

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Verifies editable settings through the public Avalonia reactive binding surface.</summary>
public sealed partial class ReactivePlotSeriesSettingsTests
{
    /// <summary>The stable series name.</summary>
    private const string SeriesName = "series";

    /// <summary>The second sample.</summary>
    private const double SecondValue = 2;

    /// <summary>The default marker size.</summary>
    private const double DefaultMarkerSize = 5;
}
