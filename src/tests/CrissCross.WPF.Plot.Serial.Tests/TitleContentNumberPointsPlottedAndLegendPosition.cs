// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>
/// What <c>PropertiesWithoutAViewModelKeepTheirValues</c> and the tests like it compare: title content, number points plotted and legend position.
/// </summary>
/// <param name="TitleContent">The title content.</param>
/// <param name="NumberPointsPlotted">The number points plotted.</param>
/// <param name="LegendPosition">The legend position.</param>
[System.Diagnostics.DebuggerDisplay("TitleContentNumberPointsPlottedAndLegendPosition: {ToString(),nq}")]
internal readonly record struct TitleContentNumberPointsPlottedAndLegendPosition(string TitleContent, int NumberPointsPlotted, LegendPosition LegendPosition);
