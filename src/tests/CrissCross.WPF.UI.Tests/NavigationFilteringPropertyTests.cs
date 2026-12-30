// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of filtering navigation entries.</summary>
public sealed class NavigationFilteringPropertyTests
{
    /// <summary>The longest name.</summary>
    private const int Longest = 6;

    /// <summary>A name matches when it is empty or holds the filter.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsMatch_HoldsForEmptyNamesAndContainedFilters() =>
        await Assert.That(static () => Gen.Select(Gen.String[Gen.Char["abc"], 0, Longest], Gen.String[Gen.Char["abc"], 0, 2], Drawn.Of).Sample(
            static (name, filter) => NavigationFiltering.IsMatch(name, filter)
                == (name.Length == 0 || name.Contains(filter, StringComparison.Ordinal)))).ThrowsNothing();
}
