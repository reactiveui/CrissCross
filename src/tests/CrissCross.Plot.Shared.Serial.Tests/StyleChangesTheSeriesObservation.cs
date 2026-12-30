// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>StyleChangesTheSeries</c> and the tests like it compare: is visible, line width, line color and marker size.</summary>
/// <param name="IsVisible">The is visible.</param>
/// <param name="LineWidth">The line width.</param>
/// <param name="LineColor">The line color.</param>
/// <param name="MarkerSize">The marker size.</param>
[System.Diagnostics.DebuggerDisplay("StyleChangesTheSeriesObservation: {ToString(),nq}")]
internal readonly record struct StyleChangesTheSeriesObservation(bool IsVisible, float LineWidth, Color LineColor, float MarkerSize);
