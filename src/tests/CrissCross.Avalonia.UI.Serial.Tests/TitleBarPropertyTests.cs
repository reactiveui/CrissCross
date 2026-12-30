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

/// <summary>Properties of <see cref="TitleBar"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class TitleBarPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>Title</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new TitleBar()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Title = value;
                return EqualityComparer<string>.Default.Equals(
                    target.Title,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(TitleBar.TitleProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(TitleBar.TitleProperty.Name).IsEqualTo(nameof(TitleBar.Title));
    }

    /// <summary>Checks <c>Header</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Header_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new TitleBar()),
            Gen.String.Select(static value => (object)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Header = value;
                return EqualityComparer<object?>.Default.Equals(
                    target.Header,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(TitleBar.HeaderProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(TitleBar.HeaderProperty.Name).IsEqualTo(nameof(TitleBar.Header));
    }

    /// <summary>Checks <c>ButtonsForeground</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ButtonsForeground_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new TitleBar()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ButtonsForeground = value;
                return EqualityComparer<global::Avalonia.Media.IBrush>.Default.Equals(
                    target.ButtonsForeground,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(TitleBar.ButtonsForegroundProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(TitleBar.ButtonsForegroundProperty.Name).IsEqualTo(nameof(TitleBar.ButtonsForeground));
    }

    /// <summary>Checks <c>ButtonsBackground</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ButtonsBackground_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new TitleBar()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ButtonsBackground = value;
                return EqualityComparer<global::Avalonia.Media.IBrush>.Default.Equals(
                    target.ButtonsBackground,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(TitleBar.ButtonsBackgroundProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(TitleBar.ButtonsBackgroundProperty.Name).IsEqualTo(nameof(TitleBar.ButtonsBackground));
    }

    /// <summary>Checks <c>IsMaximized</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsMaximized_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new TitleBar()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsMaximized = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsMaximized,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(TitleBar.IsMaximizedProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(TitleBar.IsMaximizedProperty.Name).IsEqualTo(nameof(TitleBar.IsMaximized));
    }

    /// <summary>Checks <c>ShowMaximize</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowMaximize_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new TitleBar()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ShowMaximize = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.ShowMaximize,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(TitleBar.ShowMaximizeProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(TitleBar.ShowMaximizeProperty.Name).IsEqualTo(nameof(TitleBar.ShowMaximize));
    }

    /// <summary>Checks <c>ShowMinimize</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowMinimize_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new TitleBar()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ShowMinimize = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.ShowMinimize,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(TitleBar.ShowMinimizeProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(TitleBar.ShowMinimizeProperty.Name).IsEqualTo(nameof(TitleBar.ShowMinimize));
    }

    /// <summary>Checks <c>ShowClose</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowClose_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new TitleBar()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ShowClose = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.ShowClose,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(TitleBar.ShowCloseProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(TitleBar.ShowCloseProperty.Name).IsEqualTo(nameof(TitleBar.ShowClose));
    }

    /// <summary>Checks <c>Icon</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new TitleBar()),
            Gen.String.Select(static value => (object)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Icon = value;
                return EqualityComparer<object?>.Default.Equals(
                    target.Icon,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(TitleBar.IconProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(TitleBar.IconProperty.Name).IsEqualTo(nameof(TitleBar.Icon));
    }
}
