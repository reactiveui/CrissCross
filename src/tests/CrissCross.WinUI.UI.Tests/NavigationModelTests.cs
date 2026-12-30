// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Microsoft.UI.Xaml;
using Splat;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>NavigationModel</c>.</summary>
public sealed class NavigationModelTests
{
    /// <summary>The derived layout values follow the flags.</summary>
    /// <param name="isExpanded">Whether the entry is expanded.</param>
    /// <param name="isExpander">Whether the entry is the expander.</param>
    /// <param name="isSelected">Whether the entry is selected.</param>
    /// <param name="expected">The visibility of the name and the selection, and the alignments.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true, false, false, "Visible Collapsed Stretch Stretch")]
    [Arguments(false, false, true, "Collapsed Visible Stretch Stretch")]
    [Arguments(true, true, false, "Collapsed Collapsed Left Top")]
    public async Task DerivedValues_FollowTheFlags(bool isExpanded, bool isExpander, bool isSelected, string expected)
    {
        using var model = new NavigationModel(null, []);
        model.IsExpanded = isExpanded;
        model.IsExpander = isExpander;
        model.IsSelected = isSelected;
        var seen = ($"{model.IsNameVisible} {model.IsSelectedVisible} {model.IsExpanderHorizontalAlignment} {model.IsExpanderVerticalAlignment}");

        await Assert.That(seen).IsEqualTo(expected);
    }

    /// <summary>An entry without a view model toggles the others only when it is the expander.</summary>
    /// <param name="isExpander">Whether the entry is the expander.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task NavigateCommand_WithoutAViewModel_TogglesTheEntriesOfAnExpander(bool isExpander)
    {
        List<NavigationModel> models = [];
        using var other = new NavigationModel(null, models);
        models.Add(other);
        using var entry = new NavigationModel(null, models) { IsExpander = isExpander };
        ((ICommand)entry.NavigateCommand).Execute(null);

        await Assert.That(other.IsExpanded).IsEqualTo(!isExpander);
    }

    /// <summary>An entry with a view model navigates and becomes the only one selected.</summary>
    /// <param name="throughTheBar">Whether a breadcrumb bar does the navigating.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task NavigateCommand_SelectsOnlyThisEntry(bool throughTheBar)
    {
        // Without a registered host the command fails, and a failed command without a handler ends the process.
        var host = RecordingNavigationHost.Register();
        AppLocator.CurrentMutable.RegisterConstant(new TargetViewModel());
        var bar = throughTheBar ? new BreadcrumbBar() : null;
        bar?.SetupNavigation(host.Name);
        List<NavigationModel> models = [];
        using var other = new NavigationModel(null, models) { IsSelected = true };
        models.Add(other);
        using var entry = new NavigationModel(typeof(TargetViewModel), models, bar) { NavigationHost = host.Name, Name = "Entry" };
        models.Add(entry);
        ((ICommand)entry.NavigateCommand).Execute(null);
        var seen = ($"{other.IsSelected} {entry.IsSelected} {host.NavigationStack.Count}");

        await Assert.That(seen).IsEqualTo("False True 1");
    }

    /// <summary>The list of entries is required.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Constructor_RequiresTheEntries() =>
        await Assert.That(static () => new NavigationModel(null, null!)).Throws<ArgumentNullException>();

    /// <summary>The view model an entry navigates to.</summary>
    private sealed class TargetViewModel : RxObject;
}
