// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>RemoveFromPlotControlWithoutDataSeriesRemovesOnlyItsCursorItems</c> and the tests like it compare: found, before, after and line.</summary>
/// <param name="Found">The found.</param>
/// <param name="Before">The before.</param>
/// <param name="After">The after.</param>
/// <param name="Line">The line.</param>
[System.Diagnostics.DebuggerDisplay("RemoveFromPlotControlWithoutDataSeriesRemovesOnlyItsCursorItemsObservation: {ToString(),nq}")]
internal readonly record struct RemoveFromPlotControlWithoutDataSeriesRemovesOnlyItsCursorItemsObservation(IPlottable? Found, int Before, int After, bool Line);
