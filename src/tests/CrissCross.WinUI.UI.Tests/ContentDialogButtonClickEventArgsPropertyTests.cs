// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using ContentDialogButton = Microsoft.UI.Xaml.Controls.ContentDialogButton;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what <c>ContentDialogButtonClickEventArgs</c> does.</summary>
public sealed class ContentDialogButtonClickEventArgsPropertyTests
{
    /// <summary>A clicked button is kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Click_KeepsItsButton() =>
        await Assert.That(static () =>
            Gen.Enum<ContentDialogButton>().Sample(static button => new ContentDialogButtonClickEventArgs { Button = button }.Button == button)).ThrowsNothing();
}
