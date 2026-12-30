// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>
/// What <c>MoveSeriesMovesEveryPartOfTheSeries</c> and the tests like it compare: first reference equals result, second reference equals result, third
/// reference equals result and fourth reference equals result.
/// </summary>
/// <param name="FirstReferenceEqualsResult">The first reference equals result.</param>
/// <param name="SecondReferenceEqualsResult">The second reference equals result.</param>
/// <param name="ThirdReferenceEqualsResult">The third reference equals result.</param>
/// <param name="FourthReferenceEqualsResult">The fourth reference equals result.</param>
[System.Diagnostics.DebuggerDisplay("MoveSeriesMovesEveryPartOfTheSeriesObservation: {ToString(),nq}")]
internal readonly record struct MoveSeriesMovesEveryPartOfTheSeriesObservation(
    bool FirstReferenceEqualsResult,
    bool SecondReferenceEqualsResult,
    bool ThirdReferenceEqualsResult,
    bool FourthReferenceEqualsResult);
