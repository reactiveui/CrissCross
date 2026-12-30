// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using MessageBoxAsync = CrissCross.Reactive.WinUI.UI.MessageBoxAsync;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using MessageBoxAsync = CrissCross.WinUI.UI.MessageBoxAsync;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks which handler <see cref="HandlerHosts"/> keeps and runs.</summary>
public sealed class HandlerHostsTests
{
    /// <summary>An element that registers again replaces its handler and is not taken for an older copy of itself.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Register_TheSameElementAgain_KeepsTheNewHandler()
    {
        var handlers = new HandlerList<Action>();
        var element = new Microsoft.UI.Xaml.Controls.Grid();
        var seen = string.Empty;

        HandlerHosts.Register(handlers, element, () => seen += "first");
        HandlerHosts.Register(handlers, element, () => seen += "second");
        HandlerHosts.Run(handlers);

        await Assert.That(seen).IsEqualTo("second");
    }

    /// <summary>A new element takes the place of an unshown one of the same type and name, and of no other host.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Register_ANewerElement_ReplacesOnlyItsUnshownCopy()
    {
        var handlers = new HandlerList<Action>();
        var other = new object();
        var border = new Microsoft.UI.Xaml.Controls.Border();
        var named = new MessageBoxAsync { Name = "one" };
        var older = new Microsoft.UI.Xaml.Controls.Grid();
        var newer = new Microsoft.UI.Xaml.Controls.Grid();

        HandlerHosts.Register(handlers, other, static () => { });
        HandlerHosts.Register(handlers, border, static () => { });
        HandlerHosts.Register(handlers, named, static () => { });
        HandlerHosts.Register(handlers, older, static () => { });
        HandlerHosts.Register(handlers, new MessageBoxAsync { Name = "two" }, static () => { });
        HandlerHosts.Register(handlers, newer, static () => { });

        await Assert.That(IsRegistered(handlers, other)).IsTrue();
        await Assert.That(IsRegistered(handlers, border)).IsTrue();
        await Assert.That(IsRegistered(handlers, named)).IsTrue();
        await Assert.That(IsRegistered(handlers, older)).IsFalse();
        await Assert.That(IsRegistered(handlers, newer)).IsTrue();
    }

    /// <summary>An element that is still shown keeps its handler when another one registers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Register_ANewerElement_KeepsAShownOne()
    {
        var handlers = new HandlerList<Action>();
        var shown = new Microsoft.UI.Xaml.Controls.Grid();
        var kept = false;

        await TestWindow.Show(shown, () =>
        {
            HandlerHosts.Register(handlers, shown, static () => { });
            HandlerHosts.Register(handlers, new Microsoft.UI.Xaml.Controls.Grid(), static () => { });
            kept = IsRegistered(handlers, shown);
        });

        await Assert.That(kept).IsTrue();
    }

    /// <summary>Running the handlers of a list without a host does nothing, and with one passes the value on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Run_PassesTheValueToTheFirstHost()
    {
        var actions = new HandlerList<Action>();
        var values = new HandlerList<Action<bool>>();
        var seen = string.Empty;

        HandlerHosts.Run(actions);
        HandlerHosts.Run(values, true);
        _ = values.Set(new(), value => seen += $"{value}");
        HandlerHosts.Run(values, false);

        await Assert.That(seen).IsEqualTo("False");
    }

    /// <summary>Checks whether a host has a handler.</summary>
    /// <param name="handlers">The handlers.</param>
    /// <param name="host">The host.</param>
    /// <returns>True when it has one.</returns>
    private static bool IsRegistered(HandlerList<Action> handlers, object host) =>
        handlers.Find(host, ReferenceEquals) is not null;
}
