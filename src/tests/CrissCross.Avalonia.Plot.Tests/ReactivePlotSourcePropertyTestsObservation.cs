// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>What <c>ReactivePlotSourcePropertyTests</c> and the tests like it compare: name, values, other, axis and max.</summary>
/// <param name="Name">The name.</param>
/// <param name="Values">The values.</param>
/// <param name="Other">The other.</param>
/// <param name="Axis">The axis.</param>
/// <param name="Max">The max.</param>
[System.Diagnostics.DebuggerDisplay("ReactivePlotSourcePropertyTestsObservation: {ToString(),nq}")]
internal readonly record struct ReactivePlotSourcePropertyTestsObservation(string? Name, double[] Values, double[] Other, int Axis, int Max);
