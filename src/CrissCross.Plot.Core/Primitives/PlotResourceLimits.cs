// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Threading;

namespace CrissCross.Plot;

/// <summary>
/// The most memory that sizes taken from data may ask for. Replace <see cref="Default"/> once at start-up to change them for the
/// whole application, or give a plot or an operation its own. Each limit is positive, and <see cref="int.MaxValue"/> lifts it.
/// </summary>
[System.Diagnostics.DebuggerDisplay("PlotResourceLimits: {MaximumImagePixels} pixels")]
public sealed record PlotResourceLimits
{
    /// <summary>The furthest from zero the automatic view reaches. This bounds the arithmetic, not memory, so it cannot be set.</summary>
    internal const double MaximumViewCoordinate = double.MaxValue / 4;

    /// <summary>The longest array the runtime can make, which no setting can exceed.</summary>
    internal const int LongestArray = 0x7FFFFFC7;

    /// <summary>The limits used where nothing nearer is set.</summary>
    private static PlotResourceLimits _default = new();

    /// <summary>Gets or sets the limits used where a plot or an operation has none of its own.</summary>
    public static PlotResourceLimits Default
    {
        get => Volatile.Read(ref _default);
        set
        {
            ArgumentExceptionHelper.ThrowIfNull(value);
            Volatile.Write(ref _default, value);
        }
    }

    /// <summary>Gets the most bins a histogram may have. The default is 1,000,000 bins. Asking for more throws <see cref="ArgumentOutOfRangeException"/>.</summary>
    public int MaximumHistogramBins
    {
        get;
        init => field = Positive(value, nameof(MaximumHistogramBins));
    }

    = 1_000_000;

    /// <summary>Gets the most contour levels made from a spacing or a count. The default is 10,000 levels. Asking for more throws <see cref="ArgumentOutOfRangeException"/>.</summary>
    public int MaximumContourLevels
    {
        get;
        init => field = Positive(value, nameof(MaximumContourLevels));
    }

    = 10_000;

    /// <summary>Gets the most values a range made from a step may hold. The default is 10,000,000 values. More throws <see cref="ArgumentOutOfRangeException"/>.</summary>
    public int MaximumRangeValues
    {
        get;
        init => field = Positive(value, nameof(MaximumRangeValues));
    }

    = 10_000_000;

    /// <summary>
    /// Gets the most minor ticks a logarithmic tick chooser makes. The default is 100,000 ticks.
    /// An axis that would need more is given no minor ticks.
    /// </summary>
    public int MaximumMinorTicks
    {
        get;
        init => field = Positive(value, nameof(MaximumMinorTicks));
    }

    = 100_000;

    /// <summary>
    /// Gets the most pixels an image made or read by the library may have. The default is 100,000,000 pixels, about 400 MB.
    /// A larger image throws <see cref="ArgumentOutOfRangeException"/>.
    /// </summary>
    public int MaximumImagePixels
    {
        get;
        init => field = Positive(value, nameof(MaximumImagePixels));
    }

    = 100_000_000;

    /// <summary>
    /// Gets the most typefaces kept for reuse. The default is 1,000 typefaces. Only <see cref="Default"/> applies, because
    /// the typefaces are shared by every plot. Further typefaces are made each time they are asked for.
    /// </summary>
    public int MaximumCachedTypefaces
    {
        get;
        init => field = Positive(value, nameof(MaximumCachedTypefaces));
    }

    = 1_000;

    /// <summary>Refuses a size over a limit.</summary>
    /// <param name="wanted">How many are wanted. Not a number is refused.</param>
    /// <param name="limit">The limit. <see cref="int.MaxValue"/> leaves only the longest array.</param>
    /// <param name="setting">The name of the limit.</param>
    /// <param name="parameterName">The argument the size came from.</param>
    /// <param name="advice">How to ask for less.</param>
    /// <exception cref="ArgumentOutOfRangeException">More are wanted than the limit allows.</exception>
    internal static void ThrowIfOver(double wanted, int limit, string setting, string parameterName, string advice)
    {
        var most = limit == int.MaxValue ? LongestArray - 1 : limit;
        if (wanted <= most)
        {
            return;
        }

        throw new ArgumentOutOfRangeException(
            parameterName,
            $"{wanted} are wanted, and PlotResourceLimits.{setting} is {limit}. {advice}, or raise it on PlotResourceLimits.Default or on the limits in use.");
    }

    /// <summary>Refuses an image with more pixels than allowed.</summary>
    /// <param name="width">The width in pixels.</param>
    /// <param name="height">The height in pixels.</param>
    /// <param name="parameterName">The argument the size came from.</param>
    /// <exception cref="ArgumentOutOfRangeException">The image has too many pixels.</exception>
    internal void ThrowIfTooManyPixels(int width, int height, string parameterName)
    {
        var limit = MaximumImagePixels;
        if (limit == int.MaxValue || (long)width * height <= limit)
        {
            return;
        }

        throw new ArgumentOutOfRangeException(
            parameterName,
            $"An image of {width} by {height} has more pixels than PlotResourceLimits.{nameof(MaximumImagePixels)}, which is {limit}. "
            + "Use a smaller image, or raise it on PlotResourceLimits.Default or on the limits in use.");
    }

    /// <summary>Guards a setting against zero and below.</summary>
    /// <param name="value">The limit.</param>
    /// <param name="setting">Its name.</param>
    /// <returns>The same number, once checked.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The limit is zero or negative.</exception>
    private static int Positive(int value, string setting) =>
        value > 0 ? value : throw new ArgumentOutOfRangeException(setting, value, "A limit is positive. int.MaxValue lifts it.");
}
