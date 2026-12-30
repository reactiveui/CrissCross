// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Extensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Extensions;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Extensions;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Extensions;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the range check and the channel limits of <c>AdjustedColor</c>.</summary>
public sealed class AdjustedColorTests
{
    /// <summary>Each channel is limited to a byte and the opacity is kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task From_AnyChannels_LimitsThemToBytes()
    {
        const int farthest = 600;
        var channel = Gen.Int[-farthest, farthest];
        Gen.Select(Gen.Byte, channel, channel, channel, Drawn.Of).Sample(static (alpha, red, green, blue) =>
        {
            var color = AdjustedColor.From(alpha, new(red, green, blue));
            return color.A == alpha && color.R == Limit(red) && color.G == Limit(green) && color.B == Limit(blue);
        });

        await Task.CompletedTask;
    }

    /// <summary>Limits a channel the plain way.</summary>
    /// <param name="value">The channel.</param>
    /// <returns>The nearest byte value.</returns>
    private static int Limit(int value)
    {
        if (value < byte.MinValue)
        {
            return byte.MinValue;
        }

        return value > byte.MaxValue ? byte.MaxValue : value;
    }
}
