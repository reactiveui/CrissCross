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

/// <summary>Checks what a link opens.</summary>
public sealed partial class HyperlinkButtonPropertyTests
{
    /// <summary>Only an absolute address is handed on to be opened.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Open_OnlyAnAbsoluteAddress_IsHandedOn()
    {
        List<Uri> opened = [];

        HyperlinkNavigation.Open("not an address", opened.Add);
        HyperlinkNavigation.Open("https://example.org/page", opened.Add);

        await Assert.That(string.Join(",", opened)).IsEqualTo("https://example.org/page");
    }
}
