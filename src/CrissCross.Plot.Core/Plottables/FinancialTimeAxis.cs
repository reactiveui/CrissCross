// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Plottables;

/// <summary>
/// This plottable renders date tick labels for financial charts where
/// data is displayed sequentially along the horizontal axis despite
/// DateTimes not being evenly spaced (e.g., data may include gaps).
/// </summary>
/// <param name="dateTimes">The date values represented by this financial time axis.</param>
[System.Diagnostics.DebuggerDisplay("FinancialTimeAxis: {DateTimes}")]
public class FinancialTimeAxis(DateTimeOffset[] dateTimes) : IPlottable
{
    /// <summary>The format used to measure time tick labels.</summary>
    private const string LabelFormat = "   HH:mm:ss   ";

    /// <summary>The default label font size.</summary>
    private const float DefaultLabelFontSize = 14;

    /// <summary>The spacing last chosen for the labels.</summary>
    private FinancialTimeAxisState _state = new(0, -1, 0);

    /// <summary>Initializes a new instance of the <see cref="FinancialTimeAxis"/> class from clock times.</summary>
    /// <param name="dateTimes">The date of each value on the axis.</param>
    [OverloadResolutionPriority(1)]
    public FinancialTimeAxis(DateTime[] dateTimes)
        : this(dateTimes.ToDateTimeOffsets())
    {
    }

#if NET
    /// <summary>Initializes a new instance of the <see cref="FinancialTimeAxis"/> class from days, one for each value on the axis.</summary>
    /// <param name="dates">The day of each value on the axis.</param>
    public FinancialTimeAxis(DateOnly[] dates)
        : this(dates.ToDateTimeOffsets())
    {
    }
#endif

    /// <summary>Gets the date values represented by the axis.</summary>
    public DateTimeOffset[] DateTimes { get; } = dateTimes;

    /// <summary>Gets or sets whether this plottable is visible.</summary>
    public bool IsVisible { get; set; } = true;

    /// <summary>Gets or sets the axes used by this plottable.</summary>
    public IAxes Axes { get; set; } = new Axes();

    /// <summary>Gets the legend items for this plottable.</summary>
    public IEnumerable<LegendItem> LegendItems => LegendItem.None;

    /// <summary>Gets or sets the style used to render date labels.</summary>
    public LabelStyle LabelStyle { get; set; } = new() { FontSize = DefaultLabelFontSize, Alignment = Alignment.UpperCenter, };

    /// <summary>Gets the axis limits occupied by this plottable.</summary>
    /// <returns>No axis limits, because this plottable only renders labels.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public AxisLimits GetAxisLimits() => AxisLimits.NoLimits;

    /// <summary>Renders date labels for the visible portion of the axis.</summary>
    /// <param name="rp">The render state used to draw the labels.</param>
    public virtual void Render(RenderPack rp)
    {
        if (DateTimes.Length == 0)
        {
            return;
        }

        // allow drawing outside the data area
        rp.CanvasState.DisableClipping();

        // get the best tick generator given the field of view
        var minIndexInView = (int)(Math.Max(0, Axes.XAxis.Range.Value1));
        var maxIndexInView = (int)(Math.Min(DateTimes.Length - 1, Axes.XAxis.Range.Value2));
        if (maxIndexInView <= minIndexInView)
        {
            return;
        }

        _state = _state with { WidthOfCandle = rp.DataRect.Width / Axes.XAxis.Range.Span };
        var tickGenerator = GetBestTickGenerator(rp.Paint);
        var ticks = tickGenerator.GetTicks(DateTimes, minIndexInView, maxIndexInView);
        if (ticks.Count == 0)
        {
            return;
        }

        _state = _state with { StartIndex = ticks[0].Index };

        // render each tick label
        foreach (var tick in ticks)
        {
            Pixel px = new(Axes.XAxis.GetPixel(tick.Index, rp.DataRect), rp.DataRect.Bottom);
            LabelStyle.Render(rp.Canvas, px, rp.Paint, tick.Label);
        }
    }

    /// <summary>Creates the tick generator for the current label width and candle spacing.</summary>
    /// <param name="paint">The paint used to measure the tick label.</param>
    /// <returns>The generator configured for the current candle spacing.</returns>
    private TickGenerators.Financial.EveryNthUnit GetBestTickGenerator(Paint paint)
    {
        var maxWidth = LabelStyle.Measure(LabelFormat, paint).Size.Width;
        var newCandlesToSkip = (int)Math.Ceiling(maxWidth / _state.WidthOfCandle);
        if (_state.CandlesToSkip != newCandlesToSkip)
        {
            _state = _state with { StartIndex = -1, CandlesToSkip = newCandlesToSkip };
        }

        return new(_state.CandlesToSkip, _state.StartIndex);
    }
}
