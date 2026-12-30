// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The character formatting that nested RTF groups inherit. A new value holds what a document starts with.</summary>
internal readonly record struct RtfCharacterFormatting
{
    /// <summary>The font size a document starts with, in half points.</summary>
    internal const int DefaultSize = 24;

    /// <summary>Initializes a new instance of the <see cref="RtfCharacterFormatting"/> struct.</summary>
    public RtfCharacterFormatting()
    {
    }

    /// <summary>Gets the font table index.</summary>
    internal int Font { get; init; }

    /// <summary>Gets the size in half points.</summary>
    internal int Size { get; init; } = DefaultSize;

    /// <summary>Gets the color table index of the text.</summary>
    internal int Color { get; init; }

    /// <summary>Gets the color table index of the background.</summary>
    internal int Background { get; init; }

    /// <summary>Gets the number of fallback characters that follow a Unicode control.</summary>
    internal int UnicodeSkip { get; init; } = 1;

    /// <summary>Gets a value indicating whether the text is bold.</summary>
    internal bool Bold { get; init; }

    /// <summary>Gets a value indicating whether the text is italic.</summary>
    internal bool Italic { get; init; }

    /// <summary>Gets a value indicating whether the text is underlined.</summary>
    internal bool Underline { get; init; }

    /// <summary>Gets a value indicating whether the text is struck through.</summary>
    internal bool Strike { get; init; }

    /// <summary>Gets the CSS vertical alignment of superscript or subscript, or an empty string.</summary>
    internal string Baseline { get; init; } = string.Empty;
}
