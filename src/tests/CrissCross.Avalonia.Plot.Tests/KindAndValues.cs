// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>What <c>ReactivePlotBinderPropertyTests</c> and the tests like it compare: kind and values.</summary>
/// <param name="Kind">The kind.</param>
/// <param name="Values">The values.</param>
[System.Diagnostics.DebuggerDisplay("KindAndValues: {ToString(),nq}")]
internal readonly record struct KindAndValues(ReactivePlotUpdateKind Kind, double[] Values);
