// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.DataSources;

/// <summary>Reads the limits of a list of OHLC values, for any <see cref="IOHLCSource"/>.</summary>
public static class OHLCSources
{
    /// <summary>Gets the combined limits of the values.</summary>
    /// <param name="values">The values.</param>
    /// <returns>The limits, or <see cref="AxisLimits.NoLimits"/> for no values.</returns>
    public static AxisLimits GetLimits(IReadOnlyList<OHLC> values)
    {
        ArgumentExceptionHelper.ThrowIfNull(values);
        return values.Count > 0 ? new AxisLimits(GetLimitsX(values), GetLimitsY(values)) : AxisLimits.NoLimits;
    }

    /// <summary>Gets the earliest and latest dates of the values, as numbers.</summary>
    /// <param name="values">The values.</param>
    /// <returns>The horizontal limits.</returns>
    /// <exception cref="InvalidOperationException">There are no values.</exception>
    public static CoordinateRange GetLimitsX(IReadOnlyList<OHLC> values)
    {
        ThrowIfEmpty(values);

        var minimumDate = values[0].DateTime;
        var maximumDate = minimumDate;
        for (var i = 1; i < values.Count; i++)
        {
            var date = values[i].DateTime;
            if (date < minimumDate)
            {
                minimumDate = date;
            }

            if (date > maximumDate)
            {
                maximumDate = date;
            }
        }

        return new(NumericConversion.ToNumber(minimumDate), NumericConversion.ToNumber(maximumDate));
    }

    /// <summary>Gets the lowest and highest prices of the values. Infinite and missing prices do not count.</summary>
    /// <param name="values">The values.</param>
    /// <returns>The vertical limits.</returns>
    /// <exception cref="InvalidOperationException">There are no values.</exception>
    public static CoordinateRange GetLimitsY(IReadOnlyList<OHLC> values)
    {
        ThrowIfEmpty(values);

        ExpandingAxisLimits limits = new();
        for (var i = 0; i < values.Count; i++)
        {
            limits = limits.IncludingY(values[i].Low);
            limits = limits.IncludingY(values[i].High);
        }

        return new(limits.Bottom, limits.Top);
    }

    /// <summary>Gets the lowest and highest prices of an inclusive index range.</summary>
    /// <param name="values">The values.</param>
    /// <param name="index1">The first index.</param>
    /// <param name="index2">The final index.</param>
    /// <returns>The price range, or <see cref="CoordinateRange.NotSet"/> when the range is empty.</returns>
    public static CoordinateRange GetPriceRange(IReadOnlyList<OHLC> values, int index1, int index2)
    {
        ArgumentExceptionHelper.ThrowIfNull(values);
        if (index1 > index2)
        {
            return CoordinateRange.NotSet;
        }

        var minimumPrice = values[index1].Low;
        var maximumPrice = values[index1].High;
        for (var i = index1 + 1; i <= index2; i++)
        {
            minimumPrice = Math.Min(minimumPrice, values[i].Low);
            maximumPrice = Math.Max(maximumPrice, values[i].High);
        }

        return new(minimumPrice, maximumPrice);
    }

    /// <summary>Throws when there are no values to take a limit of.</summary>
    /// <param name="values">The values.</param>
    /// <exception cref="InvalidOperationException">There are no values.</exception>
    private static void ThrowIfEmpty(IReadOnlyList<OHLC> values)
    {
        ArgumentExceptionHelper.ThrowIfNull(values);
        if (values.Count != 0)
        {
            return;
        }

        throw new InvalidOperationException("Sequence contains no elements");
    }
}
