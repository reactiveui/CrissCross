// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks every kind of scatter and signal source against the data it was given.</summary>
internal static class DataSourceMemberCases
{
    /// <summary>The number of points.</summary>
    internal const int Count = 9;

    /// <summary>The largest value.</summary>
    internal const int Highest = 50;

    /// <summary>The side of the picture drawn.</summary>
    internal const int Side = 200;

    /// <summary>The time between samples.</summary>
    internal const double Period = 2;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-9;

    /// <summary>Makes heights.</summary>
    internal static readonly Gen<int[]> Heights = Gen.Int[-Highest, Highest].Array[Count];

    /// <summary>Backs <see cref="Across"/>.</summary>
    private static readonly double[] _across = [0, Count];

    /// <summary>Backs <see cref="Up"/>.</summary>
    private static readonly double[] _up = [-Highest, Highest];

    /// <summary>Gets positions that span the vectors across.</summary>
    internal static double[] Across => [.. _across];

    /// <summary>Gets positions that span the vectors up.</summary>
    internal static double[] Up => [.. _up];
}
