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

/// <summary>Checks the members of <c>BusyOverlay</c>.</summary>
public sealed class BusyOverlayPropertyTests
{
    /// <summary>A title shown by a snackbar or a busy overlay.</summary>
    private const string Heading = "title";

    /// <summary>Verifies Operation keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Operation_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BusyOverlay(),
            BusyOverlay.OperationProperty,
            ObjectValues.Operations,
            static (owner, value) => owner.Operation = value,
            static owner => owner.Operation)).IsTrue();

    /// <summary>Verifies IsBusy keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsBusy_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BusyOverlay(),
            BusyOverlay.IsBusyProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsBusy = value,
            static owner => owner.IsBusy)).IsTrue();

    /// <summary>A busy overlay accepts an operation set to nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Operation_AcceptsNothing()
    {
        var busy = new BusyOverlay();
        busy.SetValue(BusyOverlay.OperationProperty, null);
        await Assert.That(!busy.IsBusy).IsTrue();
    }

    /// <summary>Busy and drop down controls follow a value set and then unset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Operation_WhenRemoved_EndsTheBusyState()
    {
        var busy = new BusyOverlay { Operation = new(Heading) };
        var during = busy.IsBusy;
        busy.Operation = null;
        await Assert.That(during && !busy.IsBusy).IsTrue();
    }
}
