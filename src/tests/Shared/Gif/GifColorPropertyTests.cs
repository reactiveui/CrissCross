// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls.Decoding;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls.Decoding;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of a GIF color.</summary>
public sealed class GifColorPropertyTests
{
    /// <summary>Verifies the parts, equality and hexadecimal text of a color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Record_KeepsItsChannels()
    {
        Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Drawn.Of).Sample(static (r, g, b) =>
        {
            var color = new GifColor(r, g, b);
            var same = new GifColor(r, g, b);
            var other = new GifColor((byte)(r + 1), g, b);
            var (red, green, blue) = color;
            var text = color.ToString();
            return color.R == r && color.G == g && color.B == b
                && red == r && green == g && blue == b
                && color == same && color != other && color.Equals(same) && color.Equals((object)same)
                && color.GetHashCode() == same.GetHashCode()
                && int.Parse(text.AsSpan(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture) == ((r << 16) | (g << 8) | b);
        });
        await Task.CompletedTask;
    }
}
