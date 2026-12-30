// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using AppBarMixins = CrissCross.Reactive.WinUI.UI.AppBarMixins;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using AppBarMixins = CrissCross.WinUI.UI.AppBarMixins;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>AppBarMixins</c>.</summary>
public sealed class AppBarMixinsPropertyTests
{
    /// <summary>The listeners of a host answer until it stops listening, however many it registered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StopAppBarListeners_RemovesTheHandlersOfTheHost() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Int[1, 4],
            static (state, registrations) =>
            {
                var host = new BarHost();
                var requester = new BarRequester();
                var calls = 0;
                for (var index = 0; index < registrations; index++)
                {
                    host.MainMenuListener(() =>
                    {
                        calls++;
                        return new System.Collections.ObjectModel.ObservableCollection<Microsoft.UI.Xaml.FrameworkElement>();
                    });
                }

                _ = requester.MainMenu();
                var answered = calls;
                host.StopAppBarListeners();
                _ = requester.MainMenu();
                return answered == 1 && calls == 1;
            })).IsTrue();

    /// <summary>A host of an app bar.</summary>
    private sealed class BarHost : IHaveAppBar
    {
        /// <inheritdoc/>
        public bool AppBarIsSticky => false;
    }

    /// <summary>A requester of an app bar.</summary>
    private sealed class BarRequester : ICanShowMessages, IControlAppBar
    {
        /// <inheritdoc/>
        public string Owner => "bar";

        /// <inheritdoc/>
        public bool AppBarIsSticky => false;
    }
}
