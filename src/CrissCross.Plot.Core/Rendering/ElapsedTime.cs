// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Rendering;

/// <summary>Measures time from a timestamp, so that no stopwatch object is needed.</summary>
internal static class ElapsedTime
{
    /// <summary>Gets the time since a timestamp.</summary>
    /// <param name="started">The <see cref="Stopwatch.GetTimestamp"/> at the start.</param>
    /// <returns>The time.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static TimeSpan Since(long started) => Of(Stopwatch.GetTimestamp() - started, Stopwatch.Frequency);

    /// <summary>Gets the length of a number of clock steps.</summary>
    /// <param name="steps">The number of steps.</param>
    /// <param name="stepsPerSecond">The number of steps in a second.</param>
    /// <returns>The time.</returns>
    internal static TimeSpan Of(long steps, long stepsPerSecond) => new((long)(steps * ((double)TimeSpan.TicksPerSecond / stepsPerSecond)));
}
