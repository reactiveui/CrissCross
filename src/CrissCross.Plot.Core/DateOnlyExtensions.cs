// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !NETFRAMEWORK
using System.Runtime.CompilerServices;
using CrissCross.Plot.TickGenerators;

namespace CrissCross.Plot;

/// <summary>
/// The conversions between <see cref="DateOnly"/>, <see cref="TimeOnly"/> and the moments in time that an axis also
/// takes, and the day overloads of the tick generator contracts. The engine's own types take days and times of day
/// as members of their own; this class holds only what must be an extension, because the receiver is a type of .NET
/// or an interface that others implement.
/// </summary>
public static class DateOnlyExtensions
{
    /// <summary>Converts a day to a moment in time.</summary>
    /// <param name="value">The day.</param>
    extension(DateOnly value)
    {
        /// <summary>Gets the first moment of the day, with no offset.</summary>
        /// <returns>The start of the day.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public DateTimeOffset ToDateTimeOffset() => new(value.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);

        /// <summary>Gets a time of day on the day, with no offset.</summary>
        /// <param name="time">The time of day.</param>
        /// <returns>The moment in time.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public DateTimeOffset ToDateTimeOffset(TimeOnly time) => new(value.ToDateTime(time), TimeSpan.Zero);
    }

    /// <summary>Lets any date tick generator place days.</summary>
    /// <param name="generator">The tick generator.</param>
    extension(IDateTimeTickGenerator generator)
    {
        /// <summary>Gets the axis positions of some days. Each day is placed at its start.</summary>
        /// <param name="dates">The days.</param>
        /// <returns>The positions.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IEnumerable<double> ConvertToCoordinateSpace(IEnumerable<DateOnly> dates)
        {
            ArgumentNullException.ThrowIfNull(generator);
            return NumericConversion.GenericToDoubleArray(dates);
        }
    }

    /// <summary>Converts days to moments in time.</summary>
    /// <param name="values">The days.</param>
    extension(IEnumerable<DateOnly> values)
    {
        /// <summary>Gets the first moment of each day, in order. An array, list or other collection costs one allocation.</summary>
        /// <returns>The start of each day.</returns>
        /// <exception cref="ArgumentNullException">The values are <see langword="null"/>.</exception>
        public DateTimeOffset[] ToDateTimeOffsets()
        {
            ArgumentNullException.ThrowIfNull(values);

            // A sequence of unknown length is gathered first.
            var source = values as IReadOnlyList<DateOnly> ?? [.. values];
            var converted = new DateTimeOffset[source.Count];
            for (var i = 0; i < converted.Length; i++)
            {
                converted[i] = source[i].ToDateTimeOffset();
            }

            return converted;
        }
    }

    /// <summary>Converts moments in time to days and to times of day.</summary>
    /// <param name="values">The moments in time.</param>
    extension(IEnumerable<DateTimeOffset> values)
    {
        /// <summary>Gets the day of each moment, in order, by its clock time.</summary>
        /// <returns>The days.</returns>
        /// <exception cref="ArgumentNullException">The values are <see langword="null"/>.</exception>
        public DateOnly[] ToDateOnlys()
        {
            ArgumentNullException.ThrowIfNull(values);

            var source = values as IReadOnlyList<DateTimeOffset> ?? [.. values];
            var converted = new DateOnly[source.Count];
            for (var i = 0; i < converted.Length; i++)
            {
                converted[i] = DateOnly.FromDateTime(source[i].DateTime);
            }

            return converted;
        }

        /// <summary>Gets the time of day of each moment, in order, by its clock time.</summary>
        /// <returns>The times of day.</returns>
        /// <exception cref="ArgumentNullException">The values are <see langword="null"/>.</exception>
        public TimeOnly[] ToTimeOnlys()
        {
            ArgumentNullException.ThrowIfNull(values);

            var source = values as IReadOnlyList<DateTimeOffset> ?? [.. values];
            var converted = new TimeOnly[source.Count];
            for (var i = 0; i < converted.Length; i++)
            {
                converted[i] = TimeOnly.FromDateTime(source[i].DateTime);
            }

            return converted;
        }
    }

    /// <summary>Lets any financial tick generator take days.</summary>
    /// <param name="generator">The tick generator.</param>
    extension(IFinancialTickGenerator generator)
    {
        /// <summary>Gets the ticks for some days.</summary>
        /// <param name="dates">The day of each value on the axis.</param>
        /// <param name="minIndexInView">The first index in view.</param>
        /// <param name="maxIndexInView">The last index in view.</param>
        /// <returns>The ticks.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public List<FinancialTick> GetTicks(DateOnly[] dates, int minIndexInView, int maxIndexInView) =>
            generator.GetTicks(dates.ToDateTimeOffsets(), minIndexInView, maxIndexInView);
    }
}
#endif
