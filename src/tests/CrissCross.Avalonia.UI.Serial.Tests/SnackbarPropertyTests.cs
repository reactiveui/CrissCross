// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Animations;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Reactive.Avalonia.UI.Converters;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using CrissCross.Reactive.Avalonia.UI.Storage;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
using CrissCross.Avalonia.UI.Storage;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="Snackbar"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class SnackbarPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>IsCloseButtonEnabled</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsCloseButtonEnabled_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Snackbar()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsCloseButtonEnabled = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsCloseButtonEnabled,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Snackbar.IsCloseButtonEnabledProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Snackbar.IsCloseButtonEnabledProperty.Name).IsEqualTo(nameof(Snackbar.IsCloseButtonEnabled));
    }

    /// <summary>Checks <c>IsShown</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsShown_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Snackbar()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsShown = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsShown,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Snackbar.IsShownProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Snackbar.IsShownProperty.Name).IsEqualTo(nameof(Snackbar.IsShown));
    }

    /// <summary>Checks <c>Timeout</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Timeout_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Snackbar()),
            Gen.Int[0, int.MaxValue].Select(static milliseconds => TimeSpan.FromMilliseconds(milliseconds)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Timeout = value;
                return EqualityComparer<TimeSpan>.Default.Equals(
                    target.Timeout,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Snackbar.TimeoutProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Snackbar.TimeoutProperty.Name).IsEqualTo(nameof(Snackbar.Timeout));
    }

    /// <summary>Checks <c>Title</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Snackbar()),
            Gen.String.Select(static value => (object)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Title = value;
                return EqualityComparer<object?>.Default.Equals(
                    target.Title,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Snackbar.TitleProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Snackbar.TitleProperty.Name).IsEqualTo(nameof(Snackbar.Title));
    }

    /// <summary>Checks <c>Icon</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Snackbar()),
            Gen.Const(static () => new IconElement()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Icon = value;
                return EqualityComparer<IIconElement?>.Default.Equals(
                    target.Icon,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Snackbar.IconProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Snackbar.IconProperty.Name).IsEqualTo(nameof(Snackbar.Icon));
    }

    /// <summary>Checks <c>Appearance</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Appearance_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Snackbar()),
            Gen.OneOf(Enum.GetValues<ControlAppearance>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Appearance = value;
                return EqualityComparer<ControlAppearance>.Default.Equals(
                    target.Appearance,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Snackbar.AppearanceProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Snackbar.AppearanceProperty.Name).IsEqualTo(nameof(Snackbar.Appearance));
    }

    /// <summary>Checks <c>ContentForeground</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContentForeground_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Snackbar()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ContentForeground = value;
                return EqualityComparer<global::Avalonia.Media.IBrush?>.Default.Equals(
                    target.ContentForeground,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Snackbar.ContentForegroundProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Snackbar.ContentForegroundProperty.Name).IsEqualTo(nameof(Snackbar.ContentForeground));
    }
}
