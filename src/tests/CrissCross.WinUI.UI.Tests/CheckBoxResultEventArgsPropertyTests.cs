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
using CheckBoxResultEventArgs = CrissCross.Reactive.WinUI.UI.Controls.CheckBoxResultEventArgs;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CheckBoxResultEventArgs = CrissCross.WinUI.UI.Controls.CheckBoxResultEventArgs;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="CheckBoxResultEventArgs"/>.</summary>
public sealed class CheckBoxResultEventArgsPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CheckBoxResultEventArgs(),
                SettingCheck.Of<CheckBoxResultEventArgs, bool>(
                    nameof(CheckBoxResultEventArgs.Checked),
                    Gen.Bool,
                    static (owner, value) => owner.Checked = value,
                    static owner => owner.Checked),
                SettingCheck.Of<CheckBoxResultEventArgs, bool>(
                    nameof(CheckBoxResultEventArgs.UserClicked),
                    Gen.Bool,
                    static (owner, value) => owner.UserClicked = value,
                    static owner => owner.UserClicked)) > 0)).IsTrue();
}
