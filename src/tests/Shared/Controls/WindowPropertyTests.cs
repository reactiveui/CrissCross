// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using Window = CrissCross.Reactive.WinUI.UI.Controls.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using Window = CrissCross.WinUI.UI.Controls.Window;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>Window</c>.</summary>
public sealed class WindowPropertyTests
{
    /// <summary>A window is named to message listeners by its name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Owner_IsTheNameOfTheWindow()
    {
        var window = new Window { Name = "owner" };
        ICanShowMessages requester = window;
        var owner = requester.Owner;
        window.Close();
        await Assert.That(owner == "owner").IsTrue();
    }
}
