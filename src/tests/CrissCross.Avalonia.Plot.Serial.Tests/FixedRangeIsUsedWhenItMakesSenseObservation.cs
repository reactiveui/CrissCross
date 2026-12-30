// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>FixedRangeIsUsedWhenItMakesSense</c> and the tests like it compare: first, value and has message result.</summary>
/// <param name="First">The first.</param>
/// <param name="Value">The value.</param>
/// <param name="HasMessageResult">The has message result.</param>
[System.Diagnostics.DebuggerDisplay("FixedRangeIsUsedWhenItMakesSenseObservation: {ToString(),nq}")]
internal readonly record struct FixedRangeIsUsedWhenItMakesSenseObservation(
    FixedRangeIsUsedWhenItMakesSenseObservationMinAndMax First,
    FixedRangeIsUsedWhenItMakesSenseObservationMinAndMax Value,
    bool HasMessageResult);
