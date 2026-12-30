// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>FixedRangeNeedsAnAxis</c> and the tests like it compare: shown and has message result.</summary>
/// <param name="Shown">The shown.</param>
/// <param name="HasMessageResult">The has message result.</param>
[System.Diagnostics.DebuggerDisplay("FixedRangeNeedsAnAxisObservation: {ToString(),nq}")]
internal readonly record struct FixedRangeNeedsAnAxisObservation(bool Shown, bool HasMessageResult);
