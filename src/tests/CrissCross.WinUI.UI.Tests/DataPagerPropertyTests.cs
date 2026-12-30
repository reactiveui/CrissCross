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
using DataPager = CrissCross.Reactive.WinUI.UI.Controls.DataPager;
using PageRequest = CrissCross.Reactive.PageRequest;
using PaginationState = CrissCross.Reactive.PaginationState;
using SearchQueryState = CrissCross.Reactive.SearchQueryState;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross;
using CrissCross.WinUI.UI.Controls;
using DataPager = CrissCross.WinUI.UI.Controls.DataPager;
using PageRequest = CrissCross.PageRequest;
using PaginationState = CrissCross.PaginationState;
using SearchQueryState = CrissCross.SearchQueryState;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="DataPager"/>.</summary>
public sealed class DataPagerPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new DataPager(),
                SettingCheck.Of<DataPager, PaginationState?>(
                    nameof(DataPager.PaginationState),
                    Gen.Select(
                        ValidValues.Count,
                        ValidValues.Count,
                        ValidValues.Count,
                        static (@pageIndex, @pageSize, @totalItemCount) => new PaginationState(@pageIndex, @pageSize, @totalItemCount)).Null(),
                    static (owner, value) => owner.PaginationState = value,
                    static owner => owner.PaginationState),
                SettingCheck.Of<DataPager, PaginationState?>(
                    nameof(DataPager.PaginationState),
                    Gen.Select(
                        ValidValues.Count,
                        ValidValues.Count,
                        ValidValues.Count,
                        static (@pageIndex, @pageSize, @totalItemCount) => new PaginationState(@pageIndex, @pageSize, @totalItemCount)).Null(),
                    static (owner, value) => owner.SetValue(DataPager.PaginationStateProperty, value),
                    static owner => owner.PaginationState),
                SettingCheck.Of<DataPager, PageRequest?>(
                    nameof(DataPager.CurrentRequest),
                    Gen.Select(ValidValues.Count, ValidValues.Count, static (@pageIndex, @pageSize) => new PageRequest(@pageIndex, @pageSize)).Null(),
                    static (owner, value) => owner.CurrentRequest = value,
                    static owner => owner.CurrentRequest),
                SettingCheck.Of<DataPager, PageRequest?>(
                    nameof(DataPager.CurrentRequest),
                    Gen.Select(ValidValues.Count, ValidValues.Count, static (@pageIndex, @pageSize) => new PageRequest(@pageIndex, @pageSize)).Null(),
                    static (owner, value) => owner.SetValue(DataPager.CurrentRequestProperty, value),
                    static owner => owner.CurrentRequest),
                SettingCheck.Of<DataPager, ICommand?>(
                    nameof(DataPager.PageRequestCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.PageRequestCommand = value,
                    static owner => owner.PageRequestCommand),
                SettingCheck.Of<DataPager, ICommand?>(
                    nameof(DataPager.PageRequestCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(DataPager.PageRequestCommandProperty, value),
                    static owner => owner.PageRequestCommand),
                SettingCheck.Of<DataPager, string?>(nameof(DataPager.SortKey), Gen.String.Null(), static (owner, value) => owner.SortKey = value, static owner => owner.SortKey),
                SettingCheck.Of<DataPager, string?>(
                    nameof(DataPager.SortKey),
                    Gen.String.Null(),
                    static (owner, value) => owner.SetValue(DataPager.SortKeyProperty, value),
                    static owner => owner.SortKey)) > 0)).IsTrue();

    /// <summary>Checks the settings from SortDescending on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromSortDescending_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new DataPager(),
                SettingCheck.Of<DataPager, bool>(
                    nameof(DataPager.SortDescending),
                    Gen.Bool,
                    static (owner, value) => owner.SortDescending = value,
                    static owner => owner.SortDescending),
                SettingCheck.Of<DataPager, bool>(
                    nameof(DataPager.SortDescending),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(DataPager.SortDescendingProperty, value),
                    static owner => owner.SortDescending),
                SettingCheck.Of<DataPager, SearchQueryState?>(
                    nameof(DataPager.QueryState),
                    Gen.Const(static () => new SearchQueryState()).Null(),
                    static (owner, value) => owner.QueryState = value,
                    static owner => owner.QueryState),
                SettingCheck.Of<DataPager, SearchQueryState?>(
                    nameof(DataPager.QueryState),
                    Gen.Const(static () => new SearchQueryState()).Null(),
                    static (owner, value) => owner.SetValue(DataPager.QueryStateProperty, value),
                    static owner => owner.QueryState)) > 0)).IsTrue();
}
