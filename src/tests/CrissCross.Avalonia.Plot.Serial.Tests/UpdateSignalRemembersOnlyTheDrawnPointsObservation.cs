// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>UpdateSignalRemembersOnlyTheDrawnPoints</c> and the tests like it compare: trimmed and count matches.</summary>
/// <param name="Trimmed">The trimmed.</param>
/// <param name="CountMatches">The count matches.</param>
[System.Diagnostics.DebuggerDisplay("UpdateSignalRemembersOnlyTheDrawnPointsObservation: {ToString(),nq}")]
internal readonly record struct UpdateSignalRemembersOnlyTheDrawnPointsObservation(int Trimmed, bool CountMatches);
