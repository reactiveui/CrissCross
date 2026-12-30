// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>PausedScatterKeepsItsPointsAndLimits</c> and the tests like it compare: paused, is same view and resumed.</summary>
/// <param name="Paused">The paused.</param>
/// <param name="IsSameView">The is same view.</param>
/// <param name="Resumed">The resumed.</param>
[System.Diagnostics.DebuggerDisplay("PausedIsSameViewAndResumed: {ToString(),nq}")]
internal readonly record struct PausedIsSameViewAndResumed(int Paused, bool IsSameView, int Resumed);
