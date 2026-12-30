// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks what <c>MenuEntries</c> puts in a menu.</summary>
public sealed class MenuEntriesTests
{
    /// <summary>A missing source empties the menu.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Replace_WithNothing_EmptiesTheMenu()
    {
        var menu = new ArrayList { "old" };

        MenuEntries.Replace(menu, null);

        await Assert.That(menu.Count).IsEqualTo(0);
    }

    /// <summary>Text is one entry, not a collection of characters.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Replace_WithText_AddsOneEntry()
    {
        var menu = new ArrayList { "old" };

        MenuEntries.Replace(menu, "Home");

        await Assert.That(menu.Count).IsEqualTo(1);
        await Assert.That((string?)menu[0]).IsEqualTo("Home");
    }

    /// <summary>The items of a collection replace the old entries in their order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Replace_WithACollection_AddsItsItemsInOrder()
    {
        const int most = 20;
        Gen.Int.List[0, most].Sample(static items =>
        {
            var menu = new ArrayList { "old" };
            MenuEntries.Replace(menu, items);
            var matches = menu.Count == items.Count;
            for (var index = 0; matches && index < items.Count; index++)
            {
                matches = (int)menu[index]! == items[index];
            }

            return matches;
        });

        await Task.CompletedTask;
    }
}
