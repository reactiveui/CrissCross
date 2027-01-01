// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The hex text of a color, with what it was made from.</summary>
/// <param name="Color">The color.</param>
/// <param name="HasAlpha">Whether the text holds the alpha channel.</param>
/// <param name="Value">The text, or <see langword="null"/> before the first one is made.</param>
internal readonly record struct ColorHexText(Color Color, bool HasAlpha, string? Value)
{
    /// <summary>Gets the text of a color, reusing this one when it was made from the same input.</summary>
    /// <param name="color">The color.</param>
    /// <param name="hasAlpha">Whether the text holds the alpha channel.</param>
    /// <returns>The text and its input.</returns>
    internal ColorHexText For(Color color, bool hasAlpha)
    {
        if (Value is not null && Color == color && HasAlpha == hasAlpha)
        {
            return this;
        }

        var text = hasAlpha
            ? $"#{color.A:X2}{color.R:X2}{color.G:X2}{color.B:X2}"
            : $"#{color.R:X2}{color.G:X2}{color.B:X2}";
        return new(color, hasAlpha, text);
    }
}
