// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using NavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItem;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NavigationViewItem = CrissCross.WinUI.UI.Controls.NavigationViewItem;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>NavigationViewItem</c>.</summary>
public sealed partial class NavigationViewItemPropertyTests
{
    /// <summary>A click outside a navigation view changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnClickAndChevronGrid_DoNothingOutsideANavigationView() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Bool,
            static (_, expanded) =>
            {
                using var item = new ProbeItem { IsExpanded = expanded };
                item.PressIt();
                return item.IsExpanded == expanded && item.Chevron is null;
            })).IsTrue();

    /// <summary>Exposes the protected members.</summary>
    private sealed class ProbeItem : NavigationViewItem
    {
        /// <summary>Gets the chevron part.</summary>
        internal object? Chevron => ChevronGrid;

        /// <summary>Clicks the item.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void PressIt() => OnClick();
    }
}
