// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_MAUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#elif PLOT_MAUI
namespace CrissCross.Maui.Plot;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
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

/// <summary>Binding options for reactive chart updates.</summary>
[System.Diagnostics.DebuggerDisplay("ReactivePlotBindingOptions: {SourceScheduler}")]
public sealed record ReactivePlotBindingOptions
{
    /// <summary>Gets or sets the options used by every binding that is given none, including the bindings a chart makes
    /// for itself. Set it before the charts are created, for example
    /// <c>Default = Default with { MaxSeriesCount = 4096 }</c>.</summary>
    /// <exception cref="ArgumentNullException">The value is <see langword="null"/>.</exception>
    public static ReactivePlotBindingOptions Default
    {
        get => field;
        set
        {
            ArgumentExceptionHelper.ThrowIfNull(value);
            field = value;
        }
    } = new();

    /// <summary>Gets the scheduler used to subscribe to source streams when specified.</summary>
    public IScheduler? SourceScheduler { get; init; }

    /// <summary>Gets the scheduler used to marshal adapter mutations.</summary>
    public IScheduler? UiScheduler { get; init; }

    /// <summary>Gets the optional time window used to coalesce high-frequency updates.</summary>
    public TimeSpan? BatchWindow { get; init; }

    /// <summary>Gets the maximum number of updates combined into a single adapter mutation. A full batch is sent
    /// at once, even before <see cref="BatchWindow"/> ends. The default, one, sets no size limit on a timed batch.</summary>
    public int MaxBatchSize { get; init; } = 1;

    /// <summary>Gets the optional maximum number of visible points retained per series.</summary>
    public int? MaxVisiblePoints { get; init; }

    /// <summary>Gets the number of configured Y axes that updates may target.</summary>
    public int MaxAxisCount { get; init; } = 16;

    /// <summary>Gets the most series that one binding draws. The default is 1024. An update that names a further series
    /// is rejected as <see cref="ErrorMode"/> says, so a source cannot add series without end.</summary>
    public int MaxSeriesCount { get; init; } = 1024;

    /// <summary>Gets the most errors kept for later subscribers. The default is 100. Zero or less keeps none.</summary>
    public int MaximumRetainedErrors { get; init; } = 100;

    /// <summary>Gets the most points a data logger series keeps, whatever its source asks for. The default is
    /// 100,000,000. Less than 1 counts as 1. Data loggers read it from <see cref="Default"/> unless they set their own.</summary>
    public int MaximumLoggedPoints { get; init; } = 100_000_000;

    /// <summary>Gets the overflow strategy used when maximum visible points is exceeded.</summary>
    public ReactivePlotOverflowStrategy OverflowStrategy { get; init; } = ReactivePlotOverflowStrategy.DropOldest;

    /// <summary>Gets the error mode used for source and validation failures.</summary>
    public ReactivePlotErrorMode ErrorMode { get; init; } = ReactivePlotErrorMode.SurfaceAndStopSeries;

    /// <summary>Gets the batch window in milliseconds, or zero when there is none.</summary>
    internal double BatchWindowMilliseconds => BatchWindow?.TotalMilliseconds ?? 0;

    /// <summary>Gets the number of points a data logger series keeps.</summary>
    /// <param name="requested">The number its source asks for.</param>
    /// <param name="own">The series' own maximum, or <see langword="null"/> to follow <see cref="Default"/>.</param>
    /// <returns>The smaller of the number asked for and the maximum in force.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static int LimitLoggedPoints(int requested, int? own) =>
        Math.Min(requested, Math.Max(1, own ?? Default.MaximumLoggedPoints));
}
