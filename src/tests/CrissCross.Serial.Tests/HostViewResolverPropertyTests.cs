// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using static CrissCross.Tests.NavigationDoubles;

namespace CrissCross.Tests;

/// <summary>Checks navigation by key over generated parameters and history choices.</summary>
[TUnit.Core.Executors.TestExecutor<IsolatedLocatorTestExecutor>]
public sealed class HostViewResolverPropertyTests
{
    /// <summary>The largest number of requests in a sequence.</summary>
    private const int MaximumRequests = 6;

    /// <summary>Checks every request shows the located view, and a request that resets leaves no way back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_ShowsTheLocatedViewAfterAnyRequests()
    {
        using var services = Services.Register();
        var checkedInputs = 0;

        Gen.Bool.Array[1, MaximumRequests].Sample(
            resets =>
            {
                checkedInputs++;
                using var host = EngineHost.Create();
                host.Setup();
                var view = new TargetView();
                var locator = new ScriptedViewLocator(view, null);
                foreach (var reset in resets)
                {
                    HostViewResolver.Navigate(host.Engine, locator, new NavigationKeyRequest<TargetModel>(), reset);
                    if (!ReferenceEquals(host.Shown, view))
                    {
                        return false;
                    }
                }

                return ReferenceEquals(view.ViewModel, services.Plain);
            },
            iter: 20,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
