// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the small rules the engine shares between members that did the same work.</summary>
internal static class SharedReadRulesCases
{
    /// <summary>The largest generated number of rows or values.</summary>
    internal const int Largest = 8;

    /// <summary>Makes some whole values.</summary>
    internal static readonly Gen<double[]> SampleValues = Gen.Int[-Largest, Largest].Select(static value => (double)value).Array[1, Largest];
}
