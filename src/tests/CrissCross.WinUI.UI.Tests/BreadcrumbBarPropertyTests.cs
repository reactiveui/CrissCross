// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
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
using BreadcrumbBar = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using BreadcrumbBar = CrissCross.WinUI.UI.Controls.BreadcrumbBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="BreadcrumbBar"/>.</summary>
public sealed partial class BreadcrumbBarPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new BreadcrumbBar(),
                SettingCheck.Of<BreadcrumbBar, ICommand?>(
                    nameof(BreadcrumbBar.Command),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.Command = value,
                    static owner => owner.Command),
                SettingCheck.Of<BreadcrumbBar, ICommand?>(
                    nameof(BreadcrumbBar.Command),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(BreadcrumbBar.CommandProperty, value),
                    static owner => owner.Command)) > 0)).IsTrue();
}
