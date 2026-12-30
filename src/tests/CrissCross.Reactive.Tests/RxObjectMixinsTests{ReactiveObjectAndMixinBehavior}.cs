// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Reactive.Tests;

/// <summary>Tests <see cref="RxObjectMixins"/>.</summary>
public sealed partial class RxObjectMixinsTests
{
    /// <summary>Provides the expected count for a pair of values.</summary>
    private const int PairCount = 2;

    /// <summary>Provides the highest valid page index for the constrained pagination test.</summary>
    private const int FinalPageIndex = 1;

    /// <summary>Verifies matching handles null and empty lists, suppresses duplicates, and publishes transitions.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnyMatch_HandlesNullEmptyDuplicateAndTransitioningInnerValues()
    {
        using var first = new StateSignal<int>(0);
        using var second = new StateSignal<int>(0);
        using var source = new StateSignal<IEnumerable<IObservable<int>>>(null!);
        var results = new List<bool>();
        using var subscription = source.AnyMatch(static value => value > 0).Subscribe(results.Add);

        source.OnNext([]);
        source.OnNext([first, second]);
        first.OnNext(0);
        first.OnNext(1);
        second.OnNext(1);
        first.OnNext(0);
        second.OnNext(0);

        await Assert.That(results).IsEquivalentTo([false, true, false]);
    }

    /// <summary>Verifies observable-list projection ignores null sources and replaces its current projection.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToListOfObservables_IgnoresNullSourceAndReplacesProjection()
    {
        using var first = new ObservableItem { Value = "first" };
        using var second = new ObservableItem { Value = "second" };
        using var source = new StateSignal<IEnumerable<ObservableItem>>(null!);
        var projectionCounts = new List<int>();
        using var subscription = source
            .ToListOfObservables(static item => item.WhenAnyValue(static x => x.Value))
            .Subscribe(values => projectionCounts.Add(CountValues(values)));

        source.OnNext([first]);
        source.OnNext([first, second]);

        await Assert.That(projectionCounts).IsEquivalentTo([FinalPageIndex, PairCount]);
    }

    /// <summary>Counts observable values without using a LINQ iterator.</summary>
    /// <typeparam name="T">The observable value type.</typeparam>
    /// <param name="values">The values to count.</param>
    /// <returns>The number of supplied values.</returns>
    private static int CountValues<T>(IEnumerable<IObservable<T>> values)
    {
        var count = 0;
        foreach (var _ in values)
        {
            count++;
        }

        return count;
    }

    /// <summary>Provides a property-notifying item for observable projection tests.</summary>
    private sealed class ObservableItem : RxObject
    {
        /// <summary>Gets or sets the projected value.</summary>
        public string? Value
        {
            get;
            set => this.RaiseAndSetIfChanged(ref field, value);
        }
    }
}
