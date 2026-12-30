// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !PLOT_MAUI
#if PLOT_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot;
#elif PLOT_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#elif PLOT_WINUI
namespace CrissCross.WinUI.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>Checks the sample count before the point count.</summary>
public partial class StreamerUI
{
    /// <summary>Rejects a zero sample count, then a negative point count.</summary>
    /// <param name="sampleCount">The sample count.</param>
    /// <param name="plottedPointCount">The number of points the streamer line holds.</param>
    private static void CheckCounts(uint sampleCount, int plottedPointCount)
    {
        ArgumentOutOfRangeExceptionHelper.ThrowIfZero(sampleCount);
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(plottedPointCount);
    }
}
#endif
