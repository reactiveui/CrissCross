// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that <c>AppBarMixins</c> removes the handlers of an object that no window shows.</summary>
/// <remarks>The handlers are kept for the whole app, so these tests run one at a time.</remarks>
public sealed partial class AppBarMixinsTests
{
    /// <summary>An app bar host with no window is shown until it stops listening.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task StopAppBarListeners_RemovesTheHandlers()
    {
        var host = new Host();
        var requester = new Requester();
        var calls = 0;

        // The oldest listener answers, and an app bar that no window shows keeps its own. Only a window, which forgets its
        // listeners when it closes, also offers a main menu.
        host.MainMenuListener(() =>
        {
            calls++;
            return [];
        });

        _ = requester.MainMenu();
        host.StopAppBarListeners();
        _ = requester.MainMenu();

        await Assert.That(calls).IsEqualTo(1);
    }

    /// <summary>A view model that asks for messages and the app bar.</summary>
    private sealed class Requester : ICanShowMessages, IControlAppBar
    {
        /// <inheritdoc />
        public string Owner => nameof(Host);

        /// <inheritdoc />
        public bool AppBarIsSticky => false;
    }

    /// <summary>A host that is not an element.</summary>
    private sealed class Host : IHaveAppBar
    {
        /// <inheritdoc />
        public bool AppBarIsSticky => false;
    }
}
