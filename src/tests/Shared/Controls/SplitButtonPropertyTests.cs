// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Flyout = CrissCross.Reactive.WinUI.UI.Controls.Flyout;
using SplitButton = CrissCross.Reactive.WinUI.UI.Controls.SplitButton;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Flyout = CrissCross.WinUI.UI.Controls.Flyout;
using SplitButton = CrissCross.WinUI.UI.Controls.SplitButton;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>SplitButton</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class SplitButtonPropertyTests
#else
public sealed partial class SplitButtonPropertyTests
#endif
{
    /// <summary>Verifies IsDropDownOpen keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsDropDownOpen_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new SplitButton(),
            SplitButton.IsDropDownOpenProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsDropDownOpen = value,
            static owner => owner.IsDropDownOpen)).IsTrue();

    /// <summary>A cleared open state closes the split button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsDropDownOpen_WhenCleared_IsClosed()
    {
        using var split = new SplitButton { IsDropDownOpen = true };
        split.ClearValue(SplitButton.IsDropDownOpenProperty);
        await Assert.That(!split.IsDropDownOpen).IsTrue();
    }
}
