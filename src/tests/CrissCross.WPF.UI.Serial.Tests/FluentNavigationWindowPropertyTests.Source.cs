// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Interop;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the window once it has a template and a handle.</summary>
public sealed partial class FluentNavigationWindowPropertyTests
{
    /// <summary>A window with a handle and a template applies its settings and reports its name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnSourceInitialized_AppliesTheSettings()
    {
        FluentNavigationWindow window = new() { Name = "fluent" };
        var handle = new WindowInteropHelper(window).EnsureHandle();
        _ = window.ApplyTemplate();
        window.OnApplyTemplate();
        var owner = ((ICanShowMessages)window).Owner;
        window.Close();
        await Assert.That(handle != IntPtr.Zero && owner == "fluent").IsTrue();
    }
}
