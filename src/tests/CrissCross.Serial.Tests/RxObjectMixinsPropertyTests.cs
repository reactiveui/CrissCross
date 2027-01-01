// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Splat;

namespace CrissCross.Tests;

/// <summary>Checks the observable and build helpers.</summary>
[TUnit.Core.Executors.TestExecutor<IsolatedLocatorTestExecutor>]
public sealed partial class RxObjectMixinsPropertyTests
{
    /// <summary>The largest number of operations in a sequence.</summary>
    private const int MaximumSteps = 20;

    /// <summary>The largest number of observables in a list.</summary>
    private const int MaximumItems = 4;

    /// <summary>Checks a match is found exactly when some value passes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HasMatch_AgreesWithTheValues()
    {
        var checkedInputs = PropertyCheck.Holds(
            Gen.Int[0, 3].Array[0, MaximumItems],
            static values =>
            {
                var held = new Dictionary<int, int>(values.Length);
                for (var index = 0; index < values.Length; index++)
                {
                    held.Add(index, values[index]);
                }

                return RxObjectMixins.HasMatch(held, static value => value == 1) == Array.IndexOf(values, 1) >= 0;
            });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks any-match reports each change of the answer for the latest list, and nothing in between.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnyMatch_ReportsOnlyChangesOfTheAnswer()
    {
        var list = Gen.Int[0, 2].Array[0, MaximumItems];
        var step = Gen.Select(Gen.Bool, list, Gen.Int[0, MaximumItems - 1], Gen.Int[0, 2], Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(step.Array[0, MaximumSteps], static steps =>
        {
            using var lists = new Signal<IEnumerable<IObservable<int>>>();
            var sources = new List<StateSignal<int>>();
            var results = new List<bool>();
            var expected = new List<bool>();
            using var subscription = lists.AnyMatch(static value => value == 1).Subscribe(results.Add);
            var listed = false;
            foreach (var (replace, values, index, value) in steps)
            {
                if (replace)
                {
                    sources = [.. Array.ConvertAll(values, static initial => new StateSignal<int>(initial))];
                    listed = true;
                    lists.OnNext(sources);
                }
                else if (index < sources.Count)
                {
                    sources[index].OnNext(value);
                }

                var answer = sources.Exists(static source => source.Value == 1);
                if (listed && (expected.Count == 0 || expected[^1] != answer))
                {
                    expected.Add(answer);
                }
            }

            return results.SequenceEqual(expected);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks each list of property observables stays as it was published.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToListOfObservables_PublishesOneListPerSource()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Int[0, MaximumItems].Array[0, MaximumItems], static sizes =>
        {
            using var source = new Signal<IEnumerable<PlainObject>>();
            var published = new List<IEnumerable<IObservable<string?>>>();
            using var subscription = source.ToListOfObservables(static item => item.WhenAnyValue(static x => x.DisplayName)).Subscribe(published.Add);
            foreach (var size in sizes)
            {
                var items = new PlainObject[size];
                Array.Fill(items, new());
                source.OnNext(items);
            }

            source.OnNext(null!);
            var counts = published.ConvertAll(static list => ((IReadOnlyCollection<IObservable<string?>>)list).Count);
            return counts.SequenceEqual(sizes);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

/// <summary>Checks each published list holds the observables the function gave, in the order of the items.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToListOfObservables_WithAFunction_PublishesWhatItSelects()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Int[0, MaximumItems].Array[0, MaximumItems], static sizes =>
        {
            using var source = new Signal<IEnumerable<ObservingObject>>();
            var published = new List<IEnumerable<IObservable<int>>>();
            using var subscription = source.ToListOfObservables(static item => item.Numbers).Subscribe(published.Add);
            var expected = new List<IObservable<int>[]>();
            foreach (var size in sizes)
            {
                var items = new ObservingObject[size];
                for (var i = 0; i < size; i++)
                {
                    items[i] = new();
                }

                expected.Add(Array.ConvertAll(items, static item => item.Numbers));
                source.OnNext(items);
            }

            source.OnNext(null!);
            var same = published.Count == expected.Count;
            for (var i = 0; same && i < expected.Count; i++)
            {
                same = published[i].SequenceEqual(expected[i]);
            }

            return same;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks build actions run once per setup until their subscription is disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BuildComplete_RunsActionsForEachSetup()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Int[0, 3], Gen.Int[0, 3], Drawn.Of), static input =>
        {
            var (before, after) = input;
            AppLocator.CurrentMutable.SetupComplete();
            using var target = new RecordingViewModel("target");
            var permanent = 0;
            var disposable = 0;
            target.BuildComplete(() => permanent++);
            var subscription = target.BuildCompleteDisposable(() => disposable++);
            for (var index = 0; index < before; index++)
            {
                AppLocator.CurrentMutable.SetupComplete();
            }

            subscription.Dispose();
            for (var index = 0; index < after; index++)
            {
                AppLocator.CurrentMutable.SetupComplete();
            }

            return permanent == 1 + before + after && disposable == 1 + before;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks every helper requires each of its arguments.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullArguments_AreRejected()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Bool, static unused =>
        {
            using var target = new RecordingViewModel("target");
            using var lists = new Signal<IEnumerable<IObservable<int>>>();
            using var items = new Signal<IEnumerable<PlainObject>>();
            IAmBuilt missing = null!;
            IObservable<IEnumerable<IObservable<int>>> noLists = null!;
            IObservable<IEnumerable<PlainObject>> noItems = null!;
            return Nulls.Rejected(() => missing.BuildComplete(static () => { }), Nulls.Target)
                && Nulls.Rejected(() => _ = missing.BuildCompleteDisposable(static () => { }), Nulls.Target)
                && Nulls.Rejected(() => target.BuildComplete(null!), Nulls.Action)
                && Nulls.Rejected(() => _ = target.BuildCompleteDisposable(null!), Nulls.Action)
                && Nulls.Rejected(static () => RxObjectMixins.SetupComplete(null!), Nulls.Resolver)
                && Nulls.Rejected(() => _ = noLists.AnyMatch(static value => value == 1), Nulls.SourceList)
                && Nulls.Rejected(() => _ = lists.AnyMatch(null!), Nulls.Predicate)
                && Nulls.Rejected(() => _ = noItems.ToListOfObservables(static item => item.WhenAnyValue(static x => x.DisplayName)), Nulls.Source)
                && Nulls.Rejected(() => _ = items.ToListOfObservables((Func<PlainObject, IObservable<string?>>)null!), Nulls.Predicate);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>A view model with a property to observe.</summary>
    [System.Diagnostics.DebuggerDisplay("PlainObject: {DisplayName}")]
private sealed class PlainObject : RxObject;

    /// <summary>A reactive object that offers its own observable.</summary>
    [System.Diagnostics.DebuggerDisplay("ObservingObject: {Numbers}")]
    private sealed class ObservingObject : RxObject
    {
        /// <summary>Gets the observable the function selects.</summary>
        public IObservable<int> Numbers { get; } = new StateSignal<int>(0);
    }
}
