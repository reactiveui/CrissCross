// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.AxisPanels.Experimental;

/// <summary>A vertical axis left of the data with a second title.</summary>
[System.Diagnostics.DebuggerDisplay("LeftAxisWithSubtitle: {Edge}")]
public partial class LeftAxisWithSubtitle : IYAxis, IStandardAxis
{
    /// <summary>Gets or sets the style of the second title.</summary>
    public LabelStyle SubLabelStyle { get; set; } = new() { Rotation = AxisDefaults.LeftLabelRotation, };

    /// <inheritdoc/>
    public virtual float Measure(Paint paint)
    {
        if (!IsVisible)
        {
            return 0;
        }

        // The second title needs room beside the first.
        return !Range.HasBeenSet
            ? SizeWhenNoData
            : StandardAxisRules.GetWidestTickLabel(this, paint)
                + LabelStyle.Measure(LabelText, paint).LineHeight
                + SubLabelStyle.Measure(SubLabelText, paint).LineHeight
                + PaddingBetweenTickAndAxisLabels.Horizontal
                + PaddingOutsideAxisLabels.Horizontal;
    }

    /// <inheritdoc/>
    public virtual void Render(RenderPack rp, float size, float offset)
    {
        ArgumentExceptionHelper.ThrowIfNull(rp);
        if (!IsVisible)
        {
            return;
        }

        var panelRect = GetPanelRect(rp.DataRect, size, offset, rp.Paint);
        var x = panelRect.Left + PaddingOutsideAxisLabels.Horizontal;

        LabelAlignment = Alignment.UpperCenter;
        Pixel labelPoint = new(x, rp.DataRect.VerticalCenter);
        LabelStyle.Render(rp.Canvas, labelPoint, rp.Paint);

        var labelHeight = LabelStyle.Measure(rp.Paint).LineHeight;
        Pixel subLabelPoint = new(x + labelHeight, rp.DataRect.VerticalCenter);
        SubLabelStyle.Alignment = Alignment.UpperCenter;
        SubLabelStyle.Render(rp.Canvas, subLabelPoint, rp.Paint);

        AxisDrawing.DrawTicks(rp, TickLabelStyle, panelRect, TickGenerator.Ticks, this, MajorTickStyle, MinorTickStyle);
        AxisDrawing.DrawFrame(rp, panelRect, Edge, FrameLineStyle);
    }
}
