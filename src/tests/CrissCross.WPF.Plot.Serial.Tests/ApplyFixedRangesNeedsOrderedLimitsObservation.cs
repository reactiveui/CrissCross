// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>ApplyFixedRangesNeedsOrderedLimits</c> and the tests like it compare: first min, first max, second min and second max.</summary>
/// <param name="FirstMin">The first min.</param>
/// <param name="FirstMax">The first max.</param>
/// <param name="SecondMin">The second min.</param>
/// <param name="SecondMax">The second max.</param>
[System.Diagnostics.DebuggerDisplay("ApplyFixedRangesNeedsOrderedLimitsObservation: {ToString(),nq}")]
internal readonly record struct ApplyFixedRangesNeedsOrderedLimitsObservation(double FirstMin, double FirstMax, double SecondMin, double SecondMax);
