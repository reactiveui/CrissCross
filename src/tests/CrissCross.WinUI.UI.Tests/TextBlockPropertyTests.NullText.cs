// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.Controls.TextBlock;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.Controls.TextBlock;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>TextBlock</c> without a text.</summary>
public sealed partial class TextBlockPropertyTests
{
    /// <summary>A text that is set to null shows nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Text_SetToNull_ShowsNothing()
    {
        var control = new Subject { Text = "shown" };

        control.Text = null!;

        await Assert.That(control.Text).IsEqualTo(string.Empty);
    }
}
