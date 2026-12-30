// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>
/// What <c>OneWayBindingsSurviveChanges</c> and the tests like it compare: nsamples, frequency, first number points plotted and second number points plotted.
/// </summary>
/// <param name="NSamples">The nsamples.</param>
/// <param name="Frequency">The frequency.</param>
/// <param name="FirstNumberPointsPlotted">The first number points plotted.</param>
/// <param name="SecondNumberPointsPlotted">The second number points plotted.</param>
[System.Diagnostics.DebuggerDisplay("OneWayBindingsSurviveChangesObservation: {ToString(),nq}")]
internal readonly record struct OneWayBindingsSurviveChangesObservation(
    int NSamples,
    int Frequency,
    int FirstNumberPointsPlotted,
    int SecondNumberPointsPlotted);
