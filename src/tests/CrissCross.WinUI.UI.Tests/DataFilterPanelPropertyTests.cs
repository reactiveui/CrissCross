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
using DataFilterPanel = CrissCross.Reactive.WinUI.UI.Controls.DataFilterPanel;
using DataFilterPanelState = CrissCross.Reactive.DataFilterPanelState;
using SearchQueryState = CrissCross.Reactive.SearchQueryState;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross;
using CrissCross.WinUI.UI.Controls;
using DataFilterPanel = CrissCross.WinUI.UI.Controls.DataFilterPanel;
using DataFilterPanelState = CrissCross.DataFilterPanelState;
using SearchQueryState = CrissCross.SearchQueryState;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="DataFilterPanel"/>.</summary>
public sealed class DataFilterPanelPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new DataFilterPanel(),
                SettingCheck.Of<DataFilterPanel, DataFilterPanelState?>(
                    nameof(DataFilterPanel.FilterState),
                    Gen.Const(static () => new DataFilterPanelState()).Null(),
                    static (owner, value) => owner.FilterState = value,
                    static owner => owner.FilterState),
                SettingCheck.Of<DataFilterPanel, DataFilterPanelState?>(
                    nameof(DataFilterPanel.FilterState),
                    Gen.Const(static () => new DataFilterPanelState()).Null(),
                    static (owner, value) => owner.SetValue(DataFilterPanel.FilterStateProperty, value),
                    static owner => owner.FilterState),
                SettingCheck.Of<DataFilterPanel, string?>(
                    nameof(DataFilterPanel.SearchText),
                    Gen.String.Null(),
                    static (owner, value) => owner.SearchText = value,
                    static owner => owner.SearchText),
                SettingCheck.Of<DataFilterPanel, string?>(
                    nameof(DataFilterPanel.SearchText),
                    Gen.String.Null(),
                    static (owner, value) => owner.SetValue(DataFilterPanel.SearchTextProperty, value),
                    static owner => owner.SearchText),
                SettingCheck.Of<DataFilterPanel, int?>(
                    nameof(DataFilterPanel.ResultCount),
                    ValidValues.Count.Nullable(),
                    static (owner, value) => owner.ResultCount = value,
                    static owner => owner.ResultCount),
                SettingCheck.Of<DataFilterPanel, int?>(
                    nameof(DataFilterPanel.ResultCount),
                    ValidValues.Count.Nullable(),
                    static (owner, value) => owner.SetValue(DataFilterPanel.ResultCountProperty, value),
                    static owner => owner.ResultCount),
                SettingCheck.Of<DataFilterPanel, SearchQueryState?>(
                    nameof(DataFilterPanel.SubmittedQueryState),
                    Gen.Const(static () => new SearchQueryState()).Null(),
                    static (owner, value) => owner.SubmittedQueryState = value,
                    static owner => owner.SubmittedQueryState),
                SettingCheck.Of<DataFilterPanel, SearchQueryState?>(
                    nameof(DataFilterPanel.SubmittedQueryState),
                    Gen.Const(static () => new SearchQueryState()).Null(),
                    static (owner, value) => owner.SetValue(DataFilterPanel.SubmittedQueryStateProperty, value),
                    static owner => owner.SubmittedQueryState)) > 0)).IsTrue();

    /// <summary>Checks the settings from ApplyFiltersCommand on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromApplyFiltersCommand_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new DataFilterPanel(),
                SettingCheck.Of<DataFilterPanel, ICommand?>(
                    nameof(DataFilterPanel.ApplyFiltersCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.ApplyFiltersCommand = value,
                    static owner => owner.ApplyFiltersCommand),
                SettingCheck.Of<DataFilterPanel, ICommand?>(
                    nameof(DataFilterPanel.ApplyFiltersCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(DataFilterPanel.ApplyFiltersCommandProperty, value),
                    static owner => owner.ApplyFiltersCommand),
                SettingCheck.Of<DataFilterPanel, ICommand?>(
                    nameof(DataFilterPanel.ClearFiltersCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.ClearFiltersCommand = value,
                    static owner => owner.ClearFiltersCommand),
                SettingCheck.Of<DataFilterPanel, ICommand?>(
                    nameof(DataFilterPanel.ClearFiltersCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(DataFilterPanel.ClearFiltersCommandProperty, value),
                    static owner => owner.ClearFiltersCommand),
                SettingCheck.Of<DataFilterPanel, ICommand?>(
                    nameof(DataFilterPanel.AddFilterCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.AddFilterCommand = value,
                    static owner => owner.AddFilterCommand),
                SettingCheck.Of<DataFilterPanel, ICommand?>(
                    nameof(DataFilterPanel.AddFilterCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(DataFilterPanel.AddFilterCommandProperty, value),
                    static owner => owner.AddFilterCommand),
                SettingCheck.Of<DataFilterPanel, ICommand?>(
                    nameof(DataFilterPanel.RemoveFilterCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.RemoveFilterCommand = value,
                    static owner => owner.RemoveFilterCommand),
                SettingCheck.Of<DataFilterPanel, ICommand?>(
                    nameof(DataFilterPanel.RemoveFilterCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(DataFilterPanel.RemoveFilterCommandProperty, value),
                    static owner => owner.RemoveFilterCommand)) > 0)).IsTrue();
}
