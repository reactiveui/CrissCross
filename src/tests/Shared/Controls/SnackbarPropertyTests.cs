// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Media;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>Snackbar</c>.</summary>
public sealed partial class SnackbarPropertyTests
{
    /// <summary>The display time of a new snackbar in seconds.</summary>
    internal const int DefaultSeconds = 2;

    /// <summary>The longest generated display time in ticks.</summary>
    private const long LongestTicks = 100_000_000;

    /// <summary>Verifies the close button flag keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsCloseButtonEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Snackbar(new()),
            Snackbar.IsCloseButtonEnabledProperty,
            Gen.Bool,
            static (owner, value) => owner.IsCloseButtonEnabled = value,
            static owner => owner.IsCloseButtonEnabled)).IsTrue();

    /// <summary>Verifies the display time keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Timeout_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Snackbar(new()),
            Snackbar.TimeoutProperty,
            Gen.Long[0, LongestTicks].Select(TimeSpan.FromTicks),
            static (owner, value) => owner.Timeout = value,
            static owner => owner.Timeout)).IsTrue();

    /// <summary>Verifies the title keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Snackbar(new()),
            Snackbar.TitleProperty,
            UiValues.Content,
            static (owner, value) => owner.Title = value,
            static owner => owner.Title)).IsTrue();

    /// <summary>Verifies the title template keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleTemplate_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Snackbar(new()),
            Gen.Bool,
            static (owner, value) =>
            {
                var template = value ? new DataTemplate() : null;
                owner.TitleTemplate = template!;
                return ReferenceEquals(owner.TitleTemplate, template)
                    && ReferenceEquals(owner.GetValue(Snackbar.TitleTemplateProperty), template);
            })).IsTrue();

    /// <summary>Verifies the icon keeps an element.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_KeepsTheElement() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Snackbar(new()),
            Gen.Enum<SymbolRegular>(),
            static (owner, symbol) =>
            {
                var icon = new SymbolIcon { Symbol = symbol };
                owner.Icon = icon;
                return ReferenceEquals(owner.Icon, icon) && ReferenceEquals(owner.GetValue(Snackbar.IconProperty), icon);
            })).IsTrue();

    /// <summary>Verifies the appearance keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Appearance_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new Snackbar(new()),
            Snackbar.AppearanceProperty,
            Gen.Enum<ControlAppearance>(),
            static (owner, value) => owner.Appearance = value,
            static owner => owner.Appearance)).IsTrue();

    /// <summary>Verifies every way of showing puts the snackbar on its presenter, and hiding removes it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Show_DisplaysOnThePresenter()
    {
        List<ShowCase> cases = [new(false, false), new(true, false), new(false, true), new(true, true)];
        foreach (var (immediately, asynchronous) in cases)
        {
            await Assert.That(await Displays(immediately, asynchronous)).IsTrue();
        }
    }

    /// <summary>Calls the synchronous methods, which only start showing.</summary>
    /// <param name="snackbar">The snackbar.</param>
    /// <param name="immediately">True to skip the queue.</param>
    private static void ShowNow(Snackbar snackbar, bool immediately)
    {
        if (immediately)
        {
            snackbar.Show(true);
            return;
        }

        snackbar.Show();
    }

    /// <summary>Shows a snackbar one way and hides it.</summary>
    /// <param name="immediately">True to skip the queue.</param>
    /// <param name="asynchronous">True to use the asynchronous method.</param>
    /// <returns>True when the snackbar appeared and left.</returns>
    private static async Task<bool> Displays(bool immediately, bool asynchronous)
    {
        var presenter = new ExposedSnackbarPresenter();
        var snackbar = new ExposedSnackbar(presenter) { Timeout = TimeSpan.FromHours(1) };
        var showing = Task.CompletedTask;
        if (asynchronous)
        {
            showing = immediately ? snackbar.ShowAsync(true) : snackbar.ShowAsync();
        }
        else
        {
            ShowNow(snackbar, immediately);
        }

        var shown = snackbar.IsShown && ReferenceEquals(presenter.OnScreen, snackbar);
        snackbar.ExposedHide();
        await presenter.HideCurrent();
        await showing;
        return shown && !snackbar.IsShown && presenter.OnScreen is null;
    }

    /// <summary>One way to show a snackbar.</summary>
    /// <param name="Immediately">Whether to skip the queue.</param>
    /// <param name="Asynchronous">Whether to use the asynchronous method.</param>
    private readonly record struct ShowCase(bool Immediately, bool Asynchronous);
}
