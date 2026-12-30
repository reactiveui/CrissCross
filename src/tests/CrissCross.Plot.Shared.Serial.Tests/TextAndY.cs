// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>CrosshairShowsThePositionOnTheChartsAxes</c> and the tests like it compare: text and y.</summary>
/// <param name="Text">The text.</param>
/// <param name="Y">The y.</param>
[System.Diagnostics.DebuggerDisplay("TextAndY: {ToString(),nq}")]
internal readonly record struct TextAndY(string Text, double Y);
