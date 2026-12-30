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

/// <summary>Checks which addresses a hyperlink opens. An address it accepts starts another program, so none is given.</summary>
public sealed class HyperlinkNavigationTests
{
    /// <summary>An address that is not absolute is ignored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Open_RelativeAddress_DoesNothing() =>
        await Assert.That(static () => HyperlinkNavigation.Open("relative/page")).ThrowsNothing();
}
