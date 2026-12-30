// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Plot.TickGenerators;

namespace CrissCross.Plot;

/// <summary>
/// Moves dates between <see cref="DateTime"/> and the <see cref="DateTimeOffset"/> the engine stores, by one rule.
/// <para>
/// Going in, a value keeps its clock time and gets the offset the base library's conversion gives it: zero for
/// <see cref="DateTimeKind.Utc"/>, and the machine's local offset at that time for <see cref="DateTimeKind.Local"/> and
/// <see cref="DateTimeKind.Unspecified"/>. A value too close to <see cref="DateTime.MinValue"/> or
/// <see cref="DateTime.MaxValue"/> to take that offset gets zero.
/// </para>
/// <para>
/// Coming back, a date gives its clock time, of an unspecified kind. A chart shows clock times and never applies an
/// offset.
/// </para>
/// </summary>
public static class DateInteropExtensions
{
    /// <summary>Lets the date axis take clock times.</summary>
    /// <param name="axis">The axis.</param>
    extension(AxisPanels.DateTimeXAxis axis)
    {
        /// <summary>Gets the axis positions of some clock times.</summary>
        /// <param name="dates">The clock times.</param>
        /// <returns>The positions.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IEnumerable<double> ConvertToCoordinateSpace(IEnumerable<DateTime> dates) =>
            axis.ConvertToCoordinateSpace(dates.ToDateTimeOffsets());
    }

    /// <summary>Lets a date tick generator take clock times.</summary>
    /// <param name="generator">The tick generator.</param>
    extension(IDateTimeTickGenerator generator)
    {
        /// <summary>Gets the axis positions of some clock times.</summary>
        /// <param name="dates">The clock times.</param>
        /// <returns>The positions.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IEnumerable<double> ConvertToCoordinateSpace(IEnumerable<DateTime> dates) =>
            generator.ConvertToCoordinateSpace(dates.ToDateTimeOffsets());
    }

    /// <summary>Converts clock times to the engine's dates.</summary>
    /// <param name="values">The clock times.</param>
    extension(IEnumerable<DateTime> values)
    {
        /// <summary>Gets each value as a date, in order. An array, list or other collection costs one allocation.</summary>
        /// <returns>The dates.</returns>
        /// <exception cref="ArgumentNullException">The values are <see langword="null"/>.</exception>
        public DateTimeOffset[] ToDateTimeOffsets()
        {
            ArgumentExceptionHelper.ThrowIfNull(values);

            // A sequence of unknown length is gathered first.
            var source = values as IReadOnlyList<DateTime> ?? [.. values];
            var converted = new DateTimeOffset[source.Count];
            for (var i = 0; i < converted.Length; i++)
            {
                converted[i] = OffsetOf(source[i]);
            }

            return converted;
        }
    }

    /// <summary>Converts the engine's dates to clock times.</summary>
    /// <param name="values">The dates.</param>
    extension(IEnumerable<DateTimeOffset> values)
    {
        /// <summary>Gets the clock time of each date, in order. An array, list or other collection costs one allocation.</summary>
        /// <returns>The clock times.</returns>
        /// <exception cref="ArgumentNullException">The dates are <see langword="null"/>.</exception>
        public DateTime[] ToDateTimes()
        {
            ArgumentExceptionHelper.ThrowIfNull(values);

            // A sequence of unknown length is gathered first.
            var source = values as IReadOnlyList<DateTimeOffset> ?? [.. values];
            var converted = new DateTime[source.Count];
            for (var i = 0; i < converted.Length; i++)
            {
                converted[i] = source[i].DateTime;
            }

            return converted;
        }
    }

    /// <summary>Lets a financial tick generator take clock times.</summary>
    /// <param name="generator">The tick generator.</param>
    extension(IFinancialTickGenerator generator)
    {
        /// <summary>Gets the ticks for some clock times.</summary>
        /// <param name="dateTimes">The clock time of each value on the axis.</param>
        /// <param name="minIndexInView">The first index in view.</param>
        /// <param name="maxIndexInView">The last index in view.</param>
        /// <returns>The ticks.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public List<FinancialTick> GetTicks(DateTime[] dateTimes, int minIndexInView, int maxIndexInView) =>
            generator.GetTicks(dateTimes.ToDateTimeOffsets(), minIndexInView, maxIndexInView);
    }

    /// <summary>Gets a clock time as a date, as the type's rule says.</summary>
    /// <param name="value">The clock time.</param>
    /// <returns>The date.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static DateTimeOffset OffsetOf(DateTime value) =>
        ClockTimeOffsets.At(value, value.Kind == DateTimeKind.Utc ? TimeSpan.Zero : TimeZoneInfo.Local.GetUtcOffset(value));
}
