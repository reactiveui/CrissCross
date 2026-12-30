// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>
/// What <c>ReactiveColorPickerSelectedColorUpdatesSeriesAndPersists</c> and the tests like it compare: selected, standard selected, updated setting, updated
/// plot color, reopened, following data, square state binding preserved, hue binding preserved, saturation binding preserved, value binding preserved, alpha
/// binding preserved, nested state binding preserved and selected color binding preserved.
/// </summary>
/// <param name="Selected">The selected.</param>
/// <param name="StandardSelected">The standard selected.</param>
/// <param name="UpdatedSetting">The updated setting.</param>
/// <param name="UpdatedPlotColor">The updated plot color.</param>
/// <param name="Reopened">The reopened.</param>
/// <param name="FollowingData">The following data.</param>
/// <param name="SquareStateBindingPreserved">The square state binding preserved.</param>
/// <param name="HueBindingPreserved">The hue binding preserved.</param>
/// <param name="SaturationBindingPreserved">The saturation binding preserved.</param>
/// <param name="ValueBindingPreserved">The value binding preserved.</param>
/// <param name="AlphaBindingPreserved">The alpha binding preserved.</param>
/// <param name="NestedStateBindingPreserved">The nested state binding preserved.</param>
/// <param name="SelectedColorBindingPreserved">The selected color binding preserved.</param>
[System.Diagnostics.DebuggerDisplay("ReactiveColorPickerSelectedColorUpdatesSeriesAndPersistsObservation: {ToString(),nq}")]
internal readonly record struct ReactiveColorPickerSelectedColorUpdatesSeriesAndPersistsObservation(
    System.Windows.Media.Color Selected,
    System.Windows.Media.Color StandardSelected,
    string UpdatedSetting,
    CrissCross.Plot.Color UpdatedPlotColor,
    System.Windows.Media.Color Reopened,
    CrissCross.Plot.Color FollowingData,
    bool SquareStateBindingPreserved,
    bool HueBindingPreserved,
    bool SaturationBindingPreserved,
    bool ValueBindingPreserved,
    bool AlphaBindingPreserved,
    bool NestedStateBindingPreserved,
    bool SelectedColorBindingPreserved);
