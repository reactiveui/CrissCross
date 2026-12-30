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
using CrissCross.Reactive.WinUI.UI.Controls;
using ControlResourceLimits = CrissCross.Reactive.WinUI.UI.ControlResourceLimits;
using SnackbarPresenter = CrissCross.Reactive.WinUI.UI.Controls.SnackbarPresenter;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using ControlResourceLimits = CrissCross.WinUI.UI.ControlResourceLimits;
using SnackbarPresenter = CrissCross.WinUI.UI.Controls.SnackbarPresenter;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="SnackbarPresenter"/>.</summary>
public sealed partial class SnackbarPresenterPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new SnackbarPresenter(),
                SettingCheck.Of<SnackbarPresenter, ControlResourceLimits?>(
                    nameof(SnackbarPresenter.ResourceLimits),
                    Gen.Const(static () => new ControlResourceLimits()).Null(),
                    static (owner, value) => owner.ResourceLimits = value,
                    static owner => owner.ResourceLimits),
                SettingCheck.Of<SnackbarPresenter, ControlResourceLimits?>(
                    nameof(SnackbarPresenter.ResourceLimits),
                    Gen.Const(static () => new ControlResourceLimits()).Null(),
                    static (owner, value) => owner.SetValue(SnackbarPresenter.ResourceLimitsProperty, value),
                    static owner => owner.ResourceLimits)) > 0)).IsTrue();
}
