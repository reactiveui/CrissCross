// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>Checks the point count before the sample count.</summary>
public partial class StreamerUI
{
    /// <summary>Rejects a negative point count, then a zero sample count.</summary>
    /// <param name="sampleCount">The sample count.</param>
    /// <param name="plottedPointCount">The number of points the streamer line holds.</param>
    private static void CheckCounts(uint sampleCount, int plottedPointCount)
    {
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(plottedPointCount);
        ArgumentOutOfRangeExceptionHelper.ThrowIfZero(sampleCount);
    }
}
