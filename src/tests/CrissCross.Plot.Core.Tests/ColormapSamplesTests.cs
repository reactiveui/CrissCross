// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Colormaps;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>ColormapSamples</c>.</summary>
public sealed class ColormapSamplesTests
{
    /// <summary>A channel value whose two digits are a number and a letter.</summary>
    private const byte Low = 0x0A;

    /// <summary>A channel value whose two digits are letters.</summary>
    private const byte Middle = 0xBC;

    /// <summary>A channel value whose two digits are letters in the other case.</summary>
    private const byte High = 0xDE;

    /// <summary>Checks colors are read in the order written, in either letter case, with the spaces and line breaks between them skipped.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Decode_ReadsColorsInOrder_AndSkipsBreaks()
    {
        Color[] expected = [new(byte.MaxValue, 0, 0), new(0, byte.MaxValue, 0), new(Low, Middle, High)];

        var colors = ColormapSamples.Decode("FF0000 00FF00\r\n0abcDE"u8);

        await Assert.That(colors.SequenceEqual(expected)).IsTrue();
    }

    /// <summary>Checks digits after the last whole color are left out, and no digits give no colors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Decode_LeavesOutAnUnfinishedColor()
    {
        Color red = new(byte.MaxValue, 0, 0);

        var one = ColormapSamples.Decode("FF0000FF"u8);
        var none = ColormapSamples.Decode(default);

        await Assert.That(one.Length).IsEqualTo(1);
        await Assert.That(one[0]).IsEqualTo(red);
        await Assert.That(none.Length).IsEqualTo(0);
    }

    /// <summary>Checks a built-in colormap gives the first and last colors of its published table.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BuiltInColormap_KeepsItsPublishedEnds()
    {
        Color first = new("#D7F9D0");
        Color last = new("#122414");
        var algae = new Algae();

        await Assert.That(algae.GetColor(0)).IsEqualTo(first);
        await Assert.That(algae.GetColor(1)).IsEqualTo(last);
    }
}
