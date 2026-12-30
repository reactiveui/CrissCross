// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="AppBar"/>.</summary>
public sealed class AppBarTests
{
    /// <summary>Only a right click opens a closed bar.</summary>
    /// <param name="isVisible">Whether the bar is open.</param>
    /// <param name="isRightButton">Whether the right button is pressed.</param>
    /// <param name="expected">Whether the bar opens.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false, true, true)]
    [Arguments(false, false, false)]
    [Arguments(true, true, false)]
    [Arguments(true, false, false)]
    public async Task Opens_NeedsARightClick(bool isVisible, bool isRightButton, bool expected) =>
        await Assert.That(AppBar.Opens(isVisible, isRightButton)).IsEqualTo(expected);

    /// <summary>Any other click closes an open bar that is not sticky.</summary>
    /// <param name="isVisible">Whether the bar is open.</param>
    /// <param name="isRightButton">Whether the right button is pressed.</param>
    /// <param name="isSticky">Whether the bar stays open.</param>
    /// <param name="expected">Whether the bar closes.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true, false, false, true)]
    [Arguments(true, false, true, false)]
    [Arguments(true, true, false, false)]
    [Arguments(false, false, false, false)]
    public async Task Closes_KeepsAStickyBar(bool isVisible, bool isRightButton, bool isSticky, bool expected) =>
        await Assert.That(AppBar.Closes(isVisible, isRightButton, isSticky)).IsEqualTo(expected);

    /// <summary>A right press outside the bar opens it and a left press closes it, unless the bar is off or under the pointer.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task HandleRootPress_FollowsTheButtonAndThePointer()
    {
        var seen = string.Empty;
        var appBar = new AppBar();
        await TestWindow.Show(appBar, () =>
        {
            List<string> states = [];
            void Note() => states.Add(BarState(appBar));
            AppBar.HandleRootPress(appBar, true);
            Note();
            AppBar.SetPointerOver(appBar, true);
            AppBar.HandleRootPress(appBar, false);
            Note();
            AppBar.SetPointerOver(appBar, false);
            AppBar.HandleRootPress(appBar, false);
            Note();
            AppBar.HandleRootPress(appBar, true);
            appBar.AppBarEnabled = false;
            Note();
            AppBar.HandleRootPress(appBar, true);
            appBar.AppBarEnabled = true;
            Note();
            seen = string.Join(" ", states);
            return Task.CompletedTask;
        });

        await Assert.That(seen).IsEqualTo("Shown Shown Hidden Hidden Hidden");
    }

    /// <summary>Gets the state of the bar.</summary>
    /// <param name="appBar">The app bar.</param>
    /// <returns>The name of the state.</returns>
    private static string BarState(AppBar appBar) =>
        VisualStateManager.GetVisualStateGroups((FrameworkElement)VisualTreeHelper.GetChild(appBar, 0))[0].CurrentState?.Name ?? string.Empty;
}
