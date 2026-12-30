// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>CreateLinesAddNewLines</c> and the tests like it compare: vertical, horizontal and lines.</summary>
/// <param name="Vertical">The vertical.</param>
/// <param name="Horizontal">The horizontal.</param>
/// <param name="Lines">The lines.</param>
[System.Diagnostics.DebuggerDisplay("VerticalHorizontalAndLines: {ToString(),nq}")]
internal readonly record struct VerticalHorizontalAndLines(bool Vertical, bool Horizontal, int Lines);
