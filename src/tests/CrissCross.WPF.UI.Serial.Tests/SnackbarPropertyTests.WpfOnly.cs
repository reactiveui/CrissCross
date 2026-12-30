// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>The checks of <c>Snackbar</c> that need WPF.</summary>
public sealed partial class SnackbarPropertyTests
{
    /// <summary>Verifies the slide transform keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SlideTransform_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Snackbar(new()),
            Gen.Select(Gen.Int, Gen.Int, Drawn.Of<int, int>),
            static (owner, value) =>
            {
                var transform = new TranslateTransform(value.First, value.Second);
                owner.SlideTransform = transform;
                return ReferenceEquals(owner.SlideTransform, transform)
                    && ReferenceEquals(owner.GetValue(Snackbar.SlideTransformProperty), transform);
            })).IsTrue();

    /// <summary>Verifies the content brush keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContentForeground_KeepsTheBrush() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Snackbar(new()),
            Gen.Byte,
            static (owner, level) =>
            {
                var brush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(level, level, level));
                owner.ContentForeground = brush;
                return ReferenceEquals(owner.ContentForeground, brush)
                    && ReferenceEquals(owner.GetValue(Snackbar.ContentForegroundProperty), brush);
            })).IsTrue();

    /// <summary>Verifies setting the shown flag raises the matching event, and the handlers can be removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsShown_RaisesOpenedAndClosed() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ExposedSnackbar(new()),
            Gen.Bool.Array[1, DefaultSeconds],
            static (owner, values) =>
            {
                var opened = 0;
                var closed = 0;
                EventHandler<RoutedEventArgs> open = (_, args) => opened += args.RoutedEvent == Snackbar.OpenedEvent ? 1 : 0;
                EventHandler<RoutedEventArgs> close = (_, args) => closed += args.RoutedEvent == Snackbar.ClosedEvent ? 1 : 0;
                owner.Opened += open;
                owner.Closed += close;
                var shown = 0;
                foreach (var value in values)
                {
                    owner.IsShown = value;
                    shown += value ? 1 : 0;
                    if (owner.IsShown != value || (bool)owner.GetValue(Snackbar.IsShownProperty) != value)
                    {
                        return false;
                    }
                }

                owner.ExposedOnOpened();
                owner.ExposedOnClosed();
                owner.Opened -= open;
                owner.Closed -= close;
                owner.ExposedOnOpened();
                owner.ExposedOnClosed();
                return opened == shown + 1 && closed == values.Length - shown + 1;
            })).IsTrue();

    /// <summary>Verifies the defaults of a new snackbar.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_SetsTheDefaults()
    {
        var presenter = new SnackbarPresenter();
        var snackbar = new ExposedSnackbar(presenter);
        await Assert.That(ReferenceEquals(snackbar.ExposedPresenter, presenter)).IsTrue();
        await Assert.That(snackbar.IsCloseButtonEnabled).IsTrue();
        await Assert.That(snackbar.IsShown).IsFalse();
        await Assert.That(snackbar.Timeout).IsEqualTo(TimeSpan.FromSeconds(DefaultSeconds));
        await Assert.That(snackbar.Appearance).IsEqualTo(ControlAppearance.Secondary);
        await Assert.That(snackbar.Title).IsNull();
        await Assert.That(snackbar.TitleTemplate).IsNull();
        await Assert.That(snackbar.Icon).IsNull();
        await Assert.That(snackbar.SlideTransform is not null).IsTrue();
        await Assert.That(snackbar.ContentForeground is not null).IsTrue();
        await Assert.That(snackbar.TemplateButtonCommand is not null).IsTrue();
    }
}
