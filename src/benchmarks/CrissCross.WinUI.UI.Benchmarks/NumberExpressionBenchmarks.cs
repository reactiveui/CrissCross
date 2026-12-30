// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using BenchmarkDotNet.Attributes;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Benchmarks;

/// <summary>Measures working out the sum that a number box holds.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("NumberExpressionBenchmarks")]
public class NumberExpressionBenchmarks
{
    /// <summary>Works out a sum with brackets.</summary>
    /// <returns>The result.</returns>
    [Benchmark]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public double? Evaluate() => NumberExpression.Evaluate("(12.5 + 3) * 4 / (7 - 2) + 100", CultureInfo.InvariantCulture);
}
