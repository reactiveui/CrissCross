// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>PlotSettingsConsecutiveClicksTogglesPopup</c> and the tests like it compare: first, second, third and reopened.</summary>
/// <param name="First">The first.</param>
/// <param name="Second">The second.</param>
/// <param name="Third">The third.</param>
/// <param name="Reopened">The reopened.</param>
[System.Diagnostics.DebuggerDisplay("PlotSettingsConsecutiveClicksTogglesPopupObservation: {ToString(),nq}")]
internal readonly record struct PlotSettingsConsecutiveClicksTogglesPopupObservation(bool First, bool Second, bool Third, bool Reopened);
