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
using CrissCross.Reactive.WinUI.UI;
using HexColorTextBox = CrissCross.Reactive.WinUI.UI.HexColorTextBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using HexColorTextBox = CrissCross.WinUI.UI.HexColorTextBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="HexColorTextBox"/>.</summary>
public sealed partial class HexColorTextBoxPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new HexColorTextBox(),
                SettingCheck.Of<HexColorTextBox, bool>(
                    nameof(HexColorTextBox.ShowAlpha),
                    Gen.Bool,
                    static (owner, value) => owner.ShowAlpha = value,
                    static owner => owner.ShowAlpha),
                SettingCheck.Of<HexColorTextBox, bool>(
                    nameof(HexColorTextBox.ShowAlpha),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(HexColorTextBox.ShowAlphaProperty, value),
                    static owner => owner.ShowAlpha)) > 0)).IsTrue();
}
