// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>
/// What <c>ContinuousAutoscaleEmptyLoggerRetainsLimitsThenScalesLiveData</c> and the tests like it compare: empty min, empty max, empty yfinite, live min, live
/// max and live finite.
/// </summary>
/// <param name="EmptyMin">The empty min.</param>
/// <param name="EmptyMax">The empty max.</param>
/// <param name="EmptyYFinite">The empty yfinite.</param>
/// <param name="LiveMin">The live min.</param>
/// <param name="LiveMax">The live max.</param>
/// <param name="LiveFinite">The live finite.</param>
[System.Diagnostics.DebuggerDisplay("ContinuousAutoscaleEmptyLoggerRetainsLimitsThenScalesLiveDataObservation: {ToString(),nq}")]
internal readonly record struct ContinuousAutoscaleEmptyLoggerRetainsLimitsThenScalesLiveDataObservation(
    double EmptyMin,
    double EmptyMax,
    bool EmptyYFinite,
    double LiveMin,
    double LiveMax,
    bool LiveFinite);
