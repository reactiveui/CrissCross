// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>An item with a label that can be styled.</summary>
public interface IHasLabel
{
    /// <summary>Gets or sets the label style used by this object.</summary>
    LabelStyle LabelStyle { get; set; }

    /// <summary>Gets or sets the horizontal label offset.</summary>
    float LabelOffsetX { get; set; }

    /// <summary>Gets or sets the vertical label offset.</summary>
    float LabelOffsetY { get; set; }

    /// <summary>Gets or sets the label rotation.</summary>
    float LabelRotation { get; set; }

    /// <summary>Gets or sets uniform label padding; reading gives the top padding.</summary>
    float LabelPadding { get; set; }

    /// <summary>Gets or sets the label padding in pixels.</summary>
    PixelPadding LabelPixelPadding { get; set; }

    /// <summary>Gets the pixel rectangle used for the last label render.</summary>
    PixelRect LabelLastRenderPixelRect { get; }

    /// <summary>Gets or sets the label text.</summary>
    string LabelText { get; set; }

    /// <summary>Gets or sets the label alignment.</summary>
    Alignment LabelAlignment { get; set; }

    /// <summary>Gets or sets the label font family name.</summary>
    string LabelFontName { get; set; }

    /// <summary>Gets or sets the label font size.</summary>
    float LabelFontSize { get; set; }

    /// <summary>Gets or sets the label line spacing.</summary>
    float? LabelLineSpacing { get; set; }

    /// <summary>Gets or sets whether the label font is italic.</summary>
    bool LabelItalic { get; set; }

    /// <summary>Gets or sets whether the label font is bold.</summary>
    bool LabelBold { get; set; }

    /// <summary>Gets or sets whether the label is underlined.</summary>
    bool LabelUnderline { get; set; }

    /// <summary>Gets or sets the label underline width.</summary>
    double LabelUnderlineWidth { get; set; }

    /// <summary>Gets or sets the label underline offset.</summary>
    double LabelUnderlineOffset { get; set; }

    /// <summary>Gets or sets the label font color.</summary>
    Color LabelFontColor { get; set; }

    /// <summary>Gets or sets the label background color.</summary>
    Color LabelBackgroundColor { get; set; }

    /// <summary>Gets or sets the label border radius.</summary>
    float LabelBorderRadius { get; set; }

    /// <summary>Gets or sets the horizontal label border radius.</summary>
    float LabelBorderRadiusX { get; set; }

    /// <summary>Gets or sets the vertical label border radius.</summary>
    float LabelBorderRadiusY { get; set; }

    /// <summary>Gets or sets the label border width.</summary>
    float LabelBorderWidth { get; set; }

    /// <summary>Gets or sets the label border color.</summary>
    Color LabelBorderColor { get; set; }

    /// <summary>Gets or sets the label shadow color.</summary>
    Color LabelShadowColor { get; set; }

    /// <summary>Gets or sets the label shadow offset.</summary>
    PixelOffset LabelShadowOffset { get; set; }
}
