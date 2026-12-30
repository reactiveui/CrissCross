// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.AxisRules;

/// <summary>Expands axis limits to preserve square pixels when zooming out.</summary>
/// <param name="horizontalAxis">The horizontal axis to adjust.</param>
/// <param name="verticalAxis">The vertical axis to adjust.</param>
[System.Diagnostics.DebuggerDisplay("SquareZoomOut: {_horizontalAxis}")]
public class SquareZoomOut(IXAxis horizontalAxis, IYAxis verticalAxis) : IAxisRule
{
    /// <summary>The horizontal axis to adjust.</summary>
    private readonly IXAxis _horizontalAxis = horizontalAxis;

    /// <summary>The vertical axis to adjust.</summary>
    private readonly IYAxis _verticalAxis = verticalAxis;

    /// <summary>Applies this rule after layout to expand the axis ranges symmetrically.</summary>
    /// <param name="rp">The render pack containing the data rectangle.</param>
    /// <param name="beforeLayout">Whether the rule runs before layout.</param>
    public void Apply(RenderPack rp, bool beforeLayout)
    {
        if (beforeLayout)
        {
            return;
        }

        var unitsPerPixel = Math.Max(Math.Abs(_horizontalAxis.Width) / rp.DataRect.Width, Math.Abs(_verticalAxis.Height) / rp.DataRect.Height);
        _horizontalAxis.Range = AxisRangeResizer.WithLength(_horizontalAxis.Range, rp.DataRect.Width * unitsPerPixel);
        _verticalAxis.Range = AxisRangeResizer.WithLength(_verticalAxis.Range, rp.DataRect.Height * unitsPerPixel);
    }
}
