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

/// <summary>Checks the settings of <c>MessageBoxChrome</c>.</summary>
public sealed partial class MessageBoxChromePropertyTests
{
    /// <summary>Verifies TemplateButtonCommand reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateButtonCommand_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new MessageBoxChrome(),
            MessageBoxChrome.TemplateButtonCommandProperty,
            static owner => owner.TemplateButtonCommand)).IsTrue();
}
