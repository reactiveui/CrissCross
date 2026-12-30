// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Windowing;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the padding of a <see cref="ClientAreaBorder"/> in its window.</summary>
public sealed class ClientAreaBorderTests
{
    /// <summary>A border in a maximized window pads its content by what reaches past the screen, and not once restored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Padding_FollowsTheMaximizedWindow()
    {
        var border = new ClientAreaBorder();
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window { Content = border });
        window.Activate();
        _ = await TestWindow.WaitUntil(() => border.IsLoaded);
        var presenter = (OverlappedPresenter)window.AppWindow.Presenter;

        presenter.Maximize();
        _ = await TestWindow.WaitUntil(() => presenter.State == OverlappedPresenterState.Maximized);
        var workArea = DisplayArea.GetFromWindowId(window.AppWindow.Id, DisplayAreaFallback.Nearest).WorkArea;
        var expected = WindowPlacement.GetMaximizedPadding(
            window.AppWindow.ClientSize,
            new(workArea.Width, workArea.Height),
            border.XamlRoot.RasterizationScale);
        var padded = await TestWindow.WaitUntil(() => border.Padding == expected);
        presenter.Restore();
        var restored = await TestWindow.WaitUntil(() => border.Padding == default);

        await Assert.That(padded).IsTrue();
        await Assert.That(restored).IsTrue();
    }

    /// <summary>A border in no window follows none and keeps its padding.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Follow_NoWindow_KeepsThePadding()
    {
        const double padding = 3D;
        var border = new ClientAreaBorder { Padding = new(padding) };

        border.Follow(null);

        await Assert.That(border.Padding).IsEqualTo(new(padding));
    }

    /// <summary>The border draws its own line only where Windows draws none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetBorderState_DependsOnWhatWindowsDraws()
    {
        await Assert.That(ClientAreaBorder.GetBorderState(true)).IsEqualTo("SystemBorder");
        await Assert.That(ClientAreaBorder.GetBorderState(false)).IsEqualTo("DefaultBorder");
    }

    /// <summary>An element that is not shown has a scale of one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetRootScale_WithoutARoot_IsOne() => await Assert.That(WindowPlacement.GetRootScale(null)).IsEqualTo(1D);
}
