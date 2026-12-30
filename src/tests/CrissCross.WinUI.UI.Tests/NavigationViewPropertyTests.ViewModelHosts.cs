// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat;

#if REACTIVE_SHIM
using CrissCross.Reactive;
using NavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItem;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NavigationViewItem = CrissCross.WinUI.UI.Controls.NavigationViewItem;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what an item does when its view model or its host cannot be had.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>A view model that cannot be created because of the state of the application leaves the view as it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_AViewModelThatCannotBeCreated_DoesNothing()
    {
        AppLocator.CurrentMutable.Register(static () => Fail<UnreadyViewModel>(new InvalidOperationException("Not ready.")));
        var scene = new Scene();
        var item = new NavigationViewItem { Content = "Unready", TargetViewModelType = typeof(UnreadyViewModel) };
        _ = scene.View.MenuItems.Add(item);

        var went = scene.View.Navigate(item.Id);

        await Assert.That(went).IsFalse();
        await Assert.That(scene.View.SelectedItem).IsNull();
    }

    /// <summary>Any other fault of a view model reaches the caller.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_AViewModelThatFails_Throws()
    {
        AppLocator.CurrentMutable.Register(static () => Fail<BrokenViewModel>(new NotSupportedException("Broken.")));
        var scene = new Scene();
        var item = new NavigationViewItem { Content = "Broken", TargetViewModelType = typeof(BrokenViewModel) };
        _ = scene.View.MenuItems.Add(item);

        await Assert.That(() => scene.View.Navigate(item.Id)).Throws<NotSupportedException>();
    }

    /// <summary>An item without a host name asks for the default host, and is selected only when a host took the request.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_AViewModelItemWithoutAHostName_SelectsOnlyWhenAHostTookIt()
    {
        AppLocator.CurrentMutable.RegisterConstant(new UnnamedHostViewModel());
        var scene = new Scene();
        var item = new NavigationViewItem { Content = "Unnamed", TargetViewModelType = typeof(UnnamedHostViewModel), TargetHostName = null };
        _ = scene.View.MenuItems.Add(item);

        var went = scene.View.Navigate(item.Id);

        await Assert.That(ReferenceEquals(scene.View.SelectedItem, item)).IsEqualTo(went);
    }

    /// <summary>A factory that fails instead of creating its view model.</summary>
    /// <typeparam name="T">The view model type.</typeparam>
    /// <param name="fault">The fault to throw, or null to create the view model.</param>
    /// <returns>The view model.</returns>
    private static T Fail<T>(Exception? fault)
        where T : class, new() => fault is null ? new T() : throw fault;

    /// <summary>A view model whose factory reports that the application is not ready.</summary>
    private sealed class UnreadyViewModel : RxObject;

    /// <summary>A view model whose factory fails.</summary>
    private sealed class BrokenViewModel : RxObject;

    /// <summary>A view model for the default host.</summary>
    private sealed class UnnamedHostViewModel : RxObject;
}
