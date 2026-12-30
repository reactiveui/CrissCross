// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
#if REACTIVE_SHIM
using BreadcrumbBar = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using BreadcrumbBar = CrissCross.WinUI.UI.Controls.BreadcrumbBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the event of <see cref="BreadcrumbBar"/>.</summary>
public sealed partial class BreadcrumbBarPropertyTests
{
    /// <summary>A click is reported once, with the clicked item and its position.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemClicked_ReportsTheItemAndItsPosition() =>
        await Assert.That(static () => Gen.Select(Gen.String, Gen.Int[0, 100], static (item, index) => new ItemAndIndex(item, index)).Array[1, 6].Sample(
                static clicks =>
                {
                    var bar = new ClickBar();
                    List<ItemAndIndex> seen = [];
                    bar.ItemClicked += (_, args) => seen.Add(new (args.Item, args.Index));
                    foreach (var (item, index) in clicks)
                    {
                        bar.Click(item, index);
                    }

                    var holds = seen.Count == clicks.Length;
                    for (var i = 0; holds && i < clicks.Length; i++)
                    {
                        holds = ReferenceEquals(seen[i].Item, clicks[i].Item) && seen[i].Index == clicks[i].Index;
                    }

                    return holds;
                },
                iter: 30,
                threads: 1)).ThrowsNothing();

    /// <summary>A bar whose clicks can be made.</summary>
    private sealed partial class ClickBar : BreadcrumbBar
    {
        /// <summary>Clicks an item.</summary>
        /// <param name="item">The item.</param>
        /// <param name="index">Its position.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Click(object item, int index) => OnItemClicked(item, index);
    }
}
