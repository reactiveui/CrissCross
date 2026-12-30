// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Controls;
using Windows.System;
#if REACTIVE_SHIM
using ContentDialog = CrissCross.Reactive.WinUI.UI.Controls.ContentDialog;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ContentDialog = CrissCross.WinUI.UI.Controls.ContentDialog;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>ContentDialog</c>.</summary>
public sealed partial class ContentDialogPropertyTests
{
    /// <summary>Escape presses the close button unless the key was used, and other keys press nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HandleKey_PressesTheCloseButtonForEscape() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of),
            static (_, input) =>
            {
                var (escape, handled) = input;
                var dialog = new ContentDialog();
                return ContentDialog.HandleKey(dialog, escape ? VirtualKey.Escape : VirtualKey.A, handled) == (escape && !handled);
            })).IsTrue();
}
