// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.VisualTree;
using ReactiveUI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
#else
using CrissCross.Avalonia.UI.Appearance;
#endif
using static CrissCross.Avalonia.UI.Tests.AvaloniaWorkflowTemplateFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>FilterBar</c>.</summary>
public sealed class FilterBarTests
{
    /// <summary>Verifies filter labels, removal permissions, command payloads, and state clearing.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FilterBar_RendersTokensAndDispatchesActions()
    {
        var removable = new FilterToken("area", FilterOperator.Equals, "A", "Area A");
        var fixedToken = new FilterToken("plant", FilterOperator.Equals, "North", "North plant", false);
        FilterToken? removed = null;
        var cleared = false;
        using var remove = ReactiveCommand.Create<FilterToken>(token => removed = token);
        using var clear = ReactiveCommand.Create(() => cleared = true);
        var control = new Controls.FilterBar { QueryState = new(filters: [removable, fixedToken]), RemoveFilterCommand = remove, ClearAllCommand = clear };
        var window = new Window { Content = control };
        try
        {
            window.Show();
            window.UpdateLayout();
            await Assert.That(HasText(control, removable.DisplayText)).IsTrue();
            await Assert.That(HasText(control, fixedToken.DisplayText)).IsTrue();
            var removeButton = FindVisual<Button>(control, button => ReferenceEquals(button.CommandParameter, removable));
            var fixedButton = FindVisual<Button>(control, button => ReferenceEquals(button.CommandParameter, fixedToken));
            await Assert.That(removeButton.IsVisible).IsTrue();
            await Assert.That(fixedButton.IsVisible).IsFalse();
            removeButton.Command!.Execute(removeButton.CommandParameter);
            await Assert.That(removed).IsSameReferenceAs(removable);
            var clearButton = FindVisual<Button>(control, static button => Equals(button.Content, "Clear"));
            clearButton.Command!.Execute(clearButton.CommandParameter);
            await Assert.That(cleared).IsTrue();
            control.QueryState = null;
            window.UpdateLayout();
            await Assert.That(control.ItemsSource is null).IsTrue();
            await Assert.That(HasText(control, removable.DisplayText)).IsFalse();
        }
        finally
        {
            window.Close();
        }
    }
}
