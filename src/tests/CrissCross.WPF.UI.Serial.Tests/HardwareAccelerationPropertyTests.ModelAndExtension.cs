// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;
using CrissCross.Reactive.WPF.UI.Hardware;
using CsCheck;
using Frame = System.Windows.Controls.Frame;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Extensions;
using CrissCross.WPF.UI.Hardware;
using CsCheck;
using Frame = System.Windows.Controls.Frame;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>HardwareAcceleration</c>.</summary>
public sealed class HardwareAccelerationPropertyTests
{
    /// <summary>Verifies the rendering tier answers are ordered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HardwareAcceleration_FollowsTheTier()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Enum<RenderingTier>().Sample(
                static tier => HardwareAcceleration.IsSupported(tier) == (RenderCapability.Tier >> 16 >= (int)tier),
                iter: 10,
                threads: 1);
            return true;
        }
    }
}
