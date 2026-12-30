// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Windows.System;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="ContentDialogKeys"/>.</summary>
public sealed class ContentDialogKeysTests
{
    /// <summary>Enter uses a shown default button, Escape always closes, and a used key does nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ButtonFor_FollowsTheKey()
    {
        var all = new ContentDialogShownButtons(true, true, true);
        var none = new ContentDialogShownButtons(true, false, false);

        await Assert.That(ContentDialogKeys.ButtonFor(VirtualKey.Enter, false, ContentDialogButton.Primary, all))
            .IsEqualTo(ContentDialogButton.Primary);
        await Assert.That(ContentDialogKeys.ButtonFor(VirtualKey.Enter, false, ContentDialogButton.Secondary, all))
            .IsEqualTo(ContentDialogButton.Secondary);
        await Assert.That(ContentDialogKeys.ButtonFor(VirtualKey.Enter, false, ContentDialogButton.Close, none))
            .IsEqualTo(ContentDialogButton.Close);
        await Assert.That(ContentDialogKeys.ButtonFor(VirtualKey.Enter, false, ContentDialogButton.Primary, none)).IsNull();
        await Assert.That(ContentDialogKeys.ButtonFor(VirtualKey.Enter, false, ContentDialogButton.None, all)).IsNull();
        await Assert.That(ContentDialogKeys.ButtonFor(VirtualKey.Escape, false, ContentDialogButton.None, none))
            .IsEqualTo(ContentDialogButton.Close);
        await Assert.That(ContentDialogKeys.ButtonFor(VirtualKey.A, false, ContentDialogButton.Primary, all)).IsNull();
        await Assert.That(ContentDialogKeys.ButtonFor(VirtualKey.Escape, true, ContentDialogButton.Primary, all)).IsNull();
    }
}
