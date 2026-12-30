// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using static CrissCross.Tests.NavigationDoubles;

namespace CrissCross.Tests;

/// <summary>Checks the registry shorthands.</summary>
public sealed class NavigationRegistryExtensionsPropertyTests
{
    /// <summary>Checks the shorthands register with no contract and create a navigator with no services.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Shorthands_UseNoContract()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.OptionalText, static contract =>
        {
            var registry = new NavigationRegistry();
            _ = registry.Register<TargetModel, TargetView>(static _ => new(), static _ => new());
            NavigationResolution? resolution = null;
            Exception? error = null;
            using var subscription = registry.CreateNavigator()
                .NavigateViewModel(typeof(TargetModel), new() { Contract = contract })
                .Subscribe(result => resolution = result, failure => error = failure);
            return string.IsNullOrWhiteSpace(contract)
                ? resolution is { Contract: null, ViewModel: TargetModel } && error is null
                : resolution is null && error is NavigationResolutionException;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks the shorthands require a registry and both factories.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullArguments_AreRejected()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Bool, static unused =>
        {
            var registry = new NavigationRegistry();
            INavigationRegistry missing = null!;
            return Nulls.Rejected(() => _ = missing.Register<TestNavigationViewModel, TestNavigationView>(static _ => new(), static _ => new()), Nulls.Registry)
                && Nulls.Rejected(() => _ = missing.CreateNavigator(), Nulls.Registry)
                && Nulls.Rejected(() => _ = registry.Register<TestNavigationViewModel, TestNavigationView>(null!, static _ => new()), Nulls.CreateViewModel)
                && Nulls.Rejected(() => _ = registry.Register<TestNavigationViewModel, TestNavigationView>(static _ => new(), null!), Nulls.CreateView);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
