// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Theme and background changes of <c>WindowBackgroundManager</c>.</summary>
public sealed partial class WindowBackgroundManagerPropertyTests
{
    /// <summary>Every theme and backdrop is taken by no window and by an unshown one, which stays unshown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BackgroundChanges_LeaveAnUnshownWindowUnshown()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Enum<ApplicationTheme>(), Gen.Enum<WindowBackdropType>(), Drawn.Of).Sample(
                static (theme, backdrop) =>
                {
                    System.Windows.Window window = new();
                    WindowBackgroundManager.UpdateBackground(null, theme, backdrop);
                    WindowBackgroundManager.RemoveDarkThemeFromWindow(null);
                    WindowBackgroundManager.UpdateBackground(window, theme, backdrop);
                    WindowBackgroundManager.RemoveDarkThemeFromWindow(window);
                    return !window.IsLoaded && !window.IsVisible;
                },
                threads: 1,
                iter: 15);
            return true;
        }
    }
}
