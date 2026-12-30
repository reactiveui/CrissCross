// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using System.Windows.Threading;
using CrissCross.Plot.Plottables;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.Plot;
using ReactiveUI.Reactive;
using ReactiveUI.Reactive.Builder;
#else
using CrissCross.WPF.Plot;
using ReactiveUI;
using ReactiveUI.Builder;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Verifies editable settings through the public WPF reactive binding surface.</summary>
public sealed partial class ReactivePlotSeriesSettingsTests
{
    /// <summary>The stable series name.</summary>
    private const string SeriesName = "series";

    /// <summary>The second sample.</summary>
    private const double SecondValue = 2;

    /// <summary>The default marker size.</summary>
    private const double DefaultMarkerSize = 5;
}
