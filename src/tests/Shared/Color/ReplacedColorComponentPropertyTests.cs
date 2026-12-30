// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Extensions;
using Microsoft.UI.Xaml;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Extensions;
using Microsoft.UI.Xaml;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Extensions;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Extensions;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the rules of <c>ReplacedColorComponent</c>.</summary>
public sealed class ReplacedColorComponentPropertyTests
{
    /// <summary>A component that is none of the model's leaves the stored RGB color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToRgb_OfAnotherComponent_KeepsTheColor() =>
        await Assert.That(static () => Gen.Select(Gen.Double[0, 1], Gen.Double[0, 1], Gen.Double[0, 1], Gen.Bool, Drawn.Of).Sample(static (red, green, blue, isHsl) =>
        {
            var state = default(ColorState) with { RGB_R = red, RGB_G = green, RGB_B = blue };
            var kept = ReplacedColorComponent.ToRgb(state, isHsl, "R", 0, 0);
            var third = ReplacedColorComponent.ToRgb(state, isHsl, isHsl ? "L" : "V", 0, 0);
            return kept.Equals(new(red, green, blue)) && third.Equals(new(0D, 0D, 0D));
        })).ThrowsNothing();
}
