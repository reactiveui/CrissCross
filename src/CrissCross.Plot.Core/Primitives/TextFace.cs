// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Everything about a font that decides which glyphs a text has and where they are.</summary>
/// <param name="Typeface">The typeface.</param>
/// <param name="Size">The size of the text.</param>
/// <param name="ScaleX">How much the text is stretched.</param>
/// <param name="SkewX">How much the text is slanted.</param>
/// <param name="Edging">How the edges are drawn.</param>
/// <param name="Hinting">How far outlines are moved to fit the pixels.</param>
/// <param name="Subpixel">Whether glyphs are placed between pixels.</param>
/// <param name="Embolden">Whether the outlines are made thicker.</param>
/// <param name="LinearMetrics">Whether distances ignore the fitting to pixels.</param>
/// <param name="BaselineSnap">Whether the baseline is moved to a pixel.</param>
/// <param name="EmbeddedBitmaps">Whether pictures in the font are used.</param>
/// <param name="ForceAutoHinting">Whether the hints of the font are ignored.</param>
internal readonly record struct TextFace(
    SKTypeface? Typeface,
    float Size,
    float ScaleX,
    float SkewX,
    SKFontEdging Edging,
    SKFontHinting Hinting,
    bool Subpixel,
    bool Embolden,
    bool LinearMetrics,
    bool BaselineSnap,
    bool EmbeddedBitmaps,
    bool ForceAutoHinting)
{
    /// <summary>Reads the face of a font.</summary>
    /// <param name="font">The font.</param>
    /// <returns>The face.</returns>
    internal static TextFace Of(SKFont font) => new(
        font.Typeface,
        font.Size,
        font.ScaleX,
        font.SkewX,
        font.Edging,
        font.Hinting,
        font.Subpixel,
        font.Embolden,
        font.LinearMetrics,
        font.BaselineSnap,
        font.EmbeddedBitmaps,
        font.ForceAutoHinting);
}
