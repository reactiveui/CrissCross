// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Tests the exact color equality and hashing contract.</summary>
public partial class ColorStateTests
{
    /// <summary>The sample channel value.</summary>
    private const double SampleChannel = 0.5D;

    /// <summary>The difference used to verify exact channel equality.</summary>
    private const double ChannelDifference = 1E-11;

    /// <summary>Verifies nearby channel values retain distinct value identities.</summary>
    /// <returns>A task representing the asynchronous assertion.</returns>
    [Test]
    public async Task Equals_NearbyChannels_RemainsExact()
    {
        ColorState left = new(new(SampleChannel, 0D, 0D), 1D, new(0D, 0D, 0D), new(0D, 0D, 0D));
        ColorState right = new(new(SampleChannel + ChannelDifference, 0D, 0D), 1D, new(0D, 0D, 0D), new(0D, 0D, 0D));

        await Assert.That(left.Equals(right)).IsFalse();
    }

    /// <summary>Verifies NaN channels and signed zero preserve double value equality.</summary>
    /// <returns>A task representing the asynchronous assertion.</returns>
    [Test]
    public async Task Equals_NaNAndSignedZero_PreservesHashContract()
    {
        ColorState left = new(new(double.NaN, 0D, 0D), 1D, new(0D, 0D, 0D), new(0D, 0D, 0D));
        ColorState right = new(new(double.NaN, -0D, 0D), 1D, new(0D, 0D, 0D), new(0D, 0D, 0D));

        await Assert.That(left.Equals(right)).IsTrue();
        await Assert.That(left.GetHashCode()).IsEqualTo(right.GetHashCode());
    }
}
