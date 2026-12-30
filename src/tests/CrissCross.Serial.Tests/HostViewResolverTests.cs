// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Tests.NavigationDoubles;

namespace CrissCross.Tests;

/// <summary>Checks navigation by key, which asks the app for the view model.</summary>
[TUnit.Core.Executors.TestExecutor<IsolatedLocatorTestExecutor>]
public sealed class HostViewResolverTests
{
    /// <summary>Checks the registered view model and its view are shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_ShowsTheViewOfTheRegisteredViewModel()
    {
        using var services = Services.Register();
        using var host = EngineHost.Create();
        host.Setup();
        var view = new TargetView();

        HostViewResolver.Navigate(host.Engine, new ScriptedViewLocator(view, null), new NavigationKeyRequest<TargetModel>(), resetHistory: false);

        await Assert.That(host.Shown).IsSameReferenceAs(view);
        await Assert.That(view.ViewModel).IsSameReferenceAs(services.Plain);
    }
}
