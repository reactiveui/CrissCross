// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using InfoBar = CrissCross.Reactive.WinUI.UI.Controls.InfoBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using InfoBar = CrissCross.WinUI.UI.Controls.InfoBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>InfoBar</c>.</summary>
public sealed partial class InfoBarPropertyTests
{
    /// <summary>Verifies TemplateButtonCommand reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateButtonCommand_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new InfoBar(),
            InfoBar.TemplateButtonCommandProperty,
            static owner => owner.TemplateButtonCommand)).IsTrue();
}
