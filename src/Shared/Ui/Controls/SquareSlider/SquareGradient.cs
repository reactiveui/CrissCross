// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Holds the math of the color square in a <c>SquareSlider</c>.</summary>
internal static class SquareGradient
{
    /// <summary>The number of bytes for one blue, green, red and alpha pixel.</summary>
    internal const int BytesPerPixel = 4;

    /// <summary>The number of bytes for one red, green and blue pixel.</summary>
    internal const int RgbBytesPerPixel = 3;

    /// <summary>The position of the green byte, which is the same in both orders.</summary>
    private const int GreenOffset = 1;

    /// <summary>The position of the last color byte: red in blue first order, and blue in red first order.</summary>
    private const int LastColorOffset = 2;

    /// <summary>The position of the alpha byte.</summary>
    private const int AlphaOffset = 3;

    /// <summary>Draws the colors of one hue. Saturation grows to the right, and value or lightness grows to the top.</summary>
    /// <param name="pixels">The buffer that receives blue, green, red and alpha bytes. It may be longer than the picture.</param>
    /// <param name="width">The width in pixels.</param>
    /// <param name="height">The height in pixels.</param>
    /// <param name="hue">The hue in degrees.</param>
    /// <param name="pickerType">The color space.</param>
    internal static void DrawPixels(byte[] pixels, int width, int height, double hue, PickerType pickerType)
    {
        Fill(pixels, new(width, height, hue, pickerType, BytesPerPixel, LastColorOffset, 0));
        var length = width * height * BytesPerPixel;
        for (var position = AlphaOffset; position < length; position += BytesPerPixel)
        {
            pixels[position] = byte.MaxValue;
        }
    }

    /// <summary>Draws the same colors as <see cref="DrawPixels"/>, red first and with no alpha.</summary>
    /// <param name="pixels">The buffer that receives red, green and blue bytes. It may be longer than the picture.</param>
    /// <param name="width">The width in pixels.</param>
    /// <param name="height">The height in pixels.</param>
    /// <param name="hue">The hue in degrees.</param>
    /// <param name="pickerType">The color space.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void DrawRgbPixels(byte[] pixels, int width, int height, double hue, PickerType pickerType) =>
        Fill(pixels, new(width, height, hue, pickerType, RgbBytesPerPixel, 0, LastColorOffset));

    /// <summary>Gets the position of a coordinate on an axis.</summary>
    /// <param name="value">The coordinate.</param>
    /// <param name="range">The coordinate at the end of the axis.</param>
    /// <param name="length">The length of the axis.</param>
    /// <returns>The distance from the start of the axis. It is zero when the axis has no range.</returns>
    internal static double GetOffset(double value, double range, double length) => range == 0D ? 0D : length * value / range;

    /// <summary>Gets the coordinate at a position on an axis.</summary>
    /// <param name="offset">The distance from the start of the axis.</param>
    /// <param name="length">The length of the axis.</param>
    /// <param name="range">The coordinate at the end of the axis.</param>
    /// <returns>The coordinate from zero to the range.</returns>
    internal static double GetCoordinate(double offset, double length, double range) =>
        length <= 0D ? 0D : MathExtensions.Clamp(offset / length, 0D, 1D) * range;

    /// <summary>Writes the color bytes of every pixel.</summary>
    /// <param name="pixels">The buffer to write.</param>
    /// <param name="square">The square and the byte order.</param>
    private static void Fill(byte[] pixels, in SquarePixels square)
    {
        var position = 0;
        var lastColumn = (double)Math.Max(1, square.Width - 1);
        var lastRow = (double)Math.Max(1, square.Height - 1);
        for (var row = 0; row < square.Height; row++)
        {
            var vertical = (square.Height - 1 - row) / lastRow;
            for (var column = 0; column < square.Width; column++)
            {
                var (red, green, blue) = square.PickerType == PickerType.HSV
                    ? ColorSpaceHelper.HsvToRgb(square.Hue, column / lastColumn, vertical)
                    : ColorSpaceHelper.HslToRgb(square.Hue, column / lastColumn, vertical);
                pixels[position + square.RedOffset] = (byte)(red * byte.MaxValue);
                pixels[position + GreenOffset] = (byte)(green * byte.MaxValue);
                pixels[position + square.BlueOffset] = (byte)(blue * byte.MaxValue);
                position += square.Stride;
            }
        }
    }

    /// <summary>A color square and the order its bytes are written in.</summary>
    /// <param name="Width">The width in pixels.</param>
    /// <param name="Height">The height in pixels.</param>
    /// <param name="Hue">The hue in degrees.</param>
    /// <param name="PickerType">The color space.</param>
    /// <param name="Stride">The bytes of one pixel.</param>
    /// <param name="RedOffset">The position of the red byte.</param>
    /// <param name="BlueOffset">The position of the blue byte.</param>
    private readonly record struct SquarePixels(int Width, int Height, double Hue, PickerType PickerType, int Stride, int RedOffset, int BlueOffset);
}
