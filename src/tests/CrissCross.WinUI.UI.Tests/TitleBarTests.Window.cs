// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Windowing;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using TitleBar = CrissCross.Reactive.WinUI.UI.Controls.TitleBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using TitleBar = CrissCross.WinUI.UI.Controls.TitleBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the buttons of <see cref="TitleBar"/> in a registered window.</summary>
public sealed partial class TitleBarTests
{
    /// <summary>The part of the minimize button.</summary>
    private const string Minimize = "PART_MinimizeButton";

    /// <summary>The part of the maximize button.</summary>
    private const string Maximize = "PART_MaximizeButton";

    /// <summary>The part of the close button.</summary>
    private const string CloseName = "PART_CloseButton";

    /// <summary>Each button raises its event and changes the window, or runs the action that replaces it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Buttons_ChangeTheWindow()
    {
        var seen = string.Empty;
        var bar = new TitleBar { Title = "Title", ShowHelp = true, CanMaximize = true };
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window { Content = bar });
        UiApplication.Current.RegisterWindow(window);
        var closed = false;
        window.Closed += (_, _) => closed = true;
        window.Activate();
        _ = await TestWindow.WaitUntil(() => Part(bar, CloseName) is not null);
        List<string> heard = [];
        bar.HelpClicked += (_, _) => heard.Add("help");
        bar.MinimizeClicked += (_, _) => heard.Add("minimize");
        bar.MaximizeClicked += (_, _) => heard.Add("maximize");
        bar.CloseClicked += (_, _) => heard.Add("close");
        var presenter = (OverlappedPresenter)window.AppWindow.Presenter;

        Click(bar, "PART_HelpButton");
        bar.MinimizeActionOverride = (_, target) => heard.Add($"own-minimize {ReferenceEquals(target, window)}");
        bar.MaximizeActionOverride = (_, target) => heard.Add($"own-maximize {ReferenceEquals(target, window)}");
        Click(bar, Minimize);
        Click(bar, Maximize);
        bar.CanMaximize = false;
        Click(bar, Maximize);
        bar.CanMaximize = true;
        bar.MinimizeActionOverride = null;
        bar.MaximizeActionOverride = null;
        Click(bar, Maximize);
        var maximized = await TestWindow.WaitUntil(() => bar.IsMaximized);
        Click(bar, Maximize);
        var restored = await TestWindow.WaitUntil(() => !bar.IsMaximized);
        Click(bar, Minimize);
        var minimized = await TestWindow.WaitUntil(() => presenter.State == OverlappedPresenterState.Minimized);
        presenter.Restore();
        Click(bar, CloseName);
        var gone = await TestWindow.WaitUntil(() => closed);
        seen = $"{maximized} {restored} {minimized} {gone} {string.Join(",", heard)}";

        await Assert.That(seen).IsEqualTo(
            "True True True True help,minimize,own-minimize True,maximize,own-maximize True,maximize,maximize,maximize,minimize,close");
    }

    /// <summary>Gets a button of the template.</summary>
    /// <param name="bar">The title bar.</param>
    /// <param name="name">The name of the part.</param>
    /// <returns>The button, or null before the template is applied.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static TitleBarButton? Part(TitleBar bar, string name) => TestWindow.Find<TitleBarButton>(bar, name);

    /// <summary>Clicks a button of the template.</summary>
    /// <param name="bar">The title bar.</param>
    /// <param name="name">The name of the part.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Click(TitleBar bar, string name) => Part(bar, name)!.InvokeClick();
}
