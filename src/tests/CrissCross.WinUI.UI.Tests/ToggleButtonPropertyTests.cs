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
using ToggleButton = CrissCross.Reactive.WinUI.UI.Controls.ToggleButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using ToggleButton = CrissCross.WinUI.UI.Controls.ToggleButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="ToggleButton"/>.</summary>
public sealed class ToggleButtonPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ToggleButton(),
                SettingCheck.Of<ToggleButton, double>(
                    nameof(ToggleButton.ChevronSize),
                    ValidValues.Length,
                    static (owner, value) => owner.ChevronSize = value,
                    static owner => owner.ChevronSize),
                SettingCheck.Of<ToggleButton, double>(
                    nameof(ToggleButton.ChevronSize),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(ToggleButton.ChevronSizeProperty, value),
                    static owner => owner.ChevronSize)) > 0)).IsTrue();
}
