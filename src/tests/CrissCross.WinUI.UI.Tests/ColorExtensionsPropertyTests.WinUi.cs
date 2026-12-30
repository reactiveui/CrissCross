// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Extensions;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#else
using CrissCross.WinUI.UI.Extensions;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#endif

/// <summary>The checks of the color extensions that need WinUI.</summary>
public sealed partial class ColorExtensionsPropertyTests
{
    /// <summary>The largest error of an opacity the renderer keeps in single precision.</summary>
    private const double OpacityError = 1e-6;

    /// <summary>Verifies a brush has the color it was made from, and the opacity it was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToBrush_KeepsTheColor() =>
        await Assert.That(await UiProperty.Sample(
            static () => 0,
            Gen.Select(AnyColor, Gen.Double[0D, 1D], Drawn.Of),
            static (_, value) =>
            {
                var (color, opacity) = value;
                return color.ToBrush().Color == color
                    && color.ToBrush(opacity) is { } brush
                    && brush.Color == color
                    && Math.Abs(brush.Opacity - opacity) <= OpacityError;
            })).IsTrue();
}
