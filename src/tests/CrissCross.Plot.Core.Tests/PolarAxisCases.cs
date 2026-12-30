// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks a polar axis against the circle and spoke arithmetic it is made of.</summary>
internal static class PolarAxisCases
{
    /// <summary>The most circles or spokes.</summary>
    internal const int Maximum = 12;

    /// <summary>The largest radius, in tenths.</summary>
    internal const int LargestRadius = 500;

    /// <summary>The number of tenths in one.</summary>
    internal const double Tenths = 10;

    /// <summary>A full turn in degrees.</summary>
    internal const int FullTurn = 360;

    /// <summary>The width and height of a picture.</summary>
    internal const int Size = 240;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-9;
}
