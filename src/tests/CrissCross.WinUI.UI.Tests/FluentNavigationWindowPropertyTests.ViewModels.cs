// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;
using Splat;

#if REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks where a window gets its view model from when it becomes active.</summary>
public sealed partial class FluentNavigationWindowPropertyTests
{
    /// <summary>A view model that was set stays, and without one the registered view model is used.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Activate_KeepsASetViewModelOrTakesTheRegisteredOne()
    {
        var registered = new WindowViewModel();
        var own = new WindowViewModel();
        AppLocator.CurrentMutable.RegisterConstant(registered);
        var keeping = OpenedWindows.Track(new FluentNavigationWindow<WindowViewModel> { Name = $"own-{Guid.NewGuid():N}", ViewModel = own });
        var taking = OpenedWindows.Track(new FluentNavigationWindow<WindowViewModel> { Name = $"registered-{Guid.NewGuid():N}" });

        var kept = await ActivateAndWait(keeping);
        var taken = await ActivateAndWait(taking);

        await Assert.That(kept).IsTrue();
        await Assert.That(taken).IsTrue();
        await Assert.That(keeping.ViewModel).IsSameReferenceAs(own);
        await Assert.That(taking.ViewModel).IsSameReferenceAs(registered);
    }

    /// <summary>Activates a window and waits until it has published the activation.</summary>
    /// <param name="window">The window.</param>
    /// <returns>True if the activation arrived in time.</returns>
    private static async Task<bool> ActivateAndWait(FluentNavigationWindow<WindowViewModel> window)
    {
        var activated = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var subscription = ((ICanActivate)window).Activated.Subscribe(_ => activated.TrySetResult());
        window.Activate();
        return await UiWait.Within(activated.Task);
    }

    /// <summary>The view model of the windows.</summary>
    private sealed partial class WindowViewModel : RxObject;
}
