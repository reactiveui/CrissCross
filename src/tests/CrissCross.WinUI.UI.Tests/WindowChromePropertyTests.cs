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
using WindowChrome = CrissCross.Reactive.WinUI.UI.Controls.WindowChrome;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using WindowChrome = CrissCross.WinUI.UI.Controls.WindowChrome;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="WindowChrome"/>.</summary>
public sealed class WindowChromePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new WindowChrome(),
                SettingCheck.Of<WindowChrome, string>(nameof(WindowChrome.Title), Gen.String, static (owner, value) => owner.Title = value, static owner => owner.Title),
                SettingCheck.Of<WindowChrome, string>(
                    nameof(WindowChrome.Title),
                    Gen.String,
                    static (owner, value) => owner.SetValue(WindowChrome.TitleProperty, value),
                    static owner => owner.Title)) > 0)).IsTrue();
}
