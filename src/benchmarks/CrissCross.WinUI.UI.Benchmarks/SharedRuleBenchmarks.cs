// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;
using BenchmarkDotNet.Attributes;
using CrissCross.ControlRules;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Benchmarks;

/// <summary>Measures the calculations that controls run while the user types, scrolls or shows an icon.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("SharedRuleBenchmarks")]
public class SharedRuleBenchmarks
{
    /// <summary>The number of suggestions to search.</summary>
    private const int Suggestions = 1000;

    /// <summary>The suggestions.</summary>
    private readonly string[] _items = CreateItems();

    /// <summary>Filters the suggestions by two words.</summary>
    /// <returns>The number of matches.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int FilterSuggestions() => SuggestionFilter.Filter(_items, "item 99", static item => (string)item).Count;

    /// <summary>Works out one row of a wrap panel.</summary>
    /// <returns>The gap between two items.</returns>
    [Benchmark]
    public double WrapRow()
    {
        const double RowWidth = 1280D;
        const double ItemWidth = 120D;
        var perRow = WrapRows.ItemsPerRow(RowWidth, ItemWidth, Suggestions);
        return WrapRows.Spacing(SpacingMode.Uniform, RowWidth, ItemWidth, perRow).Inner;
    }

    /// <summary>Decodes the outline of one app bar icon, which happens the first time it is shown.</summary>
    /// <returns>The length of the outline.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int DecodeAppBarIcon() => Encoding.UTF8.GetString(AppBarIconData.Find(AppBarIcons.Md_account_cancel)).Length;

    /// <summary>Makes the suggestions.</summary>
    /// <returns>The suggestions.</returns>
    private static string[] CreateItems()
    {
        var items = new string[Suggestions];
        for (var index = 0; index < items.Length; index++)
        {
            items[index] = $"Item {index}";
        }

        return items;
    }
}
