// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what dismisses the suggestions when the window of the box changes.</summary>
public sealed partial class AutoSuggestBoxTests
{
    /// <summary>The width of the window before it changes.</summary>
    private const int FirstWindowWidth = 600;

    /// <summary>The width that the window changes to.</summary>
    private const int SecondWindowWidth = 700;

    /// <summary>The width that the window changes to after watching stopped.</summary>
    private const int ThirdWindowWidth = 650;

    /// <summary>How far the window moves.</summary>
    private const int Step = 40;

    /// <summary>The height of the window.</summary>
    private const int WindowHeight = 400;

    /// <summary>A window that moves or changes size dismisses, until watching stops.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task WindowDismissal_MovedOrResizedWindow_Dismisses()
    {
        var seen = string.Empty;
        var content = new Grid();
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window { Content = content });
        window.AppWindow.Resize(new(FirstWindowWidth, WindowHeight));
        window.Activate();
        try
        {
            _ = await TestWindow.WaitUntil(() => content.IsLoaded);
            var dismissed = 0;
            var dismissal = new WindowDismissal(content.XamlRoot, () => dismissed++, static () => { });

            // Subscribed after the dismissal, so it hears a change of the root after the dismissal did.
            var rootChanges = 0;
            content.XamlRoot.Changed += (_, _) => rootChanges++;
            window.AppWindow.Move(new(window.AppWindow.Position.X + Step, window.AppWindow.Position.Y + Step));
            var moved = await TestWindow.WaitUntil(() => dismissed > 0);
            var before = dismissed;
            var changesBefore = rootChanges;
            window.AppWindow.Resize(new(SecondWindowWidth, WindowHeight));
            var resized = await TestWindow.WaitUntil(() => dismissed > before && rootChanges > changesBefore);
            dismissal.Stop();
            var stopped = dismissed;
            changesBefore = rootChanges;
            window.AppWindow.Resize(new(ThirdWindowWidth, WindowHeight));
            _ = await TestWindow.WaitUntil(() => rootChanges > changesBefore);
            seen = $"{moved} {resized} {dismissed == stopped}";
        }
        finally
        {
            window.Close();
        }

        await Assert.That(seen).IsEqualTo("True True True");
    }

    /// <summary>Only a change of position or size dismisses.</summary>
    /// <param name="moved">Whether the window moved.</param>
    /// <param name="resized">Whether the window changed its size.</param>
    /// <param name="expected">How often the action runs.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false, false, 0)]
    [Arguments(true, false, 1)]
    [Arguments(false, true, 1)]
    [Arguments(true, true, 1)]
    public async Task WindowDismissal_OnFrameChanged_DismissesForTheFrameOnly(bool moved, bool resized, int expected)
    {
        var dismissed = 0;
        var content = new Grid();
        await TestWindow.Show(content, () =>
        {
            var dismissal = new WindowDismissal(content.XamlRoot, null, null, () => dismissed++, static () => { });
            dismissal.OnFrameChanged(moved, resized);
            dismissal.Stop();
        });

        await Assert.That(dismissed).IsEqualTo(expected);
    }
}
