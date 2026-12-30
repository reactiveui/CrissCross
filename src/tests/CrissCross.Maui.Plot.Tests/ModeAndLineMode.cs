// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>ChoicesWithNothingChosenKeepTheSetting</c> and the tests like it compare: mode and line mode.</summary>
/// <param name="Mode">The mode.</param>
/// <param name="LineMode">The line mode.</param>
[System.Diagnostics.DebuggerDisplay("ModeAndLineMode: {ToString(),nq}")]
internal readonly record struct ModeAndLineMode(PlotLineMode Mode, PlotLineMode LineMode);
