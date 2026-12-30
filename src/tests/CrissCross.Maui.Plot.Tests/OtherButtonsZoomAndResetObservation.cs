// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>OtherButtonsZoomAndReset</c> and the tests like it compare: start, zoomed in, zoomed out, dragged and reset.</summary>
/// <param name="Start">The start.</param>
/// <param name="ZoomedIn">The zoomed in.</param>
/// <param name="ZoomedOut">The zoomed out.</param>
/// <param name="Dragged">The dragged.</param>
/// <param name="Reset">The reset.</param>
[System.Diagnostics.DebuggerDisplay("OtherButtonsZoomAndResetObservation: {ToString(),nq}")]
internal readonly record struct OtherButtonsZoomAndResetObservation(double Start, double ZoomedIn, double ZoomedOut, double Dragged, double Reset);
