// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>
/// What <c>RightPanelModelReplacementUpdatesOnlyCurrentModel</c> and the tests like it compare: retained color, color count, visibility, color, initial name,
/// current name, line width and prior name.
/// </summary>
/// <param name="RetainedColor">The retained color.</param>
/// <param name="ColorCount">The color count.</param>
/// <param name="Visibility">The visibility.</param>
/// <param name="Color">The color.</param>
/// <param name="InitialName">The initial name.</param>
/// <param name="CurrentName">The current name.</param>
/// <param name="LineWidth">The line width.</param>
/// <param name="PriorName">The prior name.</param>
[System.Diagnostics.DebuggerDisplay("RightPanelModelReplacementUpdatesOnlyCurrentModelObservation: {ToString(),nq}")]
internal readonly record struct RightPanelModelReplacementUpdatesOnlyCurrentModelObservation(
    string RetainedColor,
    int ColorCount,
    object? Visibility,
    object? Color,
    string? InitialName,
    string CurrentName,
    double LineWidth,
    string PriorName);
