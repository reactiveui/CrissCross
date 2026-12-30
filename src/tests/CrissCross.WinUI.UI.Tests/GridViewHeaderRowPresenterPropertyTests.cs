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
using GridViewHeaderRowPresenter = CrissCross.Reactive.WinUI.UI.Controls.GridViewHeaderRowPresenter;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using GridViewHeaderRowPresenter = CrissCross.WinUI.UI.Controls.GridViewHeaderRowPresenter;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="GridViewHeaderRowPresenter"/>.</summary>
public sealed partial class GridViewHeaderRowPresenterPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new GridViewHeaderRowPresenter(),
                SettingCheck.Of<GridViewHeaderRowPresenter, ControlTemplate?>(
                    nameof(GridViewHeaderRowPresenter.IndicatorTemplate),
                    Gen.Const(static () => new ControlTemplate()).Null(),
                    static (owner, value) => owner.IndicatorTemplate = value,
                    static owner => owner.IndicatorTemplate),
                SettingCheck.Of<GridViewHeaderRowPresenter, ControlTemplate?>(
                    nameof(GridViewHeaderRowPresenter.IndicatorTemplate),
                    Gen.Const(static () => new ControlTemplate()).Null(),
                    static (owner, value) => owner.SetValue(GridViewHeaderRowPresenter.IndicatorTemplateProperty, value),
                    static owner => owner.IndicatorTemplate),
                SettingCheck.Of<GridViewHeaderRowPresenter, double>(
                    nameof(GridViewHeaderRowPresenter.HorizontalOffset),
                    ValidValues.Number,
                    static (owner, value) => owner.HorizontalOffset = value,
                    static owner => owner.HorizontalOffset),
                SettingCheck.Of<GridViewHeaderRowPresenter, double>(
                    nameof(GridViewHeaderRowPresenter.HorizontalOffset),
                    ValidValues.Number,
                    static (owner, value) => owner.SetValue(GridViewHeaderRowPresenter.HorizontalOffsetProperty, value),
                    static owner => owner.HorizontalOffset)) > 0)).IsTrue();
}
