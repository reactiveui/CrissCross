// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>PointerValuesSurviveAFailingListener</c> and the tests like it compare: first, has more and failure.</summary>
/// <param name="First">The first.</param>
/// <param name="HasMore">The has more.</param>
/// <param name="Failure">The failure.</param>
[System.Diagnostics.DebuggerDisplay("FirstHasMoreAndFailure: {ToString(),nq}")]
internal readonly record struct FirstHasMoreAndFailure(int First, bool HasMore, string? Failure);
