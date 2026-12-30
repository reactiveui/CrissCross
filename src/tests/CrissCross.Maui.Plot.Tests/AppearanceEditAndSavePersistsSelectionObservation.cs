// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>AppearanceEditAndSavePersistsSelection</c> and the tests like it compare: item name, line width, color, visibility and width.</summary>
/// <param name="ItemName">The item name.</param>
/// <param name="LineWidth">The line width.</param>
/// <param name="Color">The color.</param>
/// <param name="Visibility">The visibility.</param>
/// <param name="Width">The width.</param>
[System.Diagnostics.DebuggerDisplay("AppearanceEditAndSavePersistsSelectionObservation: {ToString(),nq}")]
internal readonly record struct AppearanceEditAndSavePersistsSelectionObservation(
    string ItemName,
    double LineWidth,
    string Color,
    string Visibility,
    double Width);
