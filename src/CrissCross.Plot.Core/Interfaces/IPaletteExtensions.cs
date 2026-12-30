// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>Provides convenience operations for palettes.</summary>
public static class IPaletteExtensions
{
    /// <summary>Provides sampling and color transformation operations for a palette.</summary>
    /// <param name="palette">The palette used by these operations.</param>
    extension(IPalette palette)
    {
        /// <summary>Gets the specified number of colors from the palette.</summary>
        /// <param name="count">The number of colors to retrieve.</param>
        /// <returns>The colors in palette order, wrapping when necessary.</returns>
        public Color[] GetColors(int count)
        {
            ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(count);
            var colors = new Color[count];
            for (int i = 0; i < count; i++)
            {
                colors[i] = palette.GetColor(i);
            }

            return colors;
        }

        /// <summary>Creates a palette with every color inverted.</summary>
        /// <returns>The palette containing inverted colors.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IPalette Inverted() =>
            palette.Recolored(static color => color.Inverted(), "inverted");

        /// <summary>Creates a palette with every color's hue inverted.</summary>
        /// <returns>The palette containing hue-inverted colors.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IPalette InvertedHue() =>
            palette.Recolored(static color => color.InvertedHue(), "inverted hue");

        /// <summary>Gets the number of colors in the palette.</summary>
        /// <returns>The number of colors.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Count() => palette.Colors.Length;

        /// <summary>Makes a copy of the palette with each color changed.</summary>
        /// <param name="change">The change to one color.</param>
        /// <param name="suffix">What the name of the copy says about the change.</param>
        /// <returns>The new palette.</returns>
        private Palettes.Custom Recolored(Func<Color, Color> change, string suffix)
        {
            var sourceColors = palette.Colors;
            var colors = new Color[sourceColors.Length];
            for (int i = 0; i < sourceColors.Length; i++)
            {
                colors[i] = change(sourceColors[i]);
            }

            return new(colors, $"{palette.Name} ({suffix})", palette.Description);
        }
    }
}
