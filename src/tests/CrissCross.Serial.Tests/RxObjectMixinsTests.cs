// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Threading;
using Splat;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif

namespace CrissCross.Tests;

/// <summary>Tests for RxObjectMixins class.</summary>
[System.Diagnostics.DebuggerDisplay("{DebuggerDisplay,nq}")]
[TUnit.Core.Executors.TestExecutor<IsolatedLocatorTestExecutor>]
public partial class RxObjectMixinsTests
{
    /// <summary>Provides the matching test property value.</summary>
    private const string MatchValue = "Match";

    /// <summary>Provides the expected observable item count.</summary>
    private const int ExpectedObservableItemCount = 2;

    /// <summary>Gets a debugger-safe representation of this test fixture.</summary>
    [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Verifies that completing setup publishes the build-complete signal.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task SetupComplete_RaisesBuildCompleteSignal()
    {
        // Arrange
        var resolver = AppLocator.CurrentMutable;
        var signalReceived = false;
        var testObject = new TestRxObject();

        var subscription = testObject.BuildCompleteDisposable(() => signalReceived = true);

        // Act
        resolver.SetupComplete();

        // Assert
        await Assert.That(signalReceived).IsTrue();

        subscription.Dispose();
        testObject.Dispose();
    }

    /// <summary>Verifies that the registered action runs when the reactive object completes setup.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task BuildComplete_ExecutesActionWhenSetupComplete()
    {
        // Arrange
        var resolver = AppLocator.CurrentMutable;
        var actionExecuted = false;
        var testObject = new TestRxObject();

        testObject.BuildComplete(() => actionExecuted = true);

        // Act
        resolver.SetupComplete();

        // Assert
        await Assert.That(actionExecuted).IsTrue();
        testObject.Dispose();
    }

    /// <summary>Verifies that a build-complete subscription returns a disposable handle.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task BuildCompleteDisposable_ReturnsDisposable()
    {
        // Arrange
        var testObject = new TestRxObject();

        // Act
        var disposable = testObject.BuildCompleteDisposable(static () => { });

        // Assert
        await Assert.That(disposable).IsNotNull();
        await Assert.That(disposable).IsAssignableTo<IDisposable>();

        disposable.Dispose();
        testObject.Dispose();
    }

    /// <summary>Verifies that disposing the subscription prevents later setup signals from calling its action.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task BuildCompleteDisposable_CanBeDisposed()
    {
        // Arrange
        var resolver = AppLocator.CurrentMutable;
        var testObject = new TestRxObject();
        var actionCount = 0;

        var disposable = testObject.BuildCompleteDisposable(() => Interlocked.Increment(ref actionCount));
        var keptCount = 0;
        using var kept = testObject.BuildCompleteDisposable(() => Interlocked.Increment(ref keptCount));
        var baselineActionCount = actionCount;
        var baselineKeptCount = keptCount;

        // Act
        disposable.Dispose();
        resolver.SetupComplete();

        // Assert - the signal arrived, and only the live subscription saw it
        await Assert.That(keptCount).IsEqualTo(baselineKeptCount + 1);
        await Assert.That(actionCount).IsEqualTo(baselineActionCount);
        testObject.Dispose();
    }

    /// <summary>Verifies that a list of reactive objects supplies one property observable per item.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ToListOfObservables_ConvertsListToObservables()
    {
        // Arrange
        var obj1 = new TestReactiveObject { TestProperty = "Value1" };
        var obj2 = new TestReactiveObject { TestProperty = "Value2" };
        var list = new List<TestReactiveObject> { obj1, obj2 };
        var subject = new StateSignal<IEnumerable<TestReactiveObject>>(list);

        // Act
        var result = subject.ToListOfObservables(static x => x.WhenAnyValue(static y => y.TestProperty));

        var observableList = new List<IObservable<string?>>();
        var subscription = result.Subscribe(values => observableList = CopyObservables(values));

        // Assert
        await Assert.That(observableList.Count).IsEqualTo(ExpectedObservableItemCount);

        subscription.Dispose();
        subject.Dispose();
    }

    /// <summary>Verifies that the property observable list updates when the source list changes.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ToListOfObservables_UpdatesWhenSourceChanges()
    {
        // Arrange
        var obj1 = new TestReactiveObject { TestProperty = "Value1" };
        var list = new List<TestReactiveObject> { obj1 };
        var subject = new StateSignal<IEnumerable<TestReactiveObject>>(list);

        var observableList = new List<IObservable<string?>>();
        var result = subject.ToListOfObservables(static x => x.WhenAnyValue(static y => y.TestProperty));
        var subscription = result.Subscribe(values => observableList = CopyObservables(values));

        // Act - Add new object
        var obj2 = new TestReactiveObject { TestProperty = "Value2" };
        list.Add(obj2);
        subject.OnNext(list);

        // Assert
        await Assert.That(observableList.Count).IsEqualTo(ExpectedObservableItemCount);

        subscription.Dispose();
        subject.Dispose();
    }

    /// <summary>Verifies that observing a matching item produces true.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task AnyMatch_ReturnsTrueWhenPredicateMatches()
    {
        // Arrange
        var obj1 = new TestReactiveObject { TestProperty = MatchValue };
        var obj2 = new TestReactiveObject { TestProperty = "NoMatch" };
        var list = new List<TestReactiveObject> { obj1, obj2 };
        var subject = new StateSignal<IEnumerable<TestReactiveObject>>(list);

        var observableList = subject.ToListOfObservables(static x => x.WhenAnyValue(static y => y.TestProperty));
        var anyMatch = observableList.AnyMatch(static x => x == MatchValue);

        var result = false;
        var subscription = anyMatch.Subscribe(x => result = x);

        // Assert
        await Assert.That(result).IsTrue();

        subscription.Dispose();
        subject.Dispose();
    }

    /// <summary>Verifies that observing only nonmatching items produces false.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task AnyMatch_ReturnsFalseWhenPredicateDoesNotMatch()
    {
        // Arrange
        var obj1 = new TestReactiveObject { TestProperty = "NoMatch1" };
        var obj2 = new TestReactiveObject { TestProperty = "NoMatch2" };
        var list = new List<TestReactiveObject> { obj1, obj2 };
        var subject = new StateSignal<IEnumerable<TestReactiveObject>>(list);

        var observableList = subject.ToListOfObservables(static x => x.WhenAnyValue(static y => y.TestProperty));
        var anyMatch = observableList.AnyMatch(static x => x == MatchValue);

        var result = true;
        var subscription = anyMatch.Subscribe(x => result = x);

        // Assert
        await Assert.That(result).IsFalse();

        subscription.Dispose();
        subject.Dispose();
    }

    /// <summary>Verifies that the match result becomes true when an observed item changes to match.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task AnyMatch_UpdatesWhenObservableChanges()
    {
        // Arrange
        var obj1 = new TestReactiveObject { TestProperty = "NoMatch" };
        var list = new List<TestReactiveObject> { obj1 };
        var subject = new StateSignal<IEnumerable<TestReactiveObject>>(list);

        var observableList = subject.ToListOfObservables(static x => x.WhenAnyValue(static y => y.TestProperty));
        var anyMatch = observableList.AnyMatch(static x => x == MatchValue);

        var result = false;
        var subscription = anyMatch.Subscribe(x => result = x);

        // Act - Change property to match
        obj1.TestProperty = MatchValue;

        // Assert
        await Assert.That(result).IsTrue();

        subscription.Dispose();
        subject.Dispose();
    }

    /// <summary>Verifies that a null collection contributes no matching items.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ToListOfObservables_HandlesNullSource()
    {
        // Arrange
        var subject = new Signal<IEnumerable<TestReactiveObject>>();
        var result = subject.ToListOfObservables(static x => x.WhenAnyValue(static y => y.TestProperty));

        var received = new List<List<IObservable<string?>>>();
        var subscription = result.Subscribe(values => received.Add(CopyObservables(values)));

        subject.OnNext(null!);
        subject.OnNext([new TestReactiveObject()]);

        // Assert - only the list after the null one is published
        await Assert.That(received.Count).IsEqualTo(1);
        await Assert.That(received[0].Count).IsEqualTo(1);

        subscription.Dispose();
        subject.Dispose();
    }

    /// <summary>Verifies that an empty source produces an empty list of property observables.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ToListOfObservables_HandlesEmptySource()
    {
        // Arrange
        var list = new List<TestReactiveObject>();
        var subject = new StateSignal<IEnumerable<TestReactiveObject>>(list);
        var result = subject.ToListOfObservables(static x => x.WhenAnyValue(static y => y.TestProperty));

        var observableList = new List<IObservable<string?>>();
        var subscription = result.Subscribe(values => observableList = CopyObservables(values));

        // Assert - Should handle empty list
        await Assert.That(observableList.Count).IsEqualTo(0);

        subscription.Dispose();
        subject.Dispose();
    }

    /// <summary>Verifies observable list helpers ignore null list snapshots before valid values arrive.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ObservableListHelpers_IgnoreNullSnapshots()
    {
        using var source = new Signal<IEnumerable<IObservable<int>>>();
        var resultCount = 0;
        using var subscription = source.AnyMatch(static value => value > 0).Subscribe(_ => resultCount++);

        source.OnNext(null!);

        await Assert.That(resultCount).IsEqualTo(0);
    }

    /// <summary>Copies observable values without an iterator allocation.</summary>
    /// <param name="values">The observable values to copy.</param>
    /// <returns>A mutable list containing the supplied values.</returns>
    private static List<IObservable<string?>> CopyObservables(IEnumerable<IObservable<string?>> values) => new(values);

    /// <summary>Supplies a reactive property for tests that observe collection items.</summary>
    private sealed class TestReactiveObject : ReactiveObject
    {
        /// <summary>Gets or sets the text that the tests observe and compare.</summary>
        public string? TestProperty
        {
            get => field;
            set => this.RaiseAndSetIfChanged(ref field, value);
        }
    }

    /// <summary>Supplies a reactive object for testing the setup-complete extensions.</summary>
    private sealed class TestRxObject : RxObject;
}
