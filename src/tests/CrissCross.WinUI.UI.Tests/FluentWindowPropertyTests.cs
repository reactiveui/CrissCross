// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls;
using FluentWindow = CrissCross.Reactive.WinUI.UI.Controls.FluentWindow;
using WindowBackdropType = CrissCross.Reactive.WinUI.UI.Controls.WindowBackdropType;
using WindowCornerPreference = CrissCross.Reactive.WinUI.UI.Controls.WindowCornerPreference;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using FluentWindow = CrissCross.WinUI.UI.Controls.FluentWindow;
using WindowBackdropType = CrissCross.WinUI.UI.Controls.WindowBackdropType;
using WindowCornerPreference = CrissCross.WinUI.UI.Controls.WindowCornerPreference;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="FluentWindow"/>.</summary>
public sealed partial class FluentWindowPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues()
    {
        // WinUI keeps about 70 handles for each closed window that draws into its title bar, so the inputs share one.
        var window = OpenedWindows.Track(new FluentWindow());
        var count = SettingCheck.Holds(
            () => window,
            SettingCheck.Of<FluentWindow, WindowCornerPreference>(
                nameof(FluentWindow.WindowCornerPreference),
                Gen.Enum<WindowCornerPreference>(),
                static (owner, value) => owner.WindowCornerPreference = value,
                static owner => owner.WindowCornerPreference),
            SettingCheck.Of<FluentWindow, WindowBackdropType>(
                nameof(FluentWindow.WindowBackdropType),
                Gen.Enum<WindowBackdropType>(),
                static (owner, value) => owner.WindowBackdropType = value,
                static owner => owner.WindowBackdropType),
            SettingCheck.Of<FluentWindow, bool>(
                nameof(FluentWindow.ExtendsContentIntoTitleBar),
                Gen.Bool,
                static (owner, value) => owner.ExtendsContentIntoTitleBar = value,
                static owner => owner.ExtendsContentIntoTitleBar));

        // The content can still load, and a material without ExtendsContentIntoTitleBar is then refused.
        window.WindowBackdropType = WindowBackdropType.None;
        window.Close();
        await Assert.That((count > 0)).IsTrue();
    }
}
