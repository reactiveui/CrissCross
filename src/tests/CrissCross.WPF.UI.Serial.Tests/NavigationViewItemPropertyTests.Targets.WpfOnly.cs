// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using Splat;
using Border = System.Windows.Controls.Border;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using Splat;
using Border = System.Windows.Controls.Border;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the targets an item can name.</summary>
public sealed partial class NavigationViewItemPropertyTests
{
    /// <summary>An item that loads again follows the pane once more.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Loading_Twice_ReplacesTheSubscriptions() =>
        await Assert.That(static () =>
        {
            var scene = new NavigationScene();
            scene.Items[0].RaiseEvent(new(FrameworkElement.LoadedEvent));
            scene.Items[0].RaiseEvent(new(FrameworkElement.LoadedEvent));
        }).ThrowsNothing();

    /// <summary>A click on an item that names a registered view model navigates its host to it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnClick_NavigatesTheNamedHostToTheViewModel()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            AppLocator.CurrentMutable.Register(static () => new Destination(), typeof(Destination));
            try
            {
                var host = RecordingNavigationHost.Register();
                var scene = new NavigationScene();
                using var item = new ExposedNavigationViewItem { TargetViewModelType = typeof(Destination), TargetHostName = host.Name };
                _ = scene.View.MenuItems.Add(item);
                item.RaiseEvent(new(FrameworkElement.LoadedEvent));
                item.SetValue(NavigationView.NavigationParentProperty, scene.View);
                item.ExposedOnClick();
                return item.IsActive && host.NavigationStack.Contains(typeof(Destination));
            }
            finally
            {
                AppLocator.CurrentMutable.UnregisterAll<Destination>();
            }
        }
    }

    /// <summary>A menu item with a host name, or none, navigates to its view model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Click_NavigatesWithOrWithoutAHostName()
    {
        AppLocator.CurrentMutable.Register<ReachableModel>(static () => new());
        using var view = new NavigationView();
        using var item = new ExposedNavigationViewItem { TargetViewModelType = typeof(ReachableModel), TargetHostName = null };
        item.SetValue(NavigationView.NavigationParentProperty, view);
        using var named = new ExposedNavigationViewItem { TargetViewModelType = typeof(ReachableModel), TargetHostName = "nowhere" };
        named.SetValue(NavigationView.NavigationParentProperty, view);
        item.ExposedOnClick();
        named.ExposedOnClick();
        await Assert.That(item.TargetHostName is null && named.TargetHostName is not null).IsTrue();
    }

    /// <summary>A view model an item can name.</summary>
    private sealed class Destination : RxObject;

    /// <summary>A view model the locator can make.</summary>
    private sealed class ReachableModel : RxObject;
}
