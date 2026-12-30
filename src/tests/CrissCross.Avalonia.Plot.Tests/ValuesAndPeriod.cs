// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>What <c>TechnicalIndicatorsPropertyTests</c> and the tests like it compare: values and period.</summary>
/// <param name="Values">The values.</param>
/// <param name="Period">The period.</param>
[System.Diagnostics.DebuggerDisplay("ValuesAndPeriod: {ToString(),nq}")]
internal readonly record struct ValuesAndPeriod(double[] Values, int Period);
