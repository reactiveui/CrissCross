// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>ConstructorsDrawSortedPointsWithoutRepeats</c> and the tests like it compare: auto and manual.</summary>
/// <param name="Auto">The auto.</param>
/// <param name="Manual">The manual.</param>
[System.Diagnostics.DebuggerDisplay("AutoAndManual: {ToString(),nq}")]
internal readonly record struct AutoAndManual(bool Auto, bool Manual);
