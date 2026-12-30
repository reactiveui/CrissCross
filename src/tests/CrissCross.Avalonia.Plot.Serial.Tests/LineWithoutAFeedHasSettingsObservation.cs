// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>LineWithoutAFeedHasSettings</c> and the tests like it compare: item name, line width, is checked, can pause and has pointer.</summary>
/// <param name="ItemName">The item name.</param>
/// <param name="LineWidth">The line width.</param>
/// <param name="IsChecked">The is checked.</param>
/// <param name="CanPause">The can pause.</param>
/// <param name="HasPointer">The has pointer.</param>
[System.Diagnostics.DebuggerDisplay("LineWithoutAFeedHasSettingsObservation: {ToString(),nq}")]
internal readonly record struct LineWithoutAFeedHasSettingsObservation(string? ItemName, double LineWidth, bool IsChecked, bool CanPause, bool HasPointer);
