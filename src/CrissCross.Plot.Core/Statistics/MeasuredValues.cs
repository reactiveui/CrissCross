// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Statistics;

/// <summary>A copy of some values with their lowest and highest.</summary>
/// <param name="Values">The values.</param>
/// <param name="Min">The lowest value.</param>
/// <param name="Max">The highest value.</param>
internal readonly record struct MeasuredValues(double[] Values, double Min, double Max);
