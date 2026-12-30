// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the empty state.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class EmptyStateTests
{
    /// <summary>The number of optional actions in the empty-state template.</summary>
    private const int ActionCount = 2;

    /// <summary>Verifies missing empty-state models never expose blank action buttons.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [Test]
    public async Task EmptyState_WhenModelIsCleared_HidesBothActions()
    {
        var control = new EmptyState();
        var window = new global::Avalonia.Controls.Window { Content = control };
        try
        {
            window.Show();
            window.UpdateLayout();
            var actionCount = 0;
            foreach (var descendant in control.GetVisualDescendants())
            {
                if (descendant is not global::Avalonia.Controls.Button action)
                {
                    continue;
                }

                await Assert.That(action.IsVisible).IsFalse();
                actionCount++;
            }

            await Assert.That(actionCount).IsEqualTo(ActionCount);
            control.Model = new("No results");
            control.Model = null;
            window.UpdateLayout();
            foreach (var descendant in control.GetVisualDescendants())
            {
                if (descendant is global::Avalonia.Controls.Button action)
                {
                    await Assert.That(action.IsVisible).IsFalse();
                }
            }
        }
        finally
        {
            window.Close();
        }
    }
}
