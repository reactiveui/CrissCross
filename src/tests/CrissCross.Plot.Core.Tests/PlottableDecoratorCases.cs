// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks wrapped plottables can be found under the mouse and dragged.</summary>
internal static class PlottableDecoratorCases
{
    /// <summary>The side of a drawing.</summary>
    internal const int Size = 200;

    /// <summary>The size of a marker.</summary>
    internal const int MarkerSize = 20;

    /// <summary>A distance that reaches a marker's edge from outside.</summary>
    internal const int Reach = 15;

    /// <summary>The distance of a drag.</summary>
    internal const int Distance = 3;

    /// <summary>A plot scale that is not the usual one.</summary>
    internal const double Scale = 2;

    /// <summary>Backs <see cref="SampleValues"/>.</summary>
    private static readonly double[] _sampleValues = [0, 1];

    /// <summary>Gets values for plottables that need a list.</summary>
    internal static double[] SampleValues => [.. _sampleValues];
}
