// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Takes both sides of the choices in <c>Anchor</c>.</summary>
public sealed partial class AnchorPropertyTests
{
    /// <summary>An address set to nothing reads as empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateUri_SetToNothing_ReadsAsEmpty()
    {
        Anchor anchor = new() { NavigateUri = "page" };
        var held = anchor.NavigateUri;
        anchor.SetValue(Anchor.NavigateUriProperty, null);
        await Assert.That(held == "page" && anchor.NavigateUri.Length == 0).IsTrue();
    }
}
