// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="RxObjectOperations"/>.</summary>
public sealed class RxObjectOperationsTests
{
    /// <summary>Checks a new state has no display name and live, empty resources.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateState_HasNoNameAndEmptyResources()
    {
        var state = RxObjectOperations.CreateState();

        await Assert.That(state.DisplayName).IsNull();
        await Assert.That(state.Disposables.Count).IsEqualTo(0);
        await Assert.That(state.Disposables.IsDisposed).IsFalse();
    }

    /// <summary>Checks the name is the full runtime type name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetName_ReturnsFullTypeName() =>
        await Assert.That(RxObjectOperations.GetName(this)).IsEqualTo(typeof(RxObjectOperationsTests).FullName);

    /// <summary>Checks a missing owner is rejected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetName_NullOwner_Throws() =>
        await Assert.That(static () => RxObjectOperations.GetName(null!)).Throws<ArgumentNullException>();

    /// <summary>Checks the changing notification sees the old name and the changed notification the new one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetDisplayName_RaisesAroundTheChange()
    {
        using var model = new ForwardingViewModel { DisplayName = "old" };
        List<string> seen = [];
        model.PropertyChanging += (_, e) => seen.Add($"changing {e.PropertyName} {model.DisplayName}");
        model.PropertyChanged += (_, e) => seen.Add($"changed {e.PropertyName} {model.DisplayName}");

        model.DisplayName = "new";

        await Assert.That(string.Join(";", seen)).IsEqualTo("changing DisplayName old;changed DisplayName new");
    }

    /// <summary>Checks setting the current name raises nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetDisplayName_SameName_RaisesNothing()
    {
        using var model = new ForwardingViewModel { DisplayName = "same" };
        var raised = 0;
        model.PropertyChanged += (_, _) => raised++;

        model.DisplayName = "same";

        await Assert.That(raised).IsEqualTo(0);
    }

    /// <summary>Checks a missing owner is rejected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetDisplayName_NullOwner_Throws() =>
        await Assert.That(static () => SetNameWithoutOwner()).Throws<ArgumentNullException>();

    /// <summary>Checks only a managed disposal releases the resources.</summary>
    /// <param name="disposing">Whether managed resources are released.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Dispose_ReleasesOnlyWhenDisposing(bool disposing)
    {
        var state = RxObjectOperations.CreateState();

        RxObjectOperations.Dispose(in state, disposing);
        RxObjectOperations.Dispose(in state, disposing);

        await Assert.That(RxObjectOperations.IsDisposed(in state)).IsEqualTo(disposing);
    }

    /// <summary>Checks a forwarding view model works with the mixins that accept any <see cref="IRxObject"/>.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ForwardingViewModel_WorksWithToListOfObservables()
    {
        using var model = new ForwardingViewModel { DisplayName = "first" };
        using var items = new StateSignal<IEnumerable<ForwardingViewModel>>([model]);
        List<string?> names = [];

        using var subscription = items
            .ToListOfObservables(static item => item.WhenAnyValue(static x => x.DisplayName))
            .Subscribe(observables => SubscribeAll(observables, names, model.Disposables));
        model.DisplayName = "second";

        await Assert.That(string.Join(";", names)).IsEqualTo("first;second");
    }

    /// <summary>Records every value of each observable.</summary>
    /// <param name="observables">The observables.</param>
    /// <param name="names">Receives the values.</param>
    /// <param name="disposables">Holds the subscriptions.</param>
    private static void SubscribeAll(IEnumerable<IObservable<string?>> observables, List<string?> names, CompositeDisposable disposables)
    {
        foreach (var observable in observables)
        {
            _ = observable.Subscribe(names.Add).DisposeWith(disposables);
        }
    }

    /// <summary>Sets a display name with no owner to notify.</summary>
    private static void SetNameWithoutOwner()
    {
        var state = RxObjectOperations.CreateState();
        RxObjectOperations.SetDisplayName(null!, ref state, "name");
    }
}
