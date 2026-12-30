// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.AxisPanels;

/// <summary>The starting settings of the standard axes.</summary>
public static class AxisDefaults
{
    /// <summary>The space kept beside a missing title on a horizontal axis.</summary>
    private const float EmptyLabelHorizontalPadding = 10;

    /// <summary>The space kept above a missing title on a vertical axis.</summary>
    private const float EmptyLabelVerticalPadding = 5;

    /// <summary>The horizontal space between tick labels and the title.</summary>
    private const float TickLabelHorizontalPadding = 5;

    /// <summary>The vertical space between tick labels and the title.</summary>
    private const float TickLabelVerticalPadding = 3;

    /// <summary>The space outside the title.</summary>
    private const float OutsideLabelPadding = 2;

    /// <summary>The size of an axis while it has no data.</summary>
    private const float EmptyAxisSize = 15;

    /// <summary>The quarter turn a vertical title is rotated by.</summary>
    private const float QuarterTurn = 90;

    /// <summary>The size of the title text.</summary>
    private const float LabelFontSize = 16;

    /// <summary>The length of a major tick.</summary>
    private const float MajorTickLength = 4;

    /// <summary>The length of a minor tick.</summary>
    private const float MinorTickLength = 2;

    /// <summary>Gets the rotation of the title of a vertical axis on the left.</summary>
    public static float LeftLabelRotation => -QuarterTurn;

    /// <summary>Gets the rotation of the title of a vertical axis on the right.</summary>
    public static float RightLabelRotation => QuarterTurn;

    /// <summary>Gets the size of an axis while it has no data.</summary>
    public static float SizeWhenNoData => EmptyAxisSize;

    /// <summary>Gets the space an axis keeps when it has no title.</summary>
    public static PixelPadding EmptyLabelPadding => new(EmptyLabelHorizontalPadding, EmptyLabelVerticalPadding);

    /// <summary>Gets the space between the tick labels and the title.</summary>
    public static PixelPadding PaddingBetweenTickAndAxisLabels => new(TickLabelHorizontalPadding, TickLabelVerticalPadding);

    /// <summary>Gets the space outside the title.</summary>
    public static PixelPadding PaddingOutsideAxisLabels => new(OutsideLabelPadding, OutsideLabelPadding);

    /// <summary>Makes the title style of a new axis.</summary>
    /// <param name="rotation">The rotation of the title.</param>
    /// <returns>A new style.</returns>
    public static LabelStyle CreateLabelStyle(float rotation) => new() { Text = string.Empty, FontSize = LabelFontSize, Bold = true, Rotation = rotation, };

    /// <summary>Makes the tick label style of a new axis.</summary>
    /// <returns>A new style.</returns>
    public static LabelStyle CreateTickLabelStyle() => new() { Alignment = Alignment.MiddleCenter };

    /// <summary>Makes the frame line style of a new axis.</summary>
    /// <returns>A new style.</returns>
    public static LineStyle CreateFrameLineStyle() => new() { Width = 1, Color = Colors.Black, AntiAlias = false, };

    /// <summary>Makes the major tick style of a new axis.</summary>
    /// <returns>A new style.</returns>
    public static TickMarkStyle CreateMajorTickStyle() => new() { Length = MajorTickLength, Width = 1, Color = Colors.Black, AntiAlias = false, };

    /// <summary>Makes the minor tick style of a new axis.</summary>
    /// <returns>A new style.</returns>
    public static TickMarkStyle CreateMinorTickStyle() => new() { Length = MinorTickLength, Width = 1, Color = Colors.Black, AntiAlias = false, };
}
