// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>DirectLineCanBeEditedObservation</c> and the tests like it compare: item name, color and line width.</summary>
/// <param name="ItemName">The item name.</param>
/// <param name="Color">The color.</param>
/// <param name="LineWidth">The line width.</param>
[System.Diagnostics.DebuggerDisplay("DirectLineCanBeEditedObservationItemNameColorAndLineWidth: {ToString(),nq}")]
internal readonly record struct DirectLineCanBeEditedObservationItemNameColorAndLineWidth(string? ItemName, string? Color, double LineWidth);
