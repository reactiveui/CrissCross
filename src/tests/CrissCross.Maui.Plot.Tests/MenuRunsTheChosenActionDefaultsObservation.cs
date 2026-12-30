// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>
/// What <c>MenuRunsTheChosenAction</c> and the tests like it compare: defaults, is empty menu shown, has separator, text, got plot and after reset.
/// </summary>
/// <param name="Defaults">The defaults.</param>
/// <param name="IsEmptyMenuShown">The is empty menu shown.</param>
/// <param name="HasSeparator">The has separator.</param>
/// <param name="Text">The text.</param>
/// <param name="GotPlot">The got plot.</param>
/// <param name="AfterReset">The after reset.</param>
[System.Diagnostics.DebuggerDisplay("MenuRunsTheChosenActionDefaultsObservation: {ToString(),nq}")]
internal readonly record struct MenuRunsTheChosenActionDefaultsObservation(
    int Defaults,
    bool IsEmptyMenuShown,
    bool HasSeparator,
    string Text,
    bool GotPlot,
    int AfterReset);
