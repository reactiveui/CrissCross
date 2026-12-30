// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks which of several windows answers app bar and busy requests.</summary>
public sealed partial class ModernWindowTests
{
    /// <summary>The first window answers the requests until it closes, and then the remaining window does.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Requests_MoveToTheRemainingWindow_WhenTheFirstCloses()
    {
        var name = $"modern-{Guid.NewGuid():n}";
        var first = new ModernWindow { Name = name };
        var second = new ModernWindow { Name = name };
        var host = new BarHost();
        var requester = new TestMessageWindow(name);
        var seen = string.Empty;

        try
        {
            host.ShowAppBar(true);
            requester.IsBusy("load", true, "loading");
            var atFirst = $"{ReferenceEquals(host.AppBarLeft(), first.AppBarLeft)} {first.AppBarIsSticky} {second.AppBarIsSticky} "
                + $"{first.BusyCalls.Count} {second.BusyCalls.Count}";
            requester.IsBusy("load", false);
            first.Close();
            first.Dispose();
            host.ShowAppBar(true);
            requester.IsBusy("load", true, "loading");
            seen = $"{atFirst}|{ReferenceEquals(host.AppBarLeft(), second.AppBarLeft)} {second.AppBarIsSticky} {second.BusyCalls.Count}";
            requester.IsBusy("load", false);
        }
        finally
        {
            first.Dispose();
            second.Close();
            second.Dispose();
        }

        await Assert.That(seen).IsEqualTo("True True False 1 0|True True 1");
    }

    /// <summary>Stands for a part of the application that asks an app bar to change.</summary>
    private sealed class BarHost : IHaveAppBar
    {
        /// <inheritdoc/>
        public bool AppBarIsSticky => false;
    }
}
