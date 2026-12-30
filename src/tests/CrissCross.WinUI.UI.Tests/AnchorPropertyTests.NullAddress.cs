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

/// <summary>Checks an <c>Anchor</c> without an address.</summary>
public sealed partial class AnchorPropertyTests
{
    /// <summary>An address that is set to null reads as empty text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateUri_SetToNull_ReadsAsEmpty()
    {
        var anchor = new Anchor { NavigateUri = null! };

        await Assert.That(anchor.NavigateUri).IsEqualTo(string.Empty);
    }
}
