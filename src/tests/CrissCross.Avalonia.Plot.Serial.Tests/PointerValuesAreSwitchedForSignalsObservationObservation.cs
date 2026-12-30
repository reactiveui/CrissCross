// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>PointerValuesAreSwitchedForSignalsObservation</c> and the tests like it compare: first holds and second holds.</summary>
/// <param name="FirstHolds">The first holds.</param>
/// <param name="SecondHolds">The second holds.</param>
[System.Diagnostics.DebuggerDisplay("PointerValuesAreSwitchedForSignalsObservationObservation: {ToString(),nq}")]
internal readonly record struct PointerValuesAreSwitchedForSignalsObservationObservation(bool FirstHolds, bool SecondHolds);
