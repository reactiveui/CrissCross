// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Tests of <see cref="LiveChart"/> that reach each case of its choices on purpose.</summary>
public sealed partial class LiveChartTests
{
    /// <summary>Gets the X axis kinds that sources declare, and whether the chart then needs a date and time axis.</summary>
    /// <returns>One case for each way the kinds can turn out.</returns>
    public static IEnumerable<Func<KindsAndIsDate>> AxisKinds() =>
    [
        static () => new KindsAndIsDate([], false),
        static () => new KindsAndIsDate([null], false),
        static () => new KindsAndIsDate([PlotXAxisKind.Numeric], false),
        static () => new KindsAndIsDate([PlotXAxisKind.OADate], true),
        static () => new KindsAndIsDate([PlotXAxisKind.Ticks], true),
        static () => new KindsAndIsDate([PlotXAxisKind.OADate, PlotXAxisKind.OADate], true),
        static () => new KindsAndIsDate([PlotXAxisKind.OADate, PlotXAxisKind.Ticks], false),
        static () => new KindsAndIsDate([PlotXAxisKind.Ticks, PlotXAxisKind.Numeric], false),
    ];
}
