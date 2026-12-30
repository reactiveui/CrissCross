// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks brackets and the triangular axis.</summary>
internal static class BracketAndTriangleCases
{
    /// <summary>The largest number tried.</summary>
    internal const int Maximum = 10;

    /// <summary>The number of parts in one.</summary>
    internal const int Parts = 20;

    /// <summary>The width and height of each drawing.</summary>
    internal const int Size = 300;

    /// <summary>Half of a length.</summary>
    internal const double Half = 0.5;

    /// <summary>The square of twice the height of an even triangle with sides of one.</summary>
    internal const double Three = 3;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-9;
}
