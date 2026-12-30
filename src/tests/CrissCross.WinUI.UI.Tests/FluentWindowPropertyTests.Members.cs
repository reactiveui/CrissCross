// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using FluentWindow = CrissCross.Reactive.WinUI.UI.Controls.FluentWindow;
using WindowBackdropType = CrissCross.Reactive.WinUI.UI.Controls.WindowBackdropType;
using WindowCornerPreference = CrissCross.Reactive.WinUI.UI.Controls.WindowCornerPreference;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using FluentWindow = CrissCross.WinUI.UI.Controls.FluentWindow;
using WindowBackdropType = CrissCross.WinUI.UI.Controls.WindowBackdropType;
using WindowCornerPreference = CrissCross.WinUI.UI.Controls.WindowCornerPreference;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>FluentWindow</c>.</summary>
public sealed partial class FluentWindowPropertyTests
{
    /// <summary>Settings of a window that is not loaded are kept without touching the window, and the title bar follows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnBackdropTypeChangedAndOnCornerPreferenceChangedAndOnExtendsContentIntoTitleBarChanged_KeepTheSettings() =>
        await Assert.That(await UiProperty.SampleWindows(
            Gen.Select(Gen.Enum<WindowBackdropType>(), Gen.Enum<WindowCornerPreference>(), Gen.Bool, Drawn.Of),
            static input =>
            {
                var (backdrop, corner, extends) = input;
                var window = OpenedWindows.Track(new FluentWindow { WindowBackdropType = backdrop, WindowCornerPreference = corner, ExtendsContentIntoTitleBar = extends });
                var kept = window.WindowBackdropType == backdrop && window.WindowCornerPreference == corner && window.ExtendsContentIntoTitleBar == extends;
                window.Close();
                return kept;
            })).IsTrue();
}
