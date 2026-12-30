// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>MessageBoxAsync</c>.</summary>
public sealed partial class MessageBoxAsyncPropertyTests
{
    /// <summary>Verifies Message reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Message_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new MessageBoxAsync(),
            MessageBoxAsync.MessageProperty,
            static owner => owner.Message)).IsTrue();

    /// <summary>Verifies Title reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new MessageBoxAsync(),
            MessageBoxAsync.TitleProperty,
            static owner => owner.Title)).IsTrue();
}
