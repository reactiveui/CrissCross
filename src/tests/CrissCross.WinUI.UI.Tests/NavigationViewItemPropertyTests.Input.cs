// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how <c>NavigationViewItem</c> treats a press without event data.</summary>
public sealed partial class NavigationViewItemPropertyTests
{
    /// <summary>A press without event data is refused, whether or not the item is enabled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnPointerPressed_WithoutEventData_IsRefused() =>
        await Assert.That(await UiProperty.Sample(
            static () => new PressProbe(),
            Gen.Bool,
            static (probe, isEnabled) =>
            {
                probe.IsEnabled = isEnabled;
                return probe.IsRefused();
            })).IsTrue();

    /// <summary>Sends a press that has no event data.</summary>
    private sealed class PressProbe : NavigationViewItem
    {
        /// <summary>Sends the press.</summary>
        /// <returns>True when it is refused.</returns>
        internal bool IsRefused()
        {
            try
            {
                OnPointerPressed(null!);
                return false;
            }
            catch (ArgumentNullException)
            {
                return true;
            }
        }
    }
}
