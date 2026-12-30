// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_MAUI
namespace CrissCross.Maui.Plot.Tests;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>What <c>ShowSettingsThenSavingChangesNothing</c> and the tests like it compare: item name, color, line width and visibility.</summary>
/// <param name="ItemName">The item name.</param>
/// <param name="Color">The color.</param>
/// <param name="LineWidth">The line width.</param>
/// <param name="Visibility">The visibility.</param>
[System.Diagnostics.DebuggerDisplay("ShowSettingsThenSavingChangesNothingObservation: {ToString(),nq}")]
internal readonly record struct ShowSettingsThenSavingChangesNothingObservation(string? ItemName, string? Color, double LineWidth, string? Visibility);
