// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat;

#if REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI.Controls;
using BreadcrumbBar = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using BreadcrumbBar = CrissCross.WinUI.UI.Controls.BreadcrumbBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the navigation that a <see cref="BreadcrumbBar"/> asks its host for.</summary>
public sealed partial class BreadcrumbBarTests
{
    /// <summary>The visits to a page that is opened and then clicked.</summary>
    private const int Visits = 2;

    /// <summary>Navigating adds a crumb, going to an earlier crumb removes the later ones, and going back follows the host.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Navigation_KeepsOneCrumbForEachPage()
    {
        var host = RecordingNavigationHost.Register();
        AppLocator.CurrentMutable.RegisterConstant(new FirstViewModel());
        AppLocator.CurrentMutable.RegisterConstant(new SecondViewModel());
        var bar = new BreadcrumbBar();
        bar.SetupNavigation(host.Name);
        List<string> counts = [];
        bar.NavigateTo(typeof(FirstViewModel));
        counts.Add($"{bar.Items.Count}");
        bar.NavigateTo(typeof(SecondViewModel), null, null, "Two");
        counts.Add($"{bar.Items.Count} {((BreadcrumbBarItem)bar.Items[1]).Content}");
        bar.NavigateTo(typeof(FirstViewModel), null);
        counts.Add($"{bar.Items.Count}");
        bar.NavigateTo(new NavigationKeyRequest<SecondViewModel>());
        counts.Add($"{bar.Items.Count}");
        _ = bar.NavigateBack();
        counts.Add($"{bar.Items.Count}");
        host.Previous = new FirstViewModel();
        _ = bar.NavigateBack(null);
        counts.Add($"{bar.Items.Count}");
        var seen = ($"{string.Join('|', counts)} {host.NavigationStack.Count}");

        await Assert.That(seen).IsEqualTo("1|2 Two|1|2|2|1 4");
    }

    /// <summary>A click on a crumb navigates to its page, and a click on anything else does not.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ItemClick_NavigatesToTheCrumb()
    {
        var host = RecordingNavigationHost.Register();
        AppLocator.CurrentMutable.RegisterConstant(new FirstViewModel());
        var bar = new BreadcrumbBar();
        bar.SetupNavigation(host.Name);
        bar.NavigateTo(typeof(FirstViewModel));
        var click = (System.Windows.Input.ICommand)bar.TemplateButtonCommand;
        click.Execute(bar.Items[0]);
        click.Execute(new BreadcrumbBarItem());
        click.Execute("text");

        // Once for the first visit and once for the click.
        await Assert.That(host.NavigationStack.Count).IsEqualTo(Visits);
    }

    /// <summary>The first page.</summary>
    private sealed class FirstViewModel : RxObject;

    /// <summary>The second page.</summary>
    private sealed class SecondViewModel : RxObject;
}
