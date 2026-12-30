// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>DataLoggerUIPropertyTests</c> and the tests like it compare: name, values, limit and paused.</summary>
/// <param name="Name">The name.</param>
/// <param name="Values">The values.</param>
/// <param name="Limit">The limit.</param>
/// <param name="Paused">The paused.</param>
[System.Diagnostics.DebuggerDisplay("DataLoggerUIPropertyTestsObservation: {ToString(),nq}")]
internal readonly record struct DataLoggerUIPropertyTestsObservation(string? Name, double[] Values, int Limit, bool Paused);
