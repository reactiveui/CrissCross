// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI;
using TUnit.Core.Executors;

namespace CrissCross.WinUI.Plot.Tests;

/// <summary>Tests for <see cref="Brushes"/>.</summary>
[TestExecutor<WinUiTestExecutor>]
public sealed class BrushesTests
{
    /// <summary>The alpha of the sample color.</summary>
    private const byte Alpha = 0x80;

    /// <summary>The red of the sample color.</summary>
    private const byte Red = 0x11;

    /// <summary>The green of the sample color.</summary>
    private const byte Green = 0x22;

    /// <summary>The blue of the sample color.</summary>
    private const byte Blue = 0x33;

    /// <summary>Checks each named brush has the color its name says.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NamedBrushes_HaveTheirColors()
    {
        await Assert.That(Brushes.White.Color).IsEqualTo(Colors.White);
        await Assert.That(Brushes.LightGray.Color).IsEqualTo(Colors.LightGray);
        await Assert.That(Brushes.Gray.Color).IsEqualTo(Colors.Gray);
        await Assert.That(Brushes.OrangeRed.Color).IsEqualTo(Colors.OrangeRed);
        await Assert.That(ReferenceEquals(Brushes.White, Brushes.White)).IsFalse();
    }

    /// <summary>Checks a plot color keeps its channels in order when it becomes a WinUI color, a brush and text again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlotColors_KeepTheirChannels()
    {
        var expected = Windows.UI.Color.FromArgb(Alpha, Red, Green, Blue);
        var text = Brushes.ToHex(expected);

        await Assert.That(Brushes.ToColor(text)).IsEqualTo(expected);
        await Assert.That(Brushes.Of(text).Color).IsEqualTo(expected);
        await Assert.That(Brushes.ToColor("Red")).IsEqualTo(Colors.Red);
    }
}
