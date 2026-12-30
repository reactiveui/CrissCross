// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks every limit can be chosen, both for the application and for one operation, and is honoured.</summary>
/// <remarks>The default limits are shared by the whole application, so these tests run on their own.</remarks>
public sealed partial class PlotResourceLimitsPropertyTests
{
    /// <summary>The largest side of a picture.</summary>
    private const int Side = 24;

    /// <summary>Gets whether something is made, and disposes it.</summary>
    /// <param name="make">Makes it.</param>
    /// <returns>Whether it was made.</returns>
    private static bool Draws(Func<IDisposable> make)
    {
        using var made = make();
        return made is not null;
    }

    /// <summary>Gets whether a request is refused as out of range.</summary>
    /// <param name="request">The request.</param>
    /// <returns>Whether it was refused.</returns>
    private static bool Refuses(Func<object> request)
    {
        try
        {
            _ = request();
            return false;
        }
        catch (ArgumentOutOfRangeException)
        {
            return true;
        }
    }
}
