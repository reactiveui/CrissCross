// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !NETFRAMEWORK
using CrissCross.Plot;
#endif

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

/// <summary>One value and the time at which it was measured.</summary>
/// <param name="Timestamp">The time of the value. A chart shows its clock time and ignores the offset.</param>
/// <param name="Value">The value.</param>
[System.Diagnostics.DebuggerDisplay("TimestampedValue: {ToString(),nq}")]
#if NETFRAMEWORK
public readonly record struct TimestampedValue(DateTimeOffset Timestamp, double Value);
#else
[method: System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
public readonly record struct TimestampedValue(DateTimeOffset Timestamp, double Value)
{
    /// <summary>Initializes a new instance of the <see cref="TimestampedValue"/> struct for a value measured on a day.</summary>
    /// <param name="date">The day of the value. A chart shows it at the start of the day.</param>
    /// <param name="value">The value.</param>
    public TimestampedValue(DateOnly date, double value)
        : this(date.ToDateTimeOffset(), value)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="TimestampedValue"/> struct for a value measured at a time of day on a day.</summary>
    /// <param name="date">The day of the value.</param>
    /// <param name="time">The time of day of the value.</param>
    /// <param name="value">The value.</param>
    public TimestampedValue(DateOnly date, TimeOnly time, double value)
        : this(date.ToDateTimeOffset(time), value)
    {
    }

    /// <summary>Gets the day of the value, by its clock time.</summary>
    public DateOnly Date => DateOnly.FromDateTime(Timestamp.DateTime);

    /// <summary>Gets the time of day of the value, by its clock time.</summary>
    public TimeOnly TimeOfDay => TimeOnly.FromDateTime(Timestamp.DateTime);
}
#endif
