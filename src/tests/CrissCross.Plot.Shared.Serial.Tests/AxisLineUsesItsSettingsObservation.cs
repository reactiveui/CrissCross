// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>AxisLineUsesItsSettings</c> and the tests like it compare: position, label text, pattern, moved, moving pattern and item name.</summary>
/// <param name="Position">The position.</param>
/// <param name="LabelText">The label text.</param>
/// <param name="Pattern">The pattern.</param>
/// <param name="Moved">The moved.</param>
/// <param name="MovingPattern">The moving pattern.</param>
/// <param name="ItemName">The item name.</param>
[System.Diagnostics.DebuggerDisplay("AxisLineUsesItsSettingsObservation: {ToString(),nq}")]
internal readonly record struct AxisLineUsesItsSettingsObservation(
    double Position,
    string LabelText,
    string Pattern,
    double Moved,
    string MovingPattern,
    string? ItemName);
