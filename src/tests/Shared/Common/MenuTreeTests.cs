// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the order and the reach of <c>MenuTree</c>.</summary>
public sealed class MenuTreeTests
{
    /// <summary>Every entry comes before its descendants, the main menu before the footer, and other values are skipped.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Walk_ListsEntriesDepthFirstWithTheMenuBeforeTheFooter()
    {
        object[] menu = [new Entry("a", [new Entry("b", [new Entry("c", null)]), "text"]), 3, new Entry("d", [])];
        object[] footer = [new Entry("e", null)];

        var names = new List<string>();
        foreach (var entry in MenuTree.Walk<Entry>(menu, footer, static entry => entry.Children))
        {
            names.Add(entry.Name);
        }

        await Assert.That(string.Concat(names)).IsEqualTo("abcde");
    }

    /// <summary>Missing menus have no entries.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Walk_WithoutMenus_IsEmpty()
    {
        using var entries = MenuTree.Walk<Entry>(null, null, static entry => entry.Children).GetEnumerator();

        await Assert.That(entries.MoveNext()).IsFalse();
    }

    /// <summary>A menu that cannot tell its length is listed too.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Walk_AMenuWithoutACount_ListsItsEntries()
    {
        object[] menu = [new Entry("a", null), new Entry("b", [new Entry("c", null)])];
        object[] footer = [];
        var names = new List<string>();
        foreach (var entry in MenuTree.Walk<Entry>(Uncounted(menu), Uncounted(footer), static entry => entry.Children))
        {
            names.Add(entry.Name);
        }

        await Assert.That(string.Concat(names)).IsEqualTo("abc");
    }

    /// <summary>A chain of any length, below any number of siblings, is listed whole.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Walk_AChainBesideSiblings_ListsEveryEntry()
    {
        const int most = 20;
        Gen.Select(Gen.Int[0, most], Gen.Int[0, most], Drawn.Of).Sample(static (depth, siblings) =>
        {
            var menu = new List<object>();
            for (var index = 0; index < siblings; index++)
            {
                menu.Add(new Entry("s", null));
            }

            object[]? chain = null;
            for (var index = 0; index < depth; index++)
            {
                chain = [new Entry("c", chain)];
            }

            var count = 0;
            foreach (var entry in MenuTree.Walk<Entry>(menu, chain, static entry => entry.Children))
            {
                count += entry.Name.Length;
            }

            return count == depth + siblings;
        });

        await Task.CompletedTask;
    }

    /// <summary>Hides the count of a list of entries.</summary>
    /// <param name="entries">The entries.</param>
    /// <returns>The same entries, one at a time.</returns>
    private static IEnumerable<object> Uncounted(IEnumerable<object> entries)
    {
        foreach (var entry in entries)
        {
            yield return entry;
        }
    }

    /// <summary>One menu entry.</summary>
    /// <param name="Name">The name.</param>
    /// <param name="Children">The entries below it.</param>
    private sealed record Entry(string Name, object[]? Children);
}
