// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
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

    /// <summary>The number of random runs.</summary>
    private const int Iterations = 50;

    /// <summary>Verifies any limit set on a host is honoured, and a host without one follows the default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task AnyDepth_IsHonoured()
    {
        var original = RoutedNavigationEngine.DefaultMaximumHistoryDepth;
        try
        {
            await Assert.That(await UiProperty.Holds(
            Gen.Select(Gen.Int[-1, LargestDepth].Nullable(), Gen.Int[-1, LargestDepth], Gen.Int[1, MostViews], Gen.Bool, Drawn.Of),
            static input => KeepsTheNewest(input.First, input.Second, input.Third, input.Fourth),
            iterations: Iterations)).IsTrue();
        }
        finally
        {
            RoutedNavigationEngine.DefaultMaximumHistoryDepth = original;
        }
    }

    /// <summary>Shows views on a host and counts the history.</summary>
    /// <param name="own">The limit set on the host.</param>
    /// <param name="shared">The default limit.</param>
    /// <param name="views">The number of views shown.</param>
    /// <param name="asProperty">Whether the limit is set through its dependency property, as markup sets it.</param>
    /// <returns>Whether the history holds as many entries as the limit in force allows.</returns>
    private static bool KeepsTheNewest(int? own, int shared, int views, bool asProperty)
    {
        RoutedNavigationEngine.DefaultMaximumHistoryDepth = shared;
        using var host = TestHosts.Create();
        if (asProperty)
        {
            host.SetValue(ViewModelRoutedViewHost.MaximumHistoryDepthProperty, own);
        }
        else
        {
            host.MaximumHistoryDepth = own;
        }

        for (var i = 0; i < views; i++)
        {
            host.Navigate(TestHosts.Resolve(new(), new()));
        }

        var depth = own ?? shared;
        var expected = depth <= 0 ? views : Math.Min(views, Math.Max(SmallestDepth, depth));
        return host.MaximumHistoryDepth == own
            && (int?)host.GetValue(ViewModelRoutedViewHost.MaximumHistoryDepthProperty) == own
            && host.NavigationStack.Count == expected;
    }
}
