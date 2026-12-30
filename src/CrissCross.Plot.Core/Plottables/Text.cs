// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Plottables;

/// <summary>Renders text at a coordinate with configurable label styling.</summary>
[System.Diagnostics.DebuggerDisplay("Text: {Location}")]
public partial class Text : IHasLabel, IPlottable
{
    /// <summary>Gets or sets the text location in plot coordinates.</summary>
    public Coordinates Location { get; set; }

    /// <summary>Gets or sets the horizontal pixel offset.</summary>
    public float OffsetX { get; set; }

    /// <summary>Gets or sets the vertical pixel offset.</summary>
    public float OffsetY { get; set; }

    /// <summary>Gets or sets the label style used to render the text.</summary>
    public virtual LabelStyle LabelStyle { get; set; } = new() { FontSize = Constants.DefaultFontSize };

    /// <summary>Gets or sets the label alignment.</summary>
    public Alignment Alignment { get => LabelAlignment; set => LabelAlignment = value; }

    /// <summary>Renders this text at its plot location.</summary>
    /// <param name="rp">The render context.</param>
    public virtual void Render(RenderPack rp)
    {
        var pixelLocation = Axes.GetPixel(Location);
        pixelLocation = new(pixelLocation.X + OffsetX, pixelLocation.Y + OffsetY);
        LabelStyle.Render(rp.Canvas, pixelLocation, rp.Paint);
    }

    /// <summary>Contains constants used by text plottables.</summary>
    internal static class Constants
    {
        /// <summary>The default text font size in pixels.</summary>
        internal const float DefaultFontSize = 14;
    }
}
