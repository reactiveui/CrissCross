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
using GridView = CrissCross.Reactive.WinUI.UI.Controls.GridView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using GridView = CrissCross.WinUI.UI.Controls.GridView;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="GridView"/>.</summary>
public sealed partial class GridViewPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new GridView(),
                SettingCheck.Of<GridView, bool>(
                    nameof(GridView.AllowsColumnReorder),
                    Gen.Bool,
                    static (owner, value) => owner.AllowsColumnReorder = value,
                    static owner => owner.AllowsColumnReorder),
                SettingCheck.Of<GridView, bool>(
                    nameof(GridView.AllowsColumnReorder),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(GridView.AllowsColumnReorderProperty, value),
                    static owner => owner.AllowsColumnReorder),
                SettingCheck.Of<GridView, Style?>(
                    nameof(GridView.ColumnHeaderContainerStyle),
                    Gen.Const(static () => new Style()).Null(),
                    static (owner, value) => owner.ColumnHeaderContainerStyle = value,
                    static owner => owner.ColumnHeaderContainerStyle),
                SettingCheck.Of<GridView, Style?>(
                    nameof(GridView.ColumnHeaderContainerStyle),
                    Gen.Const(static () => new Style()).Null(),
                    static (owner, value) => owner.SetValue(GridView.ColumnHeaderContainerStyleProperty, value),
                    static owner => owner.ColumnHeaderContainerStyle),
                SettingCheck.Of<GridView, DataTemplate?>(
                    nameof(GridView.ColumnHeaderTemplate),
                    Gen.Const(static () => new DataTemplate()).Null(),
                    static (owner, value) => owner.ColumnHeaderTemplate = value,
                    static owner => owner.ColumnHeaderTemplate),
                SettingCheck.Of<GridView, DataTemplate?>(
                    nameof(GridView.ColumnHeaderTemplate),
                    Gen.Const(static () => new DataTemplate()).Null(),
                    static (owner, value) => owner.SetValue(GridView.ColumnHeaderTemplateProperty, value),
                    static owner => owner.ColumnHeaderTemplate),
                SettingCheck.Of<GridView, object?>(
                    nameof(GridView.ColumnHeaderToolTip),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.ColumnHeaderToolTip = value,
                    static owner => owner.ColumnHeaderToolTip),
                SettingCheck.Of<GridView, object?>(
                    nameof(GridView.ColumnHeaderToolTip),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(GridView.ColumnHeaderToolTipProperty, value),
                    static owner => owner.ColumnHeaderToolTip)) > 0)).IsTrue();
}
