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
using DropDownButton = CrissCross.Reactive.WinUI.UI.Controls.DropDownButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using DropDownButton = CrissCross.WinUI.UI.Controls.DropDownButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="DropDownButton"/>.</summary>
public sealed partial class DropDownButtonPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new DropDownButton(),
                SettingCheck.Of<DropDownButton, bool>(
                    nameof(DropDownButton.IsDropDownOpen),
                    Gen.Bool,
                    static (owner, value) => owner.IsDropDownOpen = value,
                    static owner => owner.IsDropDownOpen),
                SettingCheck.Of<DropDownButton, bool>(
                    nameof(DropDownButton.IsDropDownOpen),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(DropDownButton.IsDropDownOpenProperty, value),
                    static owner => owner.IsDropDownOpen)) > 0)).IsTrue();
}
