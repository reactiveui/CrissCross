// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>What <c>PlotDataTypePropertyTests</c> and the tests like it compare: x and y.</summary>
/// <param name="X">The x.</param>
/// <param name="Y">The y.</param>
[System.Diagnostics.DebuggerDisplay("XAndY: {ToString(),nq}")]
internal readonly record struct XAndY(double X, double Y);
