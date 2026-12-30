// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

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

/// <summary>Reads and checks the text that a user types into the chart settings.</summary>
internal static class ChartInputValidation
{
    /// <summary>Reads a finite number.</summary>
    /// <param name="text">The text.</param>
    /// <param name="culture">The number format.</param>
    /// <param name="value">The number.</param>
    /// <returns><see langword="true"/> if the text is a finite number.</returns>
    internal static bool TryParseFinite(string? text, CultureInfo culture, out double value) =>
        double.TryParse(text, NumberStyles.Float, culture, out value)
        && !double.IsNaN(value) && !double.IsInfinity(value);

    /// <summary>Checks whether text is a number of points to show.</summary>
    /// <param name="text">The text.</param>
    /// <param name="culture">The number format.</param>
    /// <returns><see langword="true"/> for a whole number above zero.</returns>
    internal static bool IsPointCount(string? text, CultureInfo culture) =>
        int.TryParse(text, NumberStyles.Integer, culture, out var count) && count > 0;

    /// <summary>Checks whether text is a line width.</summary>
    /// <param name="text">The text.</param>
    /// <param name="culture">The number format.</param>
    /// <returns><see langword="true"/> for a finite number that is not negative and fits a <see cref="float"/>.</returns>
    internal static bool IsLineWidth(string? text, CultureInfo culture) =>
        TryParseFinite(text, culture, out var width) && IsSize(width);

    /// <summary>Checks whether a number can be used as a line width or marker size.</summary>
    /// <param name="value">The number.</param>
    /// <returns><see langword="true"/> for a number that is not negative and fits a <see cref="float"/>.</returns>
    internal static bool IsSize(double value) => value >= 0 && value <= float.MaxValue;

    /// <summary>Reads a manual axis range.</summary>
    /// <param name="minimum">The text of the lower limit.</param>
    /// <param name="maximum">The text of the upper limit.</param>
    /// <param name="culture">The number format.</param>
    /// <param name="range">The limits.</param>
    /// <returns><see langword="true"/> if both are finite numbers and the lower limit is below the upper one.</returns>
    internal static bool TryParseRange(string? minimum, string? maximum, CultureInfo culture, out ValueRange range)
    {
        var hasMinimum = TryParseFinite(minimum, culture, out var min);
        var hasMaximum = TryParseFinite(maximum, culture, out var max);
        range = new(min, max);
        return hasMinimum && hasMaximum && min < max;
    }

    /// <summary>Reads the settings that group incoming updates.</summary>
    /// <param name="window">The text of the batch window, in milliseconds.</param>
    /// <param name="size">The text of the maximum batch size.</param>
    /// <param name="culture">The number format.</param>
    /// <param name="batch">The batch window and size.</param>
    /// <returns><see langword="true"/> if the window is from 0 to <see cref="int.MaxValue"/> and the size is above zero.</returns>
    internal static bool TryParseBatch(string? window, string? size, CultureInfo culture, out BatchLimits batch)
    {
        var hasWindow = TryParseFinite(window, culture, out var milliseconds);
        var hasSize = int.TryParse(size, NumberStyles.Integer, culture, out var maximum);
        batch = new(milliseconds, maximum);
        return hasWindow && hasSize && milliseconds >= 0 && milliseconds <= int.MaxValue && maximum > 0;
    }
}
