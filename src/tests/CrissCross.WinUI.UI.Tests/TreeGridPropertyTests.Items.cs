// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using Base = CrissCross.Reactive.WinUI.UI.Controls.TreeGrid;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Base = CrissCross.WinUI.UI.Controls.TreeGrid;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the items of <c>TreeGrid</c>.</summary>
public sealed partial class TreeGridPropertyTests
{
    /// <summary>Every change of the items is reported as a change of content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnItemsChanged_ReportsEachChange() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ContentProbe(),
            Gen.Bool.Array[1, 8],
            static (grid, adds) =>
            {
                grid.Items.Clear();
                foreach (var add in adds)
                {
                    var before = grid.Changes;
                    var count = grid.Items.Count;
                    if (add || count == 0)
                    {
                        grid.Items.Add(count);
                    }
                    else
                    {
                        grid.Items.RemoveAt(count - 1);
                    }

                    if (grid.Changes != before + 1)
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();

    /// <summary>Counts the reports of new content.</summary>
    private sealed class ContentProbe : Base
    {
        /// <summary>Gets the number of reports.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override void OnContentChanged()
        {
            Changes++;
            base.OnContentChanged();
        }
    }
}
