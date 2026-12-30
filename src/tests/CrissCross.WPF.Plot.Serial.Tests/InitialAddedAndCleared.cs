// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>ActionsAddCrosshairAndClearAnnotationsUpdatePlot</c> and the tests like it compare: initial, added and cleared.</summary>
/// <param name="Initial">The initial.</param>
/// <param name="Added">The added.</param>
/// <param name="Cleared">The cleared.</param>
[System.Diagnostics.DebuggerDisplay("InitialAddedAndCleared: {ToString(),nq}")]
internal readonly record struct InitialAddedAndCleared(int Initial, int Added, int Cleared);
