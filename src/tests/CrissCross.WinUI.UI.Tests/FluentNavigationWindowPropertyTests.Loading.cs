// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using ReactiveUI;

#if REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what a window does once it is shown.</summary>
public sealed partial class FluentNavigationWindowPropertyTests
{
    /// <summary>A material chosen before the window is shown is applied once its content has loaded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WindowBackdropType_SetBeforeShowing_IsAppliedOnLoad()
    {
        using var window = OpenedWindows.Track(new FluentNavigationWindow());
        window.ExtendsContentIntoTitleBar = true;
        window.WindowBackdropType = WindowBackdropType.Mica;
        var before = window.SystemBackdrop;
        var chrome = (FrameworkElement)window.Chrome;

        window.Activate();
        var loaded = await TestWindow.WaitUntil(() => chrome.IsLoaded);

        await Assert.That(before).IsNull();
        await Assert.That(loaded).IsTrue();
        await Assert.That(window.SystemBackdrop is not null).IsEqualTo(WindowBackdrop.IsSupported(WindowBackdropType.Mica));
    }

    /// <summary>Activation is published to the activation streams, and disposing an active window publishes the loss.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Activate_PublishesToTheActivationStreams()
    {
        var window = OpenedWindows.Track(new FluentNavigationWindow { Name = $"active-{Guid.NewGuid():N}" });
        var activated = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var deactivations = 0;
        using var first = ((ICanActivate)window).Activated.Subscribe(_ => activated.TrySetResult());
        using var second = ((ICanActivate)window).Deactivated.Subscribe(_ => deactivations++);

        window.Activate();
        var arrived = await UiWait.Within(activated.Task);
        window.Dispose();

        await Assert.That(arrived).IsTrue();
        await Assert.That(deactivations).IsGreaterThanOrEqualTo(1);
    }

    /// <summary>The window asks for its messages under its name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Owner_IsTheNameOfTheWindow()
    {
        using var window = OpenedWindows.Track(new FluentNavigationWindow { Name = "owner" });

        await Assert.That(((ICanShowMessages)window).Owner).IsEqualTo("owner");
    }

    /// <summary>A missing title leaves the title bar empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_Null_EmptiesTheTitleBar()
    {
        using var window = OpenedWindows.Track(new FluentNavigationWindow { Title = "Named" });
        using var generic = OpenedWindows.Track(new FluentNavigationWindow<ReactiveTreeViewModel> { Title = "Named" });

        window.Title = null!;
        generic.Title = null!;

        await Assert.That(((FluentNavigationWindowChrome)window.Chrome).Title).IsEqualTo(string.Empty);
        await Assert.That(((FluentNavigationWindowChrome)generic.Chrome).Title).IsEqualTo(string.Empty);
    }
}
