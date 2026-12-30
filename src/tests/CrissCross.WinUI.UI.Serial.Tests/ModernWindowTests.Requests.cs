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

/// <summary>Checks which elements of a window answer app bar requests.</summary>
public sealed partial class ModernWindowTests
{
    /// <summary>A request for an element list, or to change the app bar, is answered by the registered window.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Requests_ForTheLists_AreThoseOfTheFirstWindow()
    {
        var window = new ModernWindow { Name = $"lists-{Guid.NewGuid():n}" };
        var host = new BarHost();
        var seen = string.Empty;

        try
        {
            host.ShowAppBar(false);
            host.AppBarIsSticky(true);
            var sticky = host.AppBarIsSticky();
            host.HideAppBar();
            var same = ReferenceEquals(host.AppBarRight(), window.AppBarRight)
                && ReferenceEquals(host.NavBarLeft(), window.NavBarLeft)
                && ReferenceEquals(host.NavBar(), window.NavBar)
                && ReferenceEquals(host.MainMenu(), window.MainMenu);
            seen = $"{sticky} {window.AppBarIsSticky} {same}";
        }
        finally
        {
            window.Close();
            window.Dispose();
        }

        await Assert.That(seen).IsEqualTo("True True True");
    }
}
