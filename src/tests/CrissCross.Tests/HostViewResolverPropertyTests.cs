// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using static CrissCross.Tests.NavigationDoubles;

namespace CrissCross.Tests;

/// <summary>Checks how a navigation host finds a view over generated hits and contracts.</summary>
public sealed class HostViewResolverPropertyTests
{
    /// <summary>Checks the static type hit wins, then the runtime hit, and every lookup carries the contract.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Resolve_PrefersTheStaticTypeHit()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Bool, Gen.Bool, Gen.String.Null(), Drawn.Of), static input =>
        {
            var (hasTyped, hasRuntime, contract) = input;
            using var model = new TargetModel();
            IViewFor? typed = hasTyped ? new TargetView() : null;
            IViewFor? runtime = hasRuntime ? new TargetView() : null;
            var locator = new ScriptedViewLocator(typed, runtime);

            var view = HostViewResolver.Resolve(locator, model, contract);

            return ReferenceEquals(view, typed ?? runtime) && locator.Contracts.TrueForAll(asked => asked == contract);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a runtime lookup gives exactly what the locator gives.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResolveRuntime_GivesTheLocatorsAnswer()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.Bool, Gen.String.Null(), Drawn.Of), static input =>
        {
            var (hasRuntime, contract) = input;
            using var model = new TargetModel();
            IViewFor? runtime = hasRuntime ? new TargetView() : null;
            var locator = new ScriptedViewLocator(new TargetView(), runtime);

            var view = HostViewResolver.ResolveRuntime(locator, model, contract);

            return ReferenceEquals(view, runtime) && locator.Contracts is [var asked] && asked == contract;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
