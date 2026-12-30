// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>
/// What <c>PopupEditorsUpdateAndValidateSettings</c> and the tests like it compare: color result, is visible, is paused, use fixed number of points, edited
/// count, retained count, has swatch, button width and button height.
/// </summary>
/// <param name="ColorResult">The color result.</param>
/// <param name="IsVisible">The is visible.</param>
/// <param name="IsPaused">The is paused.</param>
/// <param name="UseFixedNumberOfPoints">The use fixed number of points.</param>
/// <param name="EditedCount">The edited count.</param>
/// <param name="RetainedCount">The retained count.</param>
/// <param name="HasSwatch">The has swatch.</param>
/// <param name="ButtonWidth">The button width.</param>
/// <param name="ButtonHeight">The button height.</param>
[System.Diagnostics.DebuggerDisplay("PopupEditorsUpdateAndValidateSettingsObservation: {ToString(),nq}")]
internal readonly record struct PopupEditorsUpdateAndValidateSettingsObservation(
    bool ColorResult,
    bool IsVisible,
    bool IsPaused,
    bool UseFixedNumberOfPoints,
    int EditedCount,
    int RetainedCount,
    bool HasSwatch,
    double ButtonWidth,
    double ButtonHeight);
