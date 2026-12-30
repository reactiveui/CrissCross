// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Markup;
#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Markup;
#endif
using Button = System.Windows.Controls.Button;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>EmptyState</c>.</summary>
public sealed class EmptyStateTests
{
    /// <summary>Verifies a missing model never exposes blank empty-state actions.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    public async Task EmptyState_WhenModelIsCleared_HidesBothActions()
    {
        var visibility = ReadEmptyStateActions();
        foreach (var actionVisibility in visibility)
        {
            await Assert.That(actionVisibility).IsEqualTo(System.Windows.Visibility.Collapsed);
        }
    }

    /// <summary>Loads the actual empty-state template before and after clearing its model.</summary>
    /// <returns>The action visibility values.</returns>
    private static System.Windows.Visibility[] ReadEmptyStateActions()
    {
        EmptyState control = new();
        ControlsDictionary resources = new();
        control.Resources.MergedDictionaries.Add(resources);
        control.Style = (System.Windows.Style)resources[typeof(EmptyState)];
        _ = control.ApplyTemplate();
        var primary = (Button)control.Template.FindName("PrimaryActionButton", control);
        var secondary = (Button)control.Template.FindName("SecondaryActionButton", control);
        var initialPrimary = primary.Visibility;
        var initialSecondary = secondary.Visibility;
        control.Model = new("No results");
        control.Model = null;
        return [initialPrimary, initialSecondary, primary.Visibility, secondary.Visibility];
    }
}
