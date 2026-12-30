// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>What <c>ReactivePlotBinderPropertyTests</c> and the tests like it compare: axis, xs and ys.</summary>
/// <param name="Axis">The axis.</param>
/// <param name="Xs">The xs.</param>
/// <param name="Ys">The ys.</param>
[System.Diagnostics.DebuggerDisplay("AxisXsAndYs: {ToString(),nq}")]
internal readonly record struct AxisXsAndYs(int Axis, int? Xs, int? Ys);
