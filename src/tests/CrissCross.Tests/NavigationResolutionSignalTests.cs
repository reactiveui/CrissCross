// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests for <see cref="NavigationResolutionSignal"/> and the direct resolutions behind it.</summary>
public sealed class NavigationResolutionSignalTests
{
    /// <summary>Checks each subscription resolves a new pair before it returns.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Subscribe_ResolvesANewPairEachTime()
    {
        var signal = CreateSignal(typeof(TestNavigationViewModel));
        List<NavigationResolution> resolutions = [];
        var completed = 0;
        for (var i = 0; i <= 1; i++)
        {
            using var subscription = signal.Subscribe(resolutions.Add, static error => throw error, () => completed++);
        }

        await Assert.That(resolutions.Count).IsEqualTo(completed);
        await Assert.That(ReferenceEquals(resolutions[0].View, resolutions[1].View)).IsFalse();
        await Assert.That(ReferenceEquals(resolutions[1].View.ViewModel, resolutions[1].ViewModel)).IsTrue();
    }

    /// <summary>Checks an unknown key reaches the observer as an error and nothing else follows it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Subscribe_SendsTheErrorOfAnUnknownKey()
    {
        Exception? reported = null;
        var others = 0;
        using var subscription = CreateSignal(typeof(string)).Subscribe(_ => others++, error => reported = error, () => others++);

        await Assert.That(reported).IsTypeOf<NavigationResolutionException>();
        await Assert.That(others).IsEqualTo(0);
    }

    /// <summary>Checks a missing observer is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Subscribe_RefusesAMissingObserver() =>
        await Assert.That(static () => CreateSignal(typeof(TestNavigationViewModel)).Subscribe(null!)).Throws<ArgumentNullException>();

    /// <summary>Checks a key is looked for among the view models and then among the views.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResolveEither_TakesAViewModelOrAView()
    {
        var navigator = CreateNavigator();
        var options = new NavigationRequestOptions { Parameter = navigator };
        var fromViewModel = navigator.ResolveEither(typeof(TestNavigationViewModel), options);
        var fromView = navigator.ResolveEither(typeof(TestNavigationView), options);

        await Assert.That(fromViewModel.View).IsTypeOf<TestNavigationView>();
        await Assert.That(fromView.ViewModel).IsTypeOf<TestNavigationViewModel>();
        await Assert.That(ReferenceEquals(fromView.Parameter, navigator)).IsTrue();
        await Assert.That(() => navigator.ResolveEither(typeof(string), options)).Throws<NavigationResolutionException>();
    }

    /// <summary>Creates a navigator that knows one pair.</summary>
    /// <returns>The navigator.</returns>
    private static BidirectionalNavigator CreateNavigator() =>
        (BidirectionalNavigator)new NavigationRegistry()
            .Register(static _ => new TestNavigationViewModel(), static _ => new TestNavigationView())
            .CreateNavigator();

    /// <summary>Creates a signal for a view model key.</summary>
    /// <param name="key">The key.</param>
    /// <returns>The signal.</returns>
    private static NavigationResolutionSignal CreateSignal(Type key) =>
        new(CreateNavigator(), NavigationSourceKind.ViewModel, key, null, new());
}
