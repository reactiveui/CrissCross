// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI.Controls;
using BreadcrumbBar = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBar;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using BreadcrumbBar = CrissCross.WinUI.UI.Controls.BreadcrumbBar;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks an entry with a view model navigates and becomes the only one selected.</summary>
public sealed partial class NavigationModelPropertyTests
{
    /// <summary>An entry navigates its own host, or the breadcrumb bar given to it.</summary>
    /// <param name="throughTheBar">Whether a breadcrumb bar does the navigating.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task NavigateCommand_SelectsOnlyThisEntry(bool throughTheBar)
    {
        var host = RecordingNavigationHost.Register();
        BreadcrumbBar? bar = null;
        if (throughTheBar)
        {
            bar = new();
            bar.SetupNavigation(host.Name);
        }

        List<NavigationModel> models = [];
        using var other = new NavigationModel(null, models) { IsSelected = true };
        models.Add(other);
        using var entry = new NavigationModel(typeof(RxObject), models, bar) { NavigationHost = host.Name, Name = "Entry" };
        models.Add(entry);
        ((ICommand)entry.NavigateCommand).Execute(null);
        await Assert.That(!other.IsSelected && entry.IsSelected && (bar is null || bar.Items.Count == 1)).IsTrue();
    }
}
