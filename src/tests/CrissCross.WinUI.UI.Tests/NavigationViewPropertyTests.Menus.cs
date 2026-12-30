// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.Controls.NavigationView;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the menus of <c>NavigationView</c>.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>Every change of the pane closes the menus of the items.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CloseNavigationViewItemMenus_FollowsEachChangeOfThePane() =>
        await Assert.That(await UiProperty.Sample(
            static () => new MenuProbe(),
            Gen.Bool.Array[1, 8],
            static (view, states) =>
            {
                foreach (var open in states)
                {
                    var before = view.Closings;
                    var changes = view.IsPaneOpen != open;
                    view.IsPaneOpen = open;
                    if ((view.Closings > before) != changes)
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();

    /// <summary>Counts the closings.</summary>
    private sealed class MenuProbe : Subject
    {
        /// <summary>Gets the number of closings.</summary>
        internal int Closings { get; private set; }

        /// <inheritdoc/>
        protected override void CloseNavigationViewItemMenus()
        {
            Closings++;
            base.CloseNavigationViewItemMenus();
        }
    }
}
