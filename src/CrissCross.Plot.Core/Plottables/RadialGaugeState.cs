// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Plottables;

/// <summary>The values of a gauge and their names.</summary>
/// <param name="Levels">The values.</param>
/// <param name="Labels">The names, or nothing.</param>
internal readonly record struct RadialGaugeState(double[] Levels, string[]? Labels);
