// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>PointerValuesAreSwitchedForSignals</c> and the tests like it compare: signal shown and line shown.</summary>
/// <param name="SignalShown">The signal shown.</param>
/// <param name="LineShown">The line shown.</param>
[System.Diagnostics.DebuggerDisplay("PointerValuesAreSwitchedForSignalsObservation: {ToString(),nq}")]
internal readonly record struct PointerValuesAreSwitchedForSignalsObservation(
    bool SignalShown,
    PointerValuesAreSwitchedForSignalsObservationObservation LineShown);
