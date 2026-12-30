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
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI.Controls;
using FilterBar = CrissCross.Reactive.WinUI.UI.Controls.FilterBar;
using SearchQueryState = CrissCross.Reactive.SearchQueryState;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross;
using CrissCross.WinUI.UI.Controls;
using FilterBar = CrissCross.WinUI.UI.Controls.FilterBar;
using SearchQueryState = CrissCross.SearchQueryState;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="FilterBar"/>.</summary>
public sealed class FilterBarPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new FilterBar(),
                SettingCheck.Of<FilterBar, SearchQueryState?>(
                    nameof(FilterBar.QueryState),
                    Gen.Const(static () => new SearchQueryState()).Null(),
                    static (owner, value) => owner.QueryState = value,
                    static owner => owner.QueryState),
                SettingCheck.Of<FilterBar, SearchQueryState?>(
                    nameof(FilterBar.QueryState),
                    Gen.Const(static () => new SearchQueryState()).Null(),
                    static (owner, value) => owner.SetValue(FilterBar.QueryStateProperty, value),
                    static owner => owner.QueryState),
                SettingCheck.Of<FilterBar, ICommand?>(
                    nameof(FilterBar.RemoveFilterCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.RemoveFilterCommand = value,
                    static owner => owner.RemoveFilterCommand),
                SettingCheck.Of<FilterBar, ICommand?>(
                    nameof(FilterBar.RemoveFilterCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(FilterBar.RemoveFilterCommandProperty, value),
                    static owner => owner.RemoveFilterCommand),
                SettingCheck.Of<FilterBar, ICommand?>(
                    nameof(FilterBar.ClearAllCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.ClearAllCommand = value,
                    static owner => owner.ClearAllCommand),
                SettingCheck.Of<FilterBar, ICommand?>(
                    nameof(FilterBar.ClearAllCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(FilterBar.ClearAllCommandProperty, value),
                    static owner => owner.ClearAllCommand)) > 0)).IsTrue();
}
