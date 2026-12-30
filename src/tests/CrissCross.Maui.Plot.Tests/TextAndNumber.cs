// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>ChartInputValidationPropertyTests</c> and the tests like it compare: text and number.</summary>
/// <param name="Text">The text.</param>
/// <param name="Number">The number.</param>
[System.Diagnostics.DebuggerDisplay("TextAndNumber: {ToString(),nq}")]
internal readonly record struct TextAndNumber(string Text, int? Number);
