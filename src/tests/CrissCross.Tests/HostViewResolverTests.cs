// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Tests.NavigationDoubles;

namespace CrissCross.Tests;

/// <summary>Checks how a navigation host finds a view.</summary>
public sealed class HostViewResolverTests
{
    /// <summary>The contract used by the tests.</summary>
    private const string Contract = "compact";

    /// <summary>Checks nothing is found without a locator.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithoutALocator_NothingIsFound()
    {
        using var model = new TargetModel();

        await Assert.That(HostViewResolver.Resolve(null, model, Contract)).IsNull();
        await Assert.That(HostViewResolver.ResolveRuntime(null, model, Contract)).IsNull();
    }

    /// <summary>Checks the view found by static type is used without a second lookup.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Resolve_TypedHit_IsUsed()
    {
        using var model = new TargetModel();
        var typed = new TargetView();
        var locator = new ScriptedViewLocator(typed, new TargetView());

        var view = HostViewResolver.Resolve(locator, model, Contract);

        await Assert.That(view).IsSameReferenceAs(typed);
        await Assert.That(locator.Contracts.SequenceEqual([Contract])).IsTrue();
    }

    /// <summary>Checks a miss by static type falls back to the runtime type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Resolve_TypedMiss_FallsBackToTheRuntimeType()
    {
        using var model = new TargetModel();
        var runtime = new TargetView();
        var locator = new ScriptedViewLocator(null, runtime);

        var view = HostViewResolver.Resolve(locator, model, Contract);

        await Assert.That(view).IsSameReferenceAs(runtime);
        await Assert.That(locator.Contracts.SequenceEqual([Contract, Contract])).IsTrue();
    }

    /// <summary>Checks the runtime lookup passes the contract on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResolveRuntime_PassesTheContract()
    {
        using var model = new TargetModel();
        var runtime = new TargetView();
        var locator = new ScriptedViewLocator(null, runtime);

        var view = HostViewResolver.ResolveRuntime(locator, model, Contract);

        await Assert.That(view).IsSameReferenceAs(runtime);
        await Assert.That(locator.Contracts.SequenceEqual([Contract])).IsTrue();
    }

    /// <summary>Checks a missing view model is looked up by type alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Resolve_WithoutAViewModel_LooksUpByType()
    {
        var locator = new ScriptedViewLocator(null, null);

        var view = HostViewResolver.Resolve<TargetModel>(locator, null, Contract);

        await Assert.That(view).IsNull();
    }
}
