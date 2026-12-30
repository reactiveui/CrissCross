// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>MenuRunsTheChosenAction</c> and the tests like it compare: defaults, separator, header, got plot and after reset.</summary>
/// <param name="Defaults">The defaults.</param>
/// <param name="Separator">The separator.</param>
/// <param name="Header">The header.</param>
/// <param name="GotPlot">The got plot.</param>
/// <param name="AfterReset">The after reset.</param>
[System.Diagnostics.DebuggerDisplay("MenuRunsTheChosenActionObservation: {ToString(),nq}")]
internal readonly record struct MenuRunsTheChosenActionObservation(int Defaults, object? Separator, object? Header, bool GotPlot, int AfterReset);
