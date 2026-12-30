// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using ContentDialog = CrissCross.Reactive.WinUI.UI.Controls.ContentDialog;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using ContentDialog = CrissCross.WinUI.UI.Controls.ContentDialog;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>ContentDialog</c>.</summary>
public sealed partial class ContentDialogPropertyTests
{
    /// <summary>Verifies DialogHeight reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DialogHeight_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new ContentDialog(),
            ContentDialog.DialogHeightProperty,
            static owner => owner.DialogHeight)).IsTrue();

    /// <summary>Verifies DialogWidth reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DialogWidth_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new ContentDialog(),
            ContentDialog.DialogWidthProperty,
            static owner => owner.DialogWidth)).IsTrue();
}
