// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ReactivePage</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class ReactivePagePropertyTests
#else
public sealed partial class ReactivePagePropertyTests
#endif
{
    /// <summary>A new page has no view model through the plain interface.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewModel_OfANewPage_IsNothingThroughThePlainInterface()
    {
        var page = new Controls.ReactivePage<Controls.ReactiveTreeViewModel>() as IViewFor;
        await Assert.That(page.ViewModel is null).IsTrue();
    }
}
