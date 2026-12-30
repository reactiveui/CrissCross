// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of hosting navigation in a user control.</summary>
public sealed class NavigationUserControlsPropertyTests
{
    /// <summary>Changing whether going back is enabled reaches the frame.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateBackIsEnabled_ReachesTheFrame()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            NavigationUserControl control = new() { Name = "host" };
            control.NavigateBackIsEnabled = false;
            NavigationUserControls.EnsureHost(control, control);
            Gen.Bool.Sample(
                enabled =>
                {
                    control.NavigateBackIsEnabled = enabled;
                    return control.NavigationFrame!.NavigateBackIsEnabled == enabled;
                },
                threads: 1);
            return true;
        }
    }
}
