// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>BatchSettingsAreUsedWhenTheyMakeSense</c> and the tests like it compare: is same, has message result and text.</summary>
/// <param name="IsSame">The is same.</param>
/// <param name="HasMessageResult">The has message result.</param>
/// <param name="Text">The text.</param>
[System.Diagnostics.DebuggerDisplay("BatchSettingsAreUsedWhenTheyMakeSenseObservation: {ToString(),nq}")]
internal readonly record struct BatchSettingsAreUsedWhenTheyMakeSenseObservation(bool IsSame, bool HasMessageResult, string? Text);
