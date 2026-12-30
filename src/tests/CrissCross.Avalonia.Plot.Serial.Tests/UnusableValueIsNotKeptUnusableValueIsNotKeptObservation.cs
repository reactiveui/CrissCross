// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>UnusableValueIsNotKept</c> and the tests like it compare: first and value.</summary>
/// <param name="First">The first.</param>
/// <param name="Value">The value.</param>
[System.Diagnostics.DebuggerDisplay("UnusableValueIsNotKeptUnusableValueIsNotKeptObservation: {ToString(),nq}")]
internal readonly record struct UnusableValueIsNotKeptUnusableValueIsNotKeptObservation(
    UnusableValueIsNotKeptUnusableValueIsNotKeptObservationObservation First,
    UnusableValueIsNotKeptUnusableValueIsNotKeptObservationObservation Value);
