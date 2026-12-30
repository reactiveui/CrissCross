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
using GridViewColumn = CrissCross.Reactive.WinUI.UI.Controls.GridViewColumn;
using TextContentTemplateSelector = CrissCross.Reactive.WinUI.UI.Controls.TextContentTemplateSelector;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using GridViewColumn = CrissCross.WinUI.UI.Controls.GridViewColumn;
using TextContentTemplateSelector = CrissCross.WinUI.UI.Controls.TextContentTemplateSelector;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="GridViewColumn"/>.</summary>
public sealed partial class GridViewColumnPropertyTests
{
    /// <summary>The narrowest width of the generated columns. Smallest widths are up to it.</summary>
    private const double NarrowestWidth = 100D;

    /// <summary>The widest width of the generated columns. Largest widths start at it.</summary>
    private const double WidestWidth = 400D;

    /// <summary>The end of the generated largest widths.</summary>
    private const double LargestMaximum = 1000D;

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new GridViewColumn(),
                SettingCheck.Of<GridViewColumn, object?>(
                    nameof(GridViewColumn.Header),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.Header = value,
                    static owner => owner.Header),
                SettingCheck.Of<GridViewColumn, object?>(
                    nameof(GridViewColumn.Header),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(GridViewColumn.HeaderProperty, value),
                    static owner => owner.Header),
                SettingCheck.Of<GridViewColumn, DataTemplate?>(
                    nameof(GridViewColumn.HeaderTemplate),
                    Gen.Const(static () => new DataTemplate()).Null(),
                    static (owner, value) => owner.HeaderTemplate = value,
                    static owner => owner.HeaderTemplate),
                SettingCheck.Of<GridViewColumn, DataTemplate?>(
                    nameof(GridViewColumn.HeaderTemplate),
                    Gen.Const(static () => new DataTemplate()).Null(),
                    static (owner, value) => owner.SetValue(GridViewColumn.HeaderTemplateProperty, value),
                    static owner => owner.HeaderTemplate),
                SettingCheck.Of<GridViewColumn, Style?>(
                    nameof(GridViewColumn.HeaderContainerStyle),
                    Gen.Const(static () => new Style()).Null(),
                    static (owner, value) => owner.HeaderContainerStyle = value,
                    static owner => owner.HeaderContainerStyle),
                SettingCheck.Of<GridViewColumn, Style?>(
                    nameof(GridViewColumn.HeaderContainerStyle),
                    Gen.Const(static () => new Style()).Null(),
                    static (owner, value) => owner.SetValue(GridViewColumn.HeaderContainerStyleProperty, value),
                    static owner => owner.HeaderContainerStyle),
                SettingCheck.Of<GridViewColumn, DataTemplate?>(
                    nameof(GridViewColumn.CellTemplate),
                    Gen.Const(static () => new DataTemplate()).Null(),
                    static (owner, value) => owner.CellTemplate = value,
                    static owner => owner.CellTemplate),
                SettingCheck.Of<GridViewColumn, DataTemplate?>(
                    nameof(GridViewColumn.CellTemplate),
                    Gen.Const(static () => new DataTemplate()).Null(),
                    static (owner, value) => owner.SetValue(GridViewColumn.CellTemplateProperty, value),
                    static owner => owner.CellTemplate)) > 0)).IsTrue();

    /// <summary>Checks the settings from CellTemplateSelector on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromCellTemplateSelector_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new GridViewColumn(),
                SettingCheck.Of<GridViewColumn, DataTemplateSelector?>(
                    nameof(GridViewColumn.CellTemplateSelector),
                    Gen.Const(static () => (DataTemplateSelector)new TextContentTemplateSelector()).Null(),
                    static (owner, value) => owner.CellTemplateSelector = value,
                    static owner => owner.CellTemplateSelector),
                SettingCheck.Of<GridViewColumn, DataTemplateSelector?>(
                    nameof(GridViewColumn.CellTemplateSelector),
                    Gen.Const(static () => (DataTemplateSelector)new TextContentTemplateSelector()).Null(),
                    static (owner, value) => owner.SetValue(GridViewColumn.CellTemplateSelectorProperty, value),
                    static owner => owner.CellTemplateSelector),
                SettingCheck.Of<GridViewColumn, double>(
                    nameof(GridViewColumn.Width),
                    ValidValues.Between(NarrowestWidth, WidestWidth),
                    static (owner, value) => owner.Width = value,
                    static owner => owner.Width),
                SettingCheck.Of<GridViewColumn, double>(
                    nameof(GridViewColumn.Width),
                    ValidValues.Between(NarrowestWidth, WidestWidth),
                    static (owner, value) => owner.SetValue(GridViewColumn.WidthProperty, value),
                    static owner => owner.Width),
                SettingCheck.Of<GridViewColumn, double>(
                    nameof(GridViewColumn.MinWidth),
                    ValidValues.Between(0D, NarrowestWidth),
                    static (owner, value) => owner.MinWidth = value,
                    static owner => owner.MinWidth),
                SettingCheck.Of<GridViewColumn, double>(
                    nameof(GridViewColumn.MinWidth),
                    ValidValues.Between(0D, NarrowestWidth),
                    static (owner, value) => owner.SetValue(GridViewColumn.MinWidthProperty, value),
                    static owner => owner.MinWidth),
                SettingCheck.Of<GridViewColumn, double>(
                    nameof(GridViewColumn.MaxWidth),
                    ValidValues.Between(WidestWidth, LargestMaximum),
                    static (owner, value) => owner.MaxWidth = value,
                    static owner => owner.MaxWidth),
                SettingCheck.Of<GridViewColumn, double>(
                    nameof(GridViewColumn.MaxWidth),
                    ValidValues.Between(WidestWidth, LargestMaximum),
                    static (owner, value) => owner.SetValue(GridViewColumn.MaxWidthProperty, value),
                    static owner => owner.MaxWidth)) > 0)).IsTrue();

    /// <summary>A width outside the limits is brought to the nearest limit, whenever it is set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Width_IsKeptBetweenTheLimits() =>
        await Assert.That((SettingCheck.Clamps(
                static () => new GridViewColumn { MinWidth = NarrowestWidth, MaxWidth = WidestWidth },
                ValidValues.Length,
                static (owner, value) => owner.Width = value,
                static owner => owner.Width,
                static value => Math.Clamp(value, NarrowestWidth, WidestWidth)) > 0)).IsTrue();
}
