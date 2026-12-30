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

/// <summary>Checks the rules of <c>AdjustedColor</c>.</summary>
public sealed class AdjustedColorPropertyTests
{
    /// <summary>Each channel is brought into a byte.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task From_ClampsEachChannel() =>
        await Assert.That(static () => Gen.Select(Gen.Byte, Gen.Int[-500, 500], Gen.Int[-500, 500], Gen.Int[-500, 500], Drawn.Of).Sample(static (alpha, red, green, blue) =>
        {
            var color = AdjustedColor.From(alpha, new(red, green, blue));
            return color.A == alpha && color.R == Math.Clamp(red, 0, byte.MaxValue) && color.G == Math.Clamp(green, 0, byte.MaxValue) && color.B == Math.Clamp(blue, 0, byte.MaxValue);
        })).ThrowsNothing();
}
