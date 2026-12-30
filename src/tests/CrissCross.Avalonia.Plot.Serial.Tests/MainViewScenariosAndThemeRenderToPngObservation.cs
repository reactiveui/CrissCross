// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>
/// What <c>MainViewScenariosAndThemeRenderToPng</c> and the tests like it compare: historic count, study count, theme, restored count, image length, live
/// count, title and right panel visible.
/// </summary>
/// <param name="HistoricCount">The historic count.</param>
/// <param name="StudyCount">The study count.</param>
/// <param name="Theme">The theme.</param>
/// <param name="RestoredCount">The restored count.</param>
/// <param name="ImageLength">The image length.</param>
/// <param name="LiveCount">The live count.</param>
/// <param name="Title">The title.</param>
/// <param name="RightPanelVisible">The right panel visible.</param>
[System.Diagnostics.DebuggerDisplay("MainViewScenariosAndThemeRenderToPngObservation: {ToString(),nq}")]
internal readonly record struct MainViewScenariosAndThemeRenderToPngObservation(
    int HistoricCount,
    int StudyCount,
    bool Theme,
    int RestoredCount,
    long ImageLength,
    int LiveCount,
    string? Title,
    bool RightPanelVisible);
