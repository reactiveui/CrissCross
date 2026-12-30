// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>
/// What <c>ColorConverterInvalidValuesReturnBindingSentinels</c> and the tests like it compare: null value, object value, whitespace value and non color value.
/// </summary>
/// <param name="NullValue">The null value.</param>
/// <param name="ObjectValue">The object value.</param>
/// <param name="WhitespaceValue">The whitespace value.</param>
/// <param name="NonColorValue">The non color value.</param>
[System.Diagnostics.DebuggerDisplay("ColorConverterInvalidValuesReturnBindingSentinelsObservation: {ToString(),nq}")]
internal readonly record struct ColorConverterInvalidValuesReturnBindingSentinelsObservation(
    object NullValue,
    object ObjectValue,
    object WhitespaceValue,
    object NonColorValue);
