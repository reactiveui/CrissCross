// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !PLOT_MAUI
using CsCheck;

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>Checks the color of a series.</summary>
public sealed class ChartObjectsPropertyTests
{
    /// <summary>The longest color text tried.</summary>
    private const int LongestColorText = 8;

    /// <summary>Verifies that a series color is read as a color name or code.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ParseSeriesColor_ResolvesNamesAndCodes()
    {
        Gen.OneOf(Gen.OneOf("Red", "blue", "#102030", "102030", string.Empty), Gen.String[Gen.Char.AlphaNumeric, 0, LongestColorText])
            .Sample(static text => ChartObjects.ParseSeriesColor(text).Equals(ColorNames.Resolve(text)));
        await Assert.That(ChartObjects.ParseSeriesColor("nonsense")).IsEqualTo(ColorNames.Resolve(ColorNames.Fallback));
    }
}
#endif
