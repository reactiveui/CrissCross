// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>What <c>ReactivePlotSourcePropertyTests</c> and the tests like it compare: kind, values and max.</summary>
/// <param name="Kind">The kind.</param>
/// <param name="Values">The values.</param>
/// <param name="Max">The max.</param>
[System.Diagnostics.DebuggerDisplay("KindValuesAndMax: {ToString(),nq}")]
internal readonly record struct KindValuesAndMax(ReactivePlotUpdateKind Kind, double[] Values, int? Max);
