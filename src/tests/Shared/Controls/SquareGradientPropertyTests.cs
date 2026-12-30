// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the rules of <c>SquareGradient</c>.</summary>
public sealed class SquareGradientPropertyTests
{
    /// <summary>How far a coordinate may move in a round trip.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>One more than the longest side of a generated picture.</summary>
    private const int Sides = 8;

    /// <summary>The position of the last color byte of a pixel.</summary>
    private const int LastColor = 2;

    /// <summary>A value's offset leads back to the value, within the range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Offsets_RoundTrip() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, 100], Gen.Int[1, 100], Gen.Int[1, 500], Drawn.Of).Sample(static (value, range, length) =>
        {
            var expected = Math.Min(value, range);
            var offset = SquareGradient.GetOffset(expected, range, length);
            return Math.Abs(SquareGradient.GetCoordinate(offset, length, range) - expected) < Tolerance
                && SquareGradient.CreatePixels(value % Sides, range % Sides, value, PickerType.HSV).Length == value % Sides * (range % Sides) * SquareGradient.BytesPerPixel;
        })).ThrowsNothing();

    /// <summary>Both byte orders give each pixel the same color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ByteOrders_GiveTheSameColors() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, Sides], Gen.Int[0, Sides], Gen.Double[0D, 360D], Gen.Bool, Drawn.Of).Sample(
            static (width, height, hue, lightness) =>
            {
                var type = lightness ? PickerType.HSL : PickerType.HSV;
                var blueFirst = SquareGradient.CreatePixels(width, height, hue, type);
                var redFirst = SquareGradient.CreateRgbPixels(width, height, hue, type);
                for (var pixel = 0; pixel < width * height; pixel++)
                {
                    var blue = pixel * SquareGradient.BytesPerPixel;
                    var red = pixel * SquareGradient.RgbBytesPerPixel;
                    if (blueFirst[blue] != redFirst[red + LastColor] || blueFirst[blue + 1] != redFirst[red + 1] || blueFirst[blue + LastColor] != redFirst[red])
                    {
                        return false;
                    }
                }

                return redFirst.Length == width * height * SquareGradient.RgbBytesPerPixel;
            })).ThrowsNothing();
}
