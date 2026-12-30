// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Xaml.Media;
#if REACTIVE_SHIM
using NativeGrid = Microsoft.UI.Xaml.Controls.Grid;
using NativeWindow = Microsoft.UI.Xaml.Window;
using WindowBackdrop = CrissCross.Reactive.WinUI.UI.Controls.WindowBackdrop;
using WindowBackdropType = CrissCross.Reactive.WinUI.UI.Controls.WindowBackdropType;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NativeGrid = Microsoft.UI.Xaml.Controls.Grid;
using NativeWindow = Microsoft.UI.Xaml.Window;
using WindowBackdrop = CrissCross.WinUI.UI.Controls.WindowBackdrop;
using WindowBackdropType = CrissCross.WinUI.UI.Controls.WindowBackdropType;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>WindowBackdrop</c>.</summary>
public sealed class WindowBackdropPropertyTests
{
    /// <summary>A supported backdrop is put on the window, and removing it leaves none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsSupportedAndApplyBackdropAndRemoveBackdrop_SetTheBackdropOfTheWindow() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Enum<WindowBackdropType>(),
            static (_, type) =>
            {
                var window = OpenedWindows.Track(new NativeWindow());
                var supported = WindowBackdrop.IsSupported(type);
                var applied = WindowBackdrop.ApplyBackdrop(window, type) == supported;
                var kind = window.SystemBackdrop switch
                {
                    MicaBackdrop mica => mica.Kind == MicaKind.BaseAlt ? type == WindowBackdropType.Tabbed : type is WindowBackdropType.Mica or WindowBackdropType.Auto,
                    DesktopAcrylicBackdrop => type == WindowBackdropType.Acrylic,
                    _ => !supported || type is WindowBackdropType.None,
                };
                var removed = WindowBackdrop.RemoveBackdrop(window) && window.SystemBackdrop is null;
                window.Close();
                return applied && kind && removed
                    && !WindowBackdrop.ApplyBackdrop((NativeWindow?)null, type) && !WindowBackdrop.RemoveBackdrop((NativeWindow?)null)
                    && !WindowBackdrop.ApplyBackdrop((nint)0, type) && !WindowBackdrop.RemoveBackdrop((nint)0);
            })).IsTrue();

    /// <summary>Removing the backgrounds clears the root of the window and extends it into the title bar.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveBackgroundAndRemoveTitlebarBackgroundAndApplyCornerPreference_ChangeTheWindow() =>
        await Assert.That(await UiProperty.Sample(
            static () => new NativeWindow(),
            Gen.Bool,
            static (window, filled) =>
            {
                var root = new NativeGrid { Background = new SolidColorBrush(Microsoft.UI.Colors.Red) };
                window.Content = filled ? root : null;
                var cleared = WindowBackdrop.RemoveBackground(window) == filled && (!filled || root.Background is null);
                var extended = WindowBackdrop.RemoveTitlebarBackground(window) && window.ExtendsContentIntoTitleBar;
                return cleared && extended
                    && !WindowBackdrop.RemoveBackground(null) && !WindowBackdrop.RemoveTitlebarBackground(null)
                    && !WindowBackdrop.ApplyCornerPreference(null, default);
            })).IsTrue();
}
