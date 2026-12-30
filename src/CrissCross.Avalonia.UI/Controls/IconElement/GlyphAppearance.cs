// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Everything that decides how a glyph icon looks.</summary>
/// <param name="Glyph">The text to draw.</param>
/// <param name="Family">The font family.</param>
/// <param name="Style">The font style.</param>
/// <param name="Weight">The font weight.</param>
/// <param name="Size">The font size in device-independent pixels.</param>
/// <param name="Foreground">The brush.</param>
[DebuggerDisplay("GlyphAppearance: {Glyph}")]
internal readonly record struct GlyphAppearance(
    string? Glyph,
    FontFamily Family,
    FontStyle Style,
    FontWeight Weight,
    double Size,
    IBrush? Foreground);
