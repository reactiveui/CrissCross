// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ItemsControl = Microsoft.UI.Xaml.Controls.ItemsControl;

#if REACTIVE_SHIM
using PropertyGridLite = CrissCross.Reactive.WinUI.UI.Controls.PropertyGridLite;
using PropertyGridState = CrissCross.Reactive.PropertyGridState;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using PropertyGridLite = CrissCross.WinUI.UI.Controls.PropertyGridLite;
using PropertyGridState = CrissCross.PropertyGridState;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>PropertyGridLite</c> without an inspector state.</summary>
public sealed class PropertyGridLiteTests
{
    /// <summary>Nothing can be committed or reset without a state, or with a state without changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Commands_WithoutChanges_CannotRun()
    {
        var grid = new PropertyGridLite();
        var withoutState = grid.CommitCommand.CanExecute(null) || grid.ResetCommand.CanExecute(null);
        grid.InspectorState = new();
        var withoutChanges = grid.CommitCommand.CanExecute(null) || grid.ResetCommand.CanExecute(null);

        await Assert.That(withoutState).IsFalse();
        await Assert.That(withoutChanges).IsFalse();
    }

    /// <summary>A shown grid without a state lists no categories, with and without search text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SearchText_WithoutAState_ListsNothing()
    {
        var grid = new PropertyGridLite();
        var plain = -1;
        var searched = -1;
        var cleared = -1;
        await TestWindow.Show(grid, () =>
        {
            var categories = TestWindow.Find<ItemsControl>(grid, "PART_Categories")!;
            plain = categories.Items.Count;
            grid.SearchText = "name";
            searched = categories.Items.Count;
            grid.InspectorState = new();
            grid.SearchText = string.Empty;
            cleared = categories.Items.Count;
        });

        await Assert.That(plain).IsEqualTo(0);
        await Assert.That(searched).IsEqualTo(0);
        await Assert.That(cleared).IsEqualTo(0);
    }
}
