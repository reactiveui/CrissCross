// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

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
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task AnyDepth_IsHonoured() => await Assert.That(static () =>
    {
        var original = RoutedNavigationEngine.DefaultMaximumHistoryDepth;
        try
        {
            Gen.Select(Gen.Int[-1, LargestDepth].Nullable(), Gen.Int[-1, LargestDepth], Gen.Int[1, MostViews], Drawn.Of)
                .Sample(KeepsTheNewest, iter: TestGenerators.HostIterations, threads: 1);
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
        var name = $"Depth{Guid.NewGuid():N}";
        using var host = new ViewModelRoutedViewHost { HostName = name };
        new Route(name).SetMainNavigationHost(host);
        host.MaximumHistoryDepth = own;
        List<TestView<FirstViewModel>> shown = [];
        for (var i = 0; i < views; i++)
        {
            TestView<FirstViewModel> view = new();
            shown.Add(view);
            NavigationResolution resolution = new(new FirstViewModel(), view, null, null, NavigationType.New);
            host.Navigate(resolution);
        }

        var depth = own ?? shared;
        var expected = depth <= 0 ? views : Math.Min(views, Math.Max(SmallestDepth, depth));
        var honoured = host.MaximumHistoryDepth == own && host.NavigationStack.Count == expected;
        foreach (var view in shown)
        {
            view.Dispose();
        }

        return honoured;
    }
}
