// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>ShowAxisKeepsTheOtherAxesAsTheyWere</c> and the tests like it compare: shown and axis.</summary>
/// <param name="Shown">The shown.</param>
/// <param name="Axis">The axis.</param>
[System.Diagnostics.DebuggerDisplay("ShownAndAxis: {ToString(),nq}")]
internal readonly record struct ShownAndAxis(bool[] Shown, int Axis);
