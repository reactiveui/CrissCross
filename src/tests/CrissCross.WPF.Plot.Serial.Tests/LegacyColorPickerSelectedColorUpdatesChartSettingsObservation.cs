// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>
/// What <c>LegacyColorPickerSelectedColorUpdatesChartSettings</c> and the tests like it compare: initialized color, color, selected color, outer binding
/// preserved and inner binding preserved.
/// </summary>
/// <param name="InitializedColor">The initialized color.</param>
/// <param name="Color">The color.</param>
/// <param name="SelectedColor">The selected color.</param>
/// <param name="OuterBindingPreserved">The outer binding preserved.</param>
/// <param name="InnerBindingPreserved">The inner binding preserved.</param>
[System.Diagnostics.DebuggerDisplay("LegacyColorPickerSelectedColorUpdatesChartSettingsObservation: {ToString(),nq}")]
internal readonly record struct LegacyColorPickerSelectedColorUpdatesChartSettingsObservation(
    Color InitializedColor,
    string Color,
    Color SelectedColor,
    bool OuterBindingPreserved,
    bool InnerBindingPreserved);
