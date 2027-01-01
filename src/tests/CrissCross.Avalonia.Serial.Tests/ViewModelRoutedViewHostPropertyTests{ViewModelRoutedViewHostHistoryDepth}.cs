// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia;
using ReactiveUI.Binding.Reactive;
using NavigationType = CrissCross.Reactive.NavigationType;
#else
using CrissCross.Avalonia;
using ReactiveUI;
using ReactiveUI.Binding;
#endif
using static CrissCross.Avalonia.Tests.NavigationTestDoubles;

namespace CrissCross.Avalonia.Tests;

/// <summary>Property checks for <see cref="ViewModelRoutedViewHost"/>.</summary>
public sealed partial class ViewModelRoutedViewHostPropertyTests
{
    /// <summary>The most views shown in one run.</summary>
    private const int MostViews = 12;

    /// <summary>The largest limit tried.</summary>
    private const int LargestDepth = 8;

    /// <summary>The fewest entries a limit keeps, so there is one to go back to.</summary>
    private const int SmallestDepth = 2;

    /// <summary>Verifies any limit set on a host is honoured, and a host without one follows the default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<AvaloniaNavigationTestExecutor>]
    public async Task OnPropertyChanged_HonoursAnyHistoryDepth() =>
        await Assert.That(static () =>
        {
            var original = RoutedNavigationEngine.DefaultMaximumHistoryDepth;
            try
            {
                Gen.Select(Gen.Int[-1, LargestDepth].Nullable(), Gen.Int[-1, LargestDepth], Gen.Int[1, MostViews], Drawn.Of)
                    .Sample(KeepsTheNewest, threads: 1);
            }
            finally
            {
                RoutedNavigationEngine.DefaultMaximumHistoryDepth = original;
            }
        }).ThrowsNothing();

    /// <summary>Shows views on a host and counts the history.</summary>
    /// <param name="own">The limit set on the host.</param>
    /// <param name="shared">The default limit.</param>
    /// <param name="views">The number of views shown.</param>
    /// <returns>Whether the history holds as many entries as the limit in force allows.</returns>
    private static bool KeepsTheNewest(int? own, int shared, int views)
    {
        RoutedNavigationEngine.DefaultMaximumHistoryDepth = shared;
        using var host = CreateHost(UniqueName("depth"));
        host.MaximumHistoryDepth = own;
        for (var i = 0; i < views; i++)
        {
            NavigationResolution resolution = new(new ViewModel(), new View(), null, null, NavigationType.New);
            host.Navigate(resolution);
        }

        var depth = own ?? shared;
        var expected = depth <= 0 ? views : Math.Min(views, Math.Max(SmallestDepth, depth));
        return host.MaximumHistoryDepth == own
            && host.GetValue(ViewModelRoutedViewHost.MaximumHistoryDepthProperty) == own
            && host.NavigationStack.Count == expected;
    }

    /// <summary>A view model.</summary>
    private sealed class ViewModel : RxObject;

    /// <summary>A view.</summary>
    private sealed class View : IViewFor
    {
        /// <inheritdoc/>
        public object? ViewModel { get; set; }
    }
}
