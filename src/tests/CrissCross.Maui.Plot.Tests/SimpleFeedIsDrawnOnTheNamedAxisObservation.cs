// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>SimpleFeedIsDrawnOnTheNamedAxis</c> and the tests like it compare: first count, second count, text and value.</summary>
/// <param name="FirstCount">The first count.</param>
/// <param name="SecondCount">The second count.</param>
/// <param name="Text">The text.</param>
/// <param name="Value">The value.</param>
[System.Diagnostics.DebuggerDisplay("SimpleFeedIsDrawnOnTheNamedAxisObservation: {ToString(),nq}")]
internal readonly record struct SimpleFeedIsDrawnOnTheNamedAxisObservation(
    int FirstCount,
    int SecondCount,
    string Text,
    SimpleFeedIsDrawnOnTheNamedAxisObservationValueAndLegendWidth Value);
