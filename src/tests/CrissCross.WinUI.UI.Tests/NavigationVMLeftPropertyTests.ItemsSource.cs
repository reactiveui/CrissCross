// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Subject = CrissCross.Reactive.WinUI.UI.Controls.NavigationVMLeft;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Subject = CrissCross.WinUI.UI.Controls.NavigationVMLeft;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the items of <c>NavigationVMLeft</c>.</summary>
public sealed partial class NavigationVMLeftPropertyTests
{
    /// <summary>New items are filtered by the filter that is already set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemsSourceAndItemsSourceProperty_AreFilteredWhenTheyArrive()
    {
        var failure = string.Empty;
        _ = await UiProperty.Sample(
            static () => new Subject(),
            Gen.OneOf(string.Empty, "Str", "Int", "Int32", "zzz"),
            (list, filter) =>
            {
                NavigationModel[] items = [new(typeof(string), []) { Name = "String" }, new(typeof(int), []) { Name = "Int32" }, new(typeof(bool), [])];
                try
                {
                    list.Filter = filter;
                    list.ItemsSource = items;
                    var holds = ReferenceEquals(list.ItemsSource, items)
                        && ReferenceEquals(list.GetValue(Subject.ItemsSourceProperty), items)
                        && Array.TrueForAll(items, item => item.Visibility == (filter.Length == 0 || item.Name.Length == 0 || item.Name.Contains(filter, StringComparison.Ordinal)
                            ? Visibility.Visible
                            : Visibility.Collapsed));
                    if (!holds)
                    {
                        failure = $"'{filter}': same {ReferenceEquals(list.ItemsSource, items)}, {string.Join(", ", Array.ConvertAll(items, static item => $"{item.Name} {item.Visibility}"))}";
                    }

                    return true;
                }
                finally
                {
                    Array.ForEach(items, static item => item.Dispose());
                }
            });

        await Assert.That(failure).IsEqualTo(string.Empty);
    }
}
