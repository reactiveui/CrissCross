// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>BindAreaBaselineUpdatesRenderedFill</c> and the tests like it compare: fill y and fill yvalue.</summary>
/// <param name="FillY">The fill y.</param>
/// <param name="FillYValue">The fill yvalue.</param>
[System.Diagnostics.DebuggerDisplay("FillYAndFillYValue: {ToString(),nq}")]
internal readonly record struct FillYAndFillYValue(bool FillY, double FillYValue);
