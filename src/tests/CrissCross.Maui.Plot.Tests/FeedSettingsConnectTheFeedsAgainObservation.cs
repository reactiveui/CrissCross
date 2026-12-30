// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>FeedSettingsConnectTheFeedsAgain</c> and the tests like it compare: not reference equals result and series label.</summary>
/// <param name="NotReferenceEqualsResult">The not reference equals result.</param>
/// <param name="SeriesLabel">The series label.</param>
[System.Diagnostics.DebuggerDisplay("FeedSettingsConnectTheFeedsAgainObservation: {ToString(),nq}")]
internal readonly record struct FeedSettingsConnectTheFeedsAgainObservation(bool NotReferenceEqualsResult, string SeriesLabel);
