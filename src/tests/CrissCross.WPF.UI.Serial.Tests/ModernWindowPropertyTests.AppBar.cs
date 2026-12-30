// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Windows.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the app bar requests, which reach the first window of the process that listens.</summary>
public sealed partial class ModernWindowPropertyTests
{
    /// <summary>Verifies the app bar requests reach the window, and a disabled bar keeps its stickiness.</summary>
    /// <param name="enabled">Whether the bar is enabled.</param>
    /// <param name="expected">The stickiness, whether the menu is offered and the owner name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false, "False True asked")]
    [Arguments(true, "True True asked")]
    public async Task AppBarRequests_ReachTheWindow(bool enabled, string expected)
    {
        // Requests reach the first window still listening, so those other tests left open stop first.
        foreach (System.Windows.Window other in System.Windows.Application.Current.Windows)
        {
            (other as IHaveAppBar)?.StopAppBarListeners();
        }

        var window = new ModernWindow { Name = "asked", AppBarEnabled = enabled };
        var requests = new Requests();
        try
        {
            _ = window.ApplyTemplate();
            window.OnApplyTemplate();
            requests.ShowAppBar(true);
            window.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, new OffscreenSource(), 0, Key.Z) { RoutedEvent = Keyboard.PreviewKeyDownEvent });
            await Assert.That($"{window.AppBarIsSticky} {requests.MainMenu() is not null} {((ICanShowMessages)window).Owner}").IsEqualTo(expected);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Something that asks the window on screen about its app bar.</summary>
    [DebuggerDisplay("Requests")]
    private sealed class Requests : IControlAppBar
    {
        /// <inheritdoc/>
        public bool AppBarIsSticky => false;
    }
}
