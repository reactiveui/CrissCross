// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Plottables;

/// <summary>The values that a radial gauge runs over.</summary>
/// <param name="Minimum">The value at the start.</param>
/// <param name="Range">The distance to the value at the end.</param>
internal readonly record struct GaugeScale(double Minimum, double Range);
