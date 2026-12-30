// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>
/// What <c>BindAllChartTypesRenderAndReset</c> and the tests like it compare: first length, second length, series count and has hosted control.
/// </summary>
/// <param name="FirstLength">The first length.</param>
/// <param name="SecondLength">The second length.</param>
/// <param name="SeriesCount">The series count.</param>
/// <param name="HasHostedControl">The has hosted control.</param>
[System.Diagnostics.DebuggerDisplay("BindAllChartTypesRenderAndResetFirstLengthObservation: {ToString(),nq}")]
internal readonly record struct BindAllChartTypesRenderAndResetFirstLengthObservation(
    int FirstLength,
    int SecondLength,
    int SeriesCount,
    bool HasHostedControl);
