// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Splat;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;
using BreadcrumbBar = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBar;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;
using BreadcrumbBar = CrissCross.WinUI.UI.Controls.BreadcrumbBar;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Controls;
using CrissCross.Reactive;
using CrissCross.Reactive.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Controls;
using CrissCross.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>BreadcrumbBar</c> against a navigation host that is registered.</summary>
public sealed partial class BreadcrumbBarPropertyTests
{
    /// <summary>Every way of navigating adds to the trail, and going back cuts it to the model returned to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigation_WithAHost_FollowsTheModels()
    {
        var host = RecordingNavigationHost.Register();
        var bar = new ExposedBreadcrumbBar();
        bar.SetupNavigation(host.Name);
        var stayed = bar.NavigateBack() is null;
        bar.NavigateTo(typeof(Border));
        bar.NavigateTo(typeof(Grid));
        bar.ExposedOnItemClicked(bar.Items[0]!, 0);
        var clicked = Matches(bar, [typeof(Border)]);
        AppLocator.CurrentMutable.Register(static () => new ReturnedModel(), typeof(ReturnedModel));
        try
        {
            bar.NavigateTo(new NavigationKeyRequest<ReturnedModel>(), CrumbLabel);
        }
        finally
        {
            AppLocator.CurrentMutable.UnregisterAll<ReturnedModel>();
        }

        var keyed = Matches(bar, [typeof(Border), typeof(ReturnedModel)]);
        var none = bar.NavigateBack() is null;
        host.Previous = new ReturnedModel();
        var returned = ReferenceEquals(bar.NavigateBack(), host.Previous);
        await Assert.That(stayed && clicked && keyed && none && returned && bar.Items.Count == 1 + 1).IsTrue();
    }

    /// <summary>A template button with no content reports the mistake through the command.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateButtonCommand_ReportsMissingContent()
    {
        var bar = new BreadcrumbBar();
        var reported = new TaskCompletionSource<Exception>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var watch = bar.TemplateButtonCommand.ThrownExceptions.Subscribe(new ActionObserver<Exception>(error => reported.TrySetResult(error)));
        ((ICommand)bar.TemplateButtonCommand).Execute(null);
        await Assert.That(await UiWait.Within(reported.Task) && await reported.Task is ArgumentNullException).IsTrue();
    }

    /// <summary>The model that going back returns to.</summary>
    private sealed class ReturnedModel : RxObject;
}
