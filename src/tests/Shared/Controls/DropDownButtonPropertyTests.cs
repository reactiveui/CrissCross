// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using DropDownButton = CrissCross.Reactive.WinUI.UI.Controls.DropDownButton;
using Flyout = CrissCross.Reactive.WinUI.UI.Controls.Flyout;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using DropDownButton = CrissCross.WinUI.UI.Controls.DropDownButton;
using Flyout = CrissCross.WinUI.UI.Controls.Flyout;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>DropDownButton</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class DropDownButtonPropertyTests
#else
public sealed partial class DropDownButtonPropertyTests
#endif
{
    /// <summary>Verifies IsDropDownOpen keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsDropDownOpen_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new DropDownButton(),
            DropDownButton.IsDropDownOpenProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsDropDownOpen = value,
            static owner => owner.IsDropDownOpen)).IsTrue();

    /// <summary>A cleared open state closes the drop down.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsDropDownOpen_WhenCleared_IsClosed()
    {
        var drop = new DropDownButton { IsDropDownOpen = true };
        drop.ClearValue(DropDownButton.IsDropDownOpenProperty);
        await Assert.That(!drop.IsDropDownOpen).IsTrue();
    }
}
