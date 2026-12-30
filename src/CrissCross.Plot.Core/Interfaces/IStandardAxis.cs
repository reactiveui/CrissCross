// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>An axis with a title, ticks and a frame line laid out in the standard way.</summary>
public interface IStandardAxis : IAxis, IHasLabel
{
    /// <summary>Gets or sets the size of the axis while it has no data.</summary>
    float SizeWhenNoData { get; set; }

    /// <summary>Gets or sets the space the axis keeps when it has no title.</summary>
    PixelPadding EmptyLabelPadding { get; set; }

    /// <summary>Gets or sets the space between the tick labels and the title.</summary>
    PixelPadding PaddingBetweenTickAndAxisLabels { get; set; }

    /// <summary>Gets or sets the space outside the title.</summary>
    PixelPadding PaddingOutsideAxisLabels { get; set; }

    /// <summary>Gets or sets a value indicating whether the title is kept inside the panel of the axis.</summary>
    bool ClipLabel { get; set; }

    /// <summary>Sets the color of the title, ticks and frame line.</summary>
    /// <param name="color">The color.</param>
    void Color(Color color);
}
