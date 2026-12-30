// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks clicking an anchor.</summary>
public sealed partial class AnchorPropertyTests
{
    /// <summary>Clicking an anchor without an address opens nothing and still raises the click.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnClick_WithoutAnAddress_OnlyRaisesTheClick()
    {
        Clickable anchor = new();
        var clicks = 0;
        anchor.Click += (_, _) => clicks++;
        anchor.Press();
        await Assert.That(clicks).IsEqualTo(1);
        await Assert.That(anchor.NavigateUri.Length).IsEqualTo(0);
    }

    /// <summary>An anchor the test can click.</summary>
    private sealed class Clickable : Anchor
    {
        /// <summary>Clicks the anchor.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Press() => OnClick();
    }
}
