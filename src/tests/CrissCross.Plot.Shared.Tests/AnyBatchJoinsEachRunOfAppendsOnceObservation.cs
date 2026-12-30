// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>AnyBatchJoinsEachRunOfAppendsOnce</c> and the tests like it compare: x, sequence, max points and kind.</summary>
/// <param name="X">The x.</param>
/// <param name="Sequence">The sequence.</param>
/// <param name="MaxPoints">The max points.</param>
/// <param name="Kind">The kind.</param>
[System.Diagnostics.DebuggerDisplay("AnyBatchJoinsEachRunOfAppendsOnceObservation: {ToString(),nq}")]
internal readonly record struct AnyBatchJoinsEachRunOfAppendsOnceObservation(double[] X, long Sequence, int? MaxPoints, ReactivePlotUpdateKind Kind);
