// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks a data logger against the list of points it was given, and the ways it moves the view.</summary>
internal static class DataLoggerCases
{
    /// <summary>The most values added each way.</summary>
    internal const int Maximum = 12;

    /// <summary>The largest value.</summary>
    internal const int Largest = 50;

    /// <summary>The width and height of a picture, and of the view in pixels.</summary>
    internal const int Size = 200;

    /// <summary>Makes a few values.</summary>
    internal static readonly Gen<int[]> SampleValues = Gen.Int[-Largest, Largest].Array[1, Maximum];
}
