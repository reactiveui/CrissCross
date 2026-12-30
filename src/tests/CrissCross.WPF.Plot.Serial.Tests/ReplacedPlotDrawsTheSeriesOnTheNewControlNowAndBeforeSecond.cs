// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>ReplacedPlotDrawsTheSeriesOnTheNewControl</c> and the tests like it compare: now and before.</summary>
/// <param name="Now">The now.</param>
/// <param name="Before">The before.</param>
[System.Diagnostics.DebuggerDisplay("ReplacedPlotDrawsTheSeriesOnTheNewControlNowAndBeforeSecond: {ToString(),nq}")]
internal readonly record struct ReplacedPlotDrawsTheSeriesOnTheNewControlNowAndBeforeSecond(double[] Now, double[] Before);
