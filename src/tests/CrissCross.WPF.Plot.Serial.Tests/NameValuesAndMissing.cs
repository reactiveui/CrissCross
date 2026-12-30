// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>ScatterUIPropertyTests</c> and the tests like it compare: name, values and missing.</summary>
/// <param name="Name">The name.</param>
/// <param name="Values">The values.</param>
/// <param name="Missing">The missing.</param>
[System.Diagnostics.DebuggerDisplay("NameValuesAndMissing: {ToString(),nq}")]
internal readonly record struct NameValuesAndMissing(string? Name, double[] Values, int Missing);
