// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Statistics;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks histograms, density estimates, fitted lines and moving windows against plain models.</summary>
internal static class StatisticsCases
{
    /// <summary>The largest generated count.</summary>
    internal const int Most = 12;

    /// <summary>The fewest values a window or a line takes.</summary>
    internal const int Pair = 2;

    /// <summary>The error allowed where rounding builds up.</summary>
    internal const double Close = 1e-9;

    /// <summary>The number that Scott's rule multiplies the root of pi by.</summary>
    internal const double Scott = 24;

    /// <summary>The power Scott's rule raises by.</summary>
    internal const double Third = 1.0 / 3.0;

    /// <summary>The height of the parabola kernel.</summary>
    internal const double Parabola = 0.75;

    /// <summary>The height of the box kernel.</summary>
    internal const double Box = 0.5;

    /// <summary>A small step, so that rounding shows.</summary>
    internal const double Tenth = 0.1;

    /// <summary>Generates a few different whole numbers.</summary>
    internal static readonly Gen<double[]> SampleValues = Gen.Int[-Most, Most].Select(static value => (double)value).Array[Pair, Most]
        .Where(static values => !Array.TrueForAll(values, value => Math.Abs(value - values[0]) < Close));

    /// <summary>Gets the height of a kernel as it is defined.</summary>
    /// <param name="kernel">The kernel.</param>
    /// <param name="distance">The distance in bandwidths.</param>
    /// <returns>The height.</returns>
    internal static double Height(KdeKernel kernel, double distance)
    {
        var far = Math.Abs(distance);
        return kernel switch
        {
            KdeKernel.Epanechnikov => far <= 1 ? Parabola * (1 - (distance * distance)) : 0,
            KdeKernel.Gaussian => Math.Exp(-distance * distance / Pair) / Math.Sqrt(Pair * Math.PI),
            KdeKernel.Uniform => far <= 1 ? Box : 0,
            _ => Math.Max(0, 1 - far),
        };
    }

    /// <summary>Gets whether an action threw exactly one kind of error.</summary>
    /// <typeparam name="T">The kind of error.</typeparam>
    /// <param name="act">The action.</param>
    /// <returns><see langword="true"/> when it threw that kind.</returns>
    internal static bool Refused<T>(Action act)
        where T : Exception
    {
        try
        {
            act();
            return false;
        }
        catch (Exception error)
        {
            return error.GetType() == typeof(T);
        }
    }
}
