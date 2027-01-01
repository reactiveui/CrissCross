// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Property tests for <see cref="RoutedNavigationEngine"/>.</summary>
public sealed class RoutedNavigationEnginePropertyTests
{
    /// <summary>The most entries the history is allowed to keep.</summary>
    private const int DeepestHistory = 8;

    /// <summary>The most views shown in one run.</summary>
    private const int MostViews = 20;

    /// <summary>The fewest entries a limited history keeps, so that the entry just left can be gone back to.</summary>
    private const int FewestKept = 2;

    /// <summary>Checks a history surface is told, oldest first, exactly the views that any depth limit trims from any run of views.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReleaseViews_IsToldEachViewTrimmedFromHistory()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[-1, DeepestHistory], Gen.Int[0, MostViews], Drawn.Of), static input =>
        {
            var (depth, count) = input;
            using var host = new EngineHost();
            using var engine = new RoutedNavigationEngine(host, host) { MaximumHistoryDepth = depth };
            using var viewModel = new RecordingViewModel("history");
            var views = new IViewFor[count];
            for (var index = 0; index < count; index++)
            {
                views[index] = new RecordingView();
                engine.RecordForward(viewModel, views[index]);
            }

            // Zero or less keeps every entry.
            var kept = depth <= 0 ? count : Math.Min(count, Math.Max(FewestKept, depth));
            var trimmed = count - kept;
            var isTold = host.Released.Count == trimmed && engine.NavigationStack.Count == kept;
            for (var index = 0; isTold && index < trimmed; index++)
            {
                isTold = ReferenceEquals(host.Released[index], views[index]);
            }

            return isTold;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
