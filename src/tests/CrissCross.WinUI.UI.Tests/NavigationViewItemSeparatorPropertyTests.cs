// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using NavigationViewItemSeparator = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItemSeparator;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NavigationViewItemSeparator = CrissCross.WinUI.UI.Controls.NavigationViewItemSeparator;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of a new <see cref="NavigationViewItemSeparator"/>.</summary>
public sealed class NavigationViewItemSeparatorPropertyTests
{
    /// <summary>A new control of any width gets the template of its default style when it is shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_GivesTheControlItsDefaultTemplate() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Int[40, 400],
            static (panel, width) =>
            {
                var control = new NavigationViewItemSeparator { Width = width };
                return ShownSamples.Place(panel, control) && !control.IsTabStop;
            })).IsTrue();
}
