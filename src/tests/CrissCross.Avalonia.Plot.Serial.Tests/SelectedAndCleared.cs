// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>LegendClickTogglesTheSelectedSeries</c> and the tests like it compare: selected and cleared.</summary>
/// <param name="Selected">The selected.</param>
/// <param name="Cleared">The cleared.</param>
[System.Diagnostics.DebuggerDisplay("SelectedAndCleared: {ToString(),nq}")]
internal readonly record struct SelectedAndCleared(bool Selected, bool Cleared);
