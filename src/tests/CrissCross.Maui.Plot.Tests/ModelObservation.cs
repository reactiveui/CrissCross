// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>Model</c> and the tests like it compare: kind, x, y and max.</summary>
/// <param name="Kind">The kind.</param>
/// <param name="X">The x.</param>
/// <param name="Y">The y.</param>
/// <param name="Max">The max.</param>
[System.Diagnostics.DebuggerDisplay("ModelObservation: {ToString(),nq}")]
internal readonly record struct ModelObservation(ReactivePlotUpdateKind Kind, double[] X, double[] Y, int? Max);
