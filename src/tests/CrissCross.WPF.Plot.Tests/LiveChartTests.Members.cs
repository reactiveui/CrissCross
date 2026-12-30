// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Data;
using System.Windows.Threading;
using CrissCross.Plot;
using CrissCross.Plot.Shared.Tests;
#if REACTIVELIST_REACTIVE
using ReactiveUI.Reactive;
using ReactiveUI.Reactive.Builder;
#else
using ReactiveUI;
using ReactiveUI.Builder;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the live chart control.</summary>
public sealed partial class LiveChartTests
{
    /// <summary>The name of a line.</summary>
    private const string LineName = "Speed";

    /// <summary>Gets the X axis kinds that sources declare, and whether the chart then needs a date and time axis.</summary>
    /// <returns>One case for each way the kinds can turn out.</returns>
    public static IEnumerable<Func<AxisKindsKindsAndIsDate>> AxisKinds() =>
    [
        static () => new AxisKindsKindsAndIsDate([], false),
        static () => new AxisKindsKindsAndIsDate([null], false),
        static () => new AxisKindsKindsAndIsDate([PlotXAxisKind.Numeric], false),
        static () => new AxisKindsKindsAndIsDate([PlotXAxisKind.OADate], true),
        static () => new AxisKindsKindsAndIsDate([PlotXAxisKind.Ticks], true),
        static () => new AxisKindsKindsAndIsDate([PlotXAxisKind.OADate, PlotXAxisKind.OADate], true),
        static () => new AxisKindsKindsAndIsDate([PlotXAxisKind.OADate, PlotXAxisKind.Ticks], false),
        static () => new AxisKindsKindsAndIsDate([PlotXAxisKind.Ticks, PlotXAxisKind.Numeric], false),
    ];
}
