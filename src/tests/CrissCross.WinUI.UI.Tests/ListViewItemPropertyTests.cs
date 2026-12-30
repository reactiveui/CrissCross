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
using ListViewItem = CrissCross.Reactive.WinUI.UI.Controls.ListViewItem;
using ListViewViewState = CrissCross.Reactive.WinUI.UI.Controls.ListViewViewState;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using GridView = CrissCross.WinUI.UI.Controls.GridView;
using ListViewItem = CrissCross.WinUI.UI.Controls.ListViewItem;
using ListViewViewState = CrissCross.WinUI.UI.Controls.ListViewViewState;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="ListViewItem"/>.</summary>
public sealed class ListViewItemPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ListViewItem(),
                SettingCheck.Of<ListViewItem, ListViewViewState>(
                    nameof(ListViewItem.ViewState),
                    Gen.Enum<ListViewViewState>(),
                    static (owner, value) => owner.ViewState = value,
                    static owner => owner.ViewState),
                SettingCheck.Of<ListViewItem, ListViewViewState>(
                    nameof(ListViewItem.ViewState),
                    Gen.Enum<ListViewViewState>(),
                    static (owner, value) => owner.SetValue(ListViewItem.ViewStateProperty, value),
                    static owner => owner.ViewState),
                SettingCheck.Of<ListViewItem, ControlTemplate?>(
                    nameof(ListViewItem.GridViewTemplate),
                    Gen.Const(static () => new ControlTemplate()).Null(),
                    static (owner, value) => owner.GridViewTemplate = value,
                    static owner => owner.GridViewTemplate),
                SettingCheck.Of<ListViewItem, ControlTemplate?>(
                    nameof(ListViewItem.GridViewTemplate),
                    Gen.Const(static () => new ControlTemplate()).Null(),
                    static (owner, value) => owner.SetValue(ListViewItem.GridViewTemplateProperty, value),
                    static owner => owner.GridViewTemplate),
                SettingCheck.Of<ListViewItem, GridView?>(
                    nameof(ListViewItem.View),
                    Gen.Const(static () => new GridView()).Null(),
                    static (owner, value) => owner.View = value,
                    static owner => owner.View),
                SettingCheck.Of<ListViewItem, GridView?>(
                    nameof(ListViewItem.View),
                    Gen.Const(static () => new GridView()).Null(),
                    static (owner, value) => owner.SetValue(ListViewItem.ViewProperty, value),
                    static owner => owner.View)) > 0)).IsTrue();
}
