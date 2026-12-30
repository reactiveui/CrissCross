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
using ListView = CrissCross.Reactive.WinUI.UI.Controls.ListView;
using ListViewViewState = CrissCross.Reactive.WinUI.UI.Controls.ListViewViewState;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using GridView = CrissCross.WinUI.UI.Controls.GridView;
using ListView = CrissCross.WinUI.UI.Controls.ListView;
using ListViewViewState = CrissCross.WinUI.UI.Controls.ListViewViewState;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="ListView"/>.</summary>
public sealed partial class ListViewPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ListView(),
                SettingCheck.Of<ListView, ListViewViewState>(
                    nameof(ListView.ViewState),
                    Gen.Enum<ListViewViewState>(),
                    static (owner, value) => owner.ViewState = value,
                    static owner => owner.ViewState),
                SettingCheck.Of<ListView, ListViewViewState>(
                    nameof(ListView.ViewState),
                    Gen.Enum<ListViewViewState>(),
                    static (owner, value) => owner.SetValue(ListView.ViewStateProperty, value),
                    static owner => owner.ViewState),
                SettingCheck.Of<ListView, ControlTemplate?>(
                    nameof(ListView.GridViewTemplate),
                    Gen.Const(static () => new ControlTemplate()).Null(),
                    static (owner, value) => owner.GridViewTemplate = value,
                    static owner => owner.GridViewTemplate),
                SettingCheck.Of<ListView, ControlTemplate?>(
                    nameof(ListView.GridViewTemplate),
                    Gen.Const(static () => new ControlTemplate()).Null(),
                    static (owner, value) => owner.SetValue(ListView.GridViewTemplateProperty, value),
                    static owner => owner.GridViewTemplate)) > 0)).IsTrue();

    /// <summary>A new view keeps its value and selects the view state that fits it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task View_SelectsTheViewState()
    {
        var failures = 0;
        var inputs = 0;
        Gen.Select(Gen.Enum<ListViewViewState>(), Gen.Const(static () => new GridView()).Null(), Drawn.Of).Sample(
            (state, view) =>
            {
                inputs++;
                using var list = new ListView { ViewState = state, View = new() };
                list.View = view;
                var expected = view is null ? ListViewViewState.Default : ListViewViewState.GridView;
                failures += ReferenceEquals(list.View, view) && list.ViewState == expected ? 0 : 1;
            },
            threads: 1);
        _ = Task.CompletedTask;

        await Assert.That(failures).IsEqualTo(0);
        await Assert.That(inputs).IsGreaterThan(0);
    }
}
