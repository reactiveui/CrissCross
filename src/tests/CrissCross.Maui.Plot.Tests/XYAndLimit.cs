// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>SendsPoints</c> and the tests like it compare: x, y and limit.</summary>
/// <param name="X">The x.</param>
/// <param name="Y">The y.</param>
/// <param name="Limit">The limit.</param>
[System.Diagnostics.DebuggerDisplay("XYAndLimit: {ToString(),nq}")]
internal readonly record struct XYAndLimit(double[]? X, double[]? Y, int? Limit);
