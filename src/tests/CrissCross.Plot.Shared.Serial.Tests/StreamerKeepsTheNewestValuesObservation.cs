// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>
/// What <c>StreamerKeepsTheNewestValues</c> and the tests like it compare: newest, first newest point, value, first auto scale, second auto scale and second
/// newest point.
/// </summary>
/// <param name="Newest">The newest.</param>
/// <param name="FirstNewestPoint">The first newest point.</param>
/// <param name="Value">The value.</param>
/// <param name="FirstAutoScale">The first auto scale.</param>
/// <param name="SecondAutoScale">The second auto scale.</param>
/// <param name="SecondNewestPoint">The second newest point.</param>
[System.Diagnostics.DebuggerDisplay("StreamerKeepsTheNewestValuesObservation: {ToString(),nq}")]
internal readonly record struct StreamerKeepsTheNewestValuesObservation(
    double Newest,
    double FirstNewestPoint,
    string? Value,
    bool FirstAutoScale,
    bool SecondAutoScale,
    double SecondNewestPoint);
