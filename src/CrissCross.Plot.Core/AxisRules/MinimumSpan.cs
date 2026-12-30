// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.AxisRules;

/// <summary>Constrains the spans of horizontal and vertical axes to minimum sizes.</summary>
/// <param name="horizontalAxis">The horizontal axis to constrain.</param>
/// <param name="verticalAxis">The vertical axis to constrain.</param>
/// <param name="spanX">The minimum horizontal span.</param>
/// <param name="spanY">The minimum vertical span.</param>
[System.Diagnostics.DebuggerDisplay("MinimumSpan: {XSpan}")]
public class MinimumSpan(IXAxis horizontalAxis, IYAxis verticalAxis, double spanX, double spanY) : IAxisRule
{
    /// <summary>The horizontal axis constrained by this rule.</summary>
    private readonly IXAxis _horizontalAxis = horizontalAxis;

    /// <summary>The vertical axis constrained by this rule.</summary>
    private readonly IYAxis _verticalAxis = verticalAxis;

    /// <summary>Gets or sets the minimum horizontal span.</summary>
    public double XSpan { get; set; } = spanX;

    /// <summary>Gets or sets the minimum vertical span.</summary>
    public double YSpan { get; set; } = spanY;

    /// <summary>Applies this rule by expanding each axis to its configured minimum span.</summary>
    /// <param name="rp">The render pack containing the plot state.</param>
    /// <param name="beforeLayout">Whether the rule runs before layout.</param>
    public void Apply(RenderPack rp, bool beforeLayout)
    {
        if (Math.Abs(_horizontalAxis.Range.Span) < XSpan)
        {
            _horizontalAxis.Range = AxisRangeResizer.WithLength(_horizontalAxis.Range, XSpan);
        }

        if (Math.Abs(_verticalAxis.Range.Span) < YSpan)
        {
            _verticalAxis.Range = AxisRangeResizer.WithLength(_verticalAxis.Range, YSpan);
        }
    }
}
