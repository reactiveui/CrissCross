// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>
/// What <c>SourcesSwapAndClearReleaseSeries</c> and the tests like it compare: first name, second name, count after swap and count after clear.
/// </summary>
/// <param name="FirstName">The first name.</param>
/// <param name="SecondName">The second name.</param>
/// <param name="CountAfterSwap">The count after swap.</param>
/// <param name="CountAfterClear">The count after clear.</param>
[System.Diagnostics.DebuggerDisplay("SourcesSwapAndClearReleaseSeriesObservation: {ToString(),nq}")]
internal readonly record struct SourcesSwapAndClearReleaseSeriesObservation(string FirstName, string SecondName, int CountAfterSwap, int CountAfterClear);
