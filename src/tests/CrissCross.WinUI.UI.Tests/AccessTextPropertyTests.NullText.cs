// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.UI.Text;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>AccessText</c> without a text and with a line under it.</summary>
public sealed partial class AccessTextPropertyTests
{
    /// <summary>A text that is set to null shows nothing and has no access key.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Text_SetToNull_ShowsNothing()
    {
        var control = new AccessText { Text = "_File" };

        control.Text = null!;

        await Assert.That($"'{control.Text}' '{control.AccessKeyText}'").IsEqualTo("'' ''");
    }

    /// <summary>The decorations of the text are read back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextDecorations_Set_IsReadBack()
    {
        var control = new AccessText { TextDecorations = TextDecorations.Strikethrough };

        await Assert.That(control.TextDecorations).IsEqualTo(TextDecorations.Strikethrough);
    }
}
