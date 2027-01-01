// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.TickGenerators;

/// <summary>What decides how wide and how tall a tick label is drawn.</summary>
/// <param name="Font">The typeface given, or null when it is found by name.</param>
/// <param name="FontName">The name of the font.</param>
/// <param name="Bold">Whether the text is bold.</param>
/// <param name="Italic">Whether the text is italic.</param>
/// <param name="FontSize">The size of the text.</param>
/// <param name="AntiAlias">Whether the edges of the text are smoothed.</param>
/// <param name="Subpixel">Whether the text is placed between pixels.</param>
/// <param name="Image">The image that stands in for every label, if any.</param>
internal readonly record struct TickLabelFace(
    SKTypeface? Font,
    string? FontName,
    bool Bold,
    bool Italic,
    float FontSize,
    bool AntiAlias,
    bool Subpixel,
    Image? Image)
{
    /// <summary>Reads the face of a label style.</summary>
    /// <param name="style">The style.</param>
    /// <returns>The face.</returns>
    internal static TickLabelFace Of(LabelStyle style) =>
        new(style.Font, style.FontName, style.Bold, style.Italic, style.FontSize, style.AntiAliasText, style.SubpixelText, style.Image);
}
