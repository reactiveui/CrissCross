// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks a breadcrumb bar uses the host it was set up with last.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
[System.Diagnostics.DebuggerDisplay("BreadcrumbBarStatePropertyTests")]
public sealed class BreadcrumbBarStatePropertyTests
{
    /// <summary>Checks moving back is refused until the latest setup names a host.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateBack_NeedsTheLatestSetupToNameAHost() =>
        await Assert.That(static () => Gen.OneOf(Gen.Const(string.Empty), Gen.Const("host"), Gen.String).Array.Sample(
            static hosts =>
            {
                var bar = new BreadcrumbBar();
                var latest = string.Empty;
                foreach (var host in hosts)
                {
                    bar.SetupNavigation(host);
                    latest = host;
                }

                try
                {
                    return bar.NavigateBack() is null && latest.Length != 0;
                }
                catch (InvalidOperationException)
                {
                    return latest.Length == 0;
                }
            },
            threads: 1)).ThrowsNothing();
}
