// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Markup;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Configuration;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Configuration;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Extensions;
#endif
using Border = System.Windows.Controls.Border;
using Trigger = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Configuration.Trigger;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ListenerList</c>.</summary>
public sealed class ListenerListPropertyTests
{
    /// <summary>A list with no listener answers nothing and tells nobody.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ListenerList_WithoutAListenerDoesNothing()
    {
        ListenerList<Func<ObservableCollection<FrameworkElement>>> objects = new();
        ListenerList<Func<bool>> flags = new();
        ListenerList<Action> signals = new();
        ListenerList<Action<bool>> values = new();

        signals.Tell();
        values.Tell(true);

        await Assert.That(objects.Ask()).IsNull();
        await Assert.That(flags.AskFlag()).IsNull();
    }

    /// <summary>A listener is told and asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ListenerList_WithAListenerCallsIt()
    {
        ListenerList<Action> signals = new();
        ListenerList<Action<bool>> values = new();
        var told = 0;
        var owner = new object();
        _ = signals.Add(owner, () => told++);
        _ = values.Add(owner, _ => told++);
        ListenerList<Func<bool>> flags = new();
        _ = flags.Add(owner, static () => true);

        signals.Tell();
        values.Tell(true);

        await Assert.That(told).IsEqualTo(1 + 1);
        await Assert.That(flags.AskFlag()).IsTrue();
    }
}
