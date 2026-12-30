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

/// <summary>Checks <c>Trigger</c>.</summary>
public sealed class TriggerPropertyTests
{
    /// <summary>A subscription made through a typed accessor is removed when disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Trigger_DisposingATypedSubscriptionRemovesIt()
    {
        var model = new TrackedModel();
        var trigger = new Trigger(
            nameof(TrackedModel.Changed),
            TrackedEventAccessor.Create<TrackedModel>(nameof(TrackedModel.Changed), TrackedModel.OnChanged).Subscribe);

        var subscription = trigger.SubscribeDisposable(model, static () => { });
        subscription.Dispose();

        await Assert.That(model.ChangedSubscribers).IsEqualTo(0);
    }
}
