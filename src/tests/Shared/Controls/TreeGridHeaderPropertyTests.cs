// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>TreeGridHeader</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class TreeGridHeaderPropertyTests
#else
public sealed partial class TreeGridHeaderPropertyTests
#endif
{
    /// <summary>Verifies Title keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TreeGridHeader(),
            TreeGridHeader.TitleProperty,
            UiValues.Text,
            static (owner, value) => owner.Title = value,
            static owner => owner.Title)).IsTrue();

    /// <summary>Verifies Group keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Group_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TreeGridHeader(),
            TreeGridHeader.GroupProperty,
            UiValues.Text,
            static (owner, value) => owner.Group = value,
            static owner => owner.Group)).IsTrue();
}
