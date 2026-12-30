// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>AlarmBanner</c>.</summary>
public sealed partial class AlarmBannerPropertyTests
{
    /// <summary>Verifies AcknowledgeCommand reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AcknowledgeCommand_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new AlarmBanner(),
            AlarmBanner.AcknowledgeCommandProperty,
            static owner => owner.AcknowledgeCommand)).IsTrue();

    /// <summary>Verifies CloseCommand reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CloseCommand_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new AlarmBanner(),
            AlarmBanner.CloseCommandProperty,
            static owner => owner.CloseCommand)).IsTrue();
}
