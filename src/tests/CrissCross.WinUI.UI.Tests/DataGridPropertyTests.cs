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
using DataGrid = CrissCross.Reactive.WinUI.UI.Controls.DataGrid;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using DataGrid = CrissCross.WinUI.UI.Controls.DataGrid;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="DataGrid"/>.</summary>
public sealed class DataGridPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new DataGrid(),
                SettingCheck.Of<DataGrid, Style?>(
                    nameof(DataGrid.CheckBoxColumnElementStyle),
                    Gen.Const(static () => new Style()).Null(),
                    static (owner, value) => owner.CheckBoxColumnElementStyle = value,
                    static owner => owner.CheckBoxColumnElementStyle),
                SettingCheck.Of<DataGrid, Style?>(
                    nameof(DataGrid.CheckBoxColumnElementStyle),
                    Gen.Const(static () => new Style()).Null(),
                    static (owner, value) => owner.SetValue(DataGrid.CheckBoxColumnElementStyleProperty, value),
                    static owner => owner.CheckBoxColumnElementStyle),
                SettingCheck.Of<DataGrid, Style?>(
                    nameof(DataGrid.CheckBoxColumnEditingElementStyle),
                    Gen.Const(static () => new Style()).Null(),
                    static (owner, value) => owner.CheckBoxColumnEditingElementStyle = value,
                    static owner => owner.CheckBoxColumnEditingElementStyle),
                SettingCheck.Of<DataGrid, Style?>(
                    nameof(DataGrid.CheckBoxColumnEditingElementStyle),
                    Gen.Const(static () => new Style()).Null(),
                    static (owner, value) => owner.SetValue(DataGrid.CheckBoxColumnEditingElementStyleProperty, value),
                    static owner => owner.CheckBoxColumnEditingElementStyle)) > 0)).IsTrue();
}
