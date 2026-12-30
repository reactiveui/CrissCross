// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>PausedLoggerDropsNewValues</c> and the tests like it compare: before and convert all result.</summary>
/// <param name="Before">The before.</param>
/// <param name="ConvertAllResult">The convert all result.</param>
[System.Diagnostics.DebuggerDisplay("PausedLoggerDropsNewValuesObservation: {ToString(),nq}")]
internal readonly record struct PausedLoggerDropsNewValuesObservation(double[] Before, double[] ConvertAllResult);
