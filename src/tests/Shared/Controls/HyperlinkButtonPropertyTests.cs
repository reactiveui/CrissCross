// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using HyperlinkButton = CrissCross.Reactive.WinUI.UI.Controls.HyperlinkButton;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using HyperlinkButton = CrissCross.WinUI.UI.Controls.HyperlinkButton;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>HyperlinkButton</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class HyperlinkButtonPropertyTests
#else
public sealed partial class HyperlinkButtonPropertyTests
#endif
{
    /// <summary>Verifies NavigateUri keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateUri_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new HyperlinkButton(),
            HyperlinkButton.NavigateUriProperty,
            UiValues.Text,
            static (owner, value) => owner.NavigateUri = value,
            static owner => owner.NavigateUri)).IsTrue();

    /// <summary>An address set to nothing reads as empty text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateUri_SetToNothing_ReadsAsEmpty()
    {
        var link = new HyperlinkButton();
        link.SetValue(HyperlinkButton.NavigateUriProperty, null);
        await Assert.That(link.NavigateUri.Length == 0).IsTrue();
    }
}
