// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Extensions;
#else
using CrissCross.Avalonia.UI.Extensions;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the color helpers.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class ColorExtensionsTests
{
    /// <summary>The opacity of a half transparent brush.</summary>
    private const double HalfOpacity = 0.5D;

    /// <summary>A percentage that makes a color stronger.</summary>
    private const float Raise = 10F;

    /// <summary>A percentage that makes a color weaker.</summary>
    private const float Lower = -10F;

    /// <summary>Checks a color makes brushes and text, and can be adjusted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Color_IsConvertedAndAdjusted()
    {
        var color = Colors.CornflowerBlue;

        await Assert.That(color.ToBrush().Color).IsEqualTo(color);
        await Assert.That(color.ToBrush(HalfOpacity).Opacity).IsEqualTo(HalfOpacity);
        await Assert.That(color.ToHexWithoutAlpha()).IsEqualTo("#6495ED");
        await Assert.That(ColorExtensions.FromHex("#FF6495ED")).IsEqualTo(Colors.CornflowerBlue);
        await Assert.That(ColorExtensions.FromHex("invalid")).IsNull();
        await Assert.That(color.UpdateBrightness(Raise)).IsNotEqualTo(color);
        await Assert.That(color.UpdateLuminance(Lower)).IsNotEqualTo(color);
        await Assert.That(color.UpdateSaturation(Raise)).IsNotEqualTo(color);
    }
}
