// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>SelectionOfAChoiceTheEditorDoesNotYetHaveSettles</c> and the tests like it compare: line color and shown.</summary>
/// <param name="LineColor">The line color.</param>
/// <param name="Shown">The shown.</param>
[System.Diagnostics.DebuggerDisplay("LineColorAndShown: {ToString(),nq}")]
internal readonly record struct LineColorAndShown(string? LineColor, string? Shown);
