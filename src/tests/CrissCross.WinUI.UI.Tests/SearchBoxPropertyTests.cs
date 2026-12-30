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
using SearchBox = CrissCross.Reactive.WinUI.UI.Controls.SearchBox;
using SearchQueryState = CrissCross.Reactive.SearchQueryState;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross;
using CrissCross.WinUI.UI.Controls;
using SearchBox = CrissCross.WinUI.UI.Controls.SearchBox;
using SearchQueryState = CrissCross.SearchQueryState;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="SearchBox"/>.</summary>
public sealed partial class SearchBoxPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new SearchBox(),
                SettingCheck.Of<SearchBox, string?>(nameof(SearchBox.Text), Gen.String.Select(static text => (string?)text), static (owner, value) => owner.Text = value, static owner => owner.Text),
                SettingCheck.Of<SearchBox, string?>(
                    nameof(SearchBox.Text),
                    Gen.String.Null(),
                    static (owner, value) => owner.SetValue(SearchBox.TextProperty, value),
                    static owner => owner.Text),
                SettingCheck.Of<SearchBox, string?>(
                    nameof(SearchBox.PlaceholderText),
                    Gen.String.Select(static text => (string?)text),
                    static (owner, value) => owner.PlaceholderText = value,
                    static owner => owner.PlaceholderText),
                SettingCheck.Of<SearchBox, string?>(
                    nameof(SearchBox.PlaceholderText),
                    Gen.String.Null(),
                    static (owner, value) => owner.SetValue(SearchBox.PlaceholderTextProperty, value),
                    static owner => owner.PlaceholderText),
                SettingCheck.Of<SearchBox, SearchQueryState?>(
                    nameof(SearchBox.QueryState),
                    Gen.Const(static () => new SearchQueryState()).Null(),
                    static (owner, value) => owner.QueryState = value,
                    static owner => owner.QueryState),
                SettingCheck.Of<SearchBox, SearchQueryState?>(
                    nameof(SearchBox.QueryState),
                    Gen.Const(static () => new SearchQueryState()).Null(),
                    static (owner, value) => owner.SetValue(SearchBox.QueryStateProperty, value),
                    static owner => owner.QueryState),
                SettingCheck.Of<SearchBox, ICommand?>(
                    nameof(SearchBox.SearchCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SearchCommand = value,
                    static owner => owner.SearchCommand),
                SettingCheck.Of<SearchBox, ICommand?>(
                    nameof(SearchBox.SearchCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(SearchBox.SearchCommandProperty, value),
                    static owner => owner.SearchCommand),
                SettingCheck.Of<SearchBox, ICommand?>(
                    nameof(SearchBox.ClearCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.ClearCommand = value,
                    static owner => owner.ClearCommand),
                SettingCheck.Of<SearchBox, ICommand?>(
                    nameof(SearchBox.ClearCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(SearchBox.ClearCommandProperty, value),
                    static owner => owner.ClearCommand)) > 0)).IsTrue();

    /// <summary>A text that is set to nothing reads as empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullTexts_ReadAsEmpty()
    {
        string? text = null;
        string? placeholder = null;
        var box = new SearchBox { Text = "typed", PlaceholderText = "shown" };
        box.Text = null;
        box.PlaceholderText = null;
        text = box.Text;
        placeholder = box.PlaceholderText;
        _ = Task.CompletedTask;

        await Assert.That(text).IsEqualTo(string.Empty);
        await Assert.That(placeholder).IsEqualTo(string.Empty);
    }
}
