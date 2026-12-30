// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the unusual inputs that plots still have to answer for.</summary>
internal static class EdgeCases
{
    /// <summary>The side of a drawing.</summary>
    internal const int Side = 100;

    /// <summary>The largest generated number.</summary>
    internal const int Most = 30;

    /// <summary>The number of halves in a whole.</summary>
    internal const int Half = 2;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-4;

    /// <summary>A margin that takes half of the view.</summary>
    internal const double TakeHalf = -0.5;

    /// <summary>A negative number that rounds to nothing.</summary>
    internal const double NearZero = -1e-20;

    /// <summary>The hours in half a day.</summary>
    internal const int HalfDay = 12;

    /// <summary>The last hour of a day.</summary>
    internal const int LastHour = 23;
}
