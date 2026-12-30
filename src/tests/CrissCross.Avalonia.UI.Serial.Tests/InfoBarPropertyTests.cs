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

/// <summary>Properties of <see cref="InfoBar"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class InfoBarPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks closing leaves the bar closed, however it was before.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Close_ClosesTheBar()
    {
        var bar = new InfoBar();
        Gen.Bool.Sample(
            open =>
            {
                bar.IsOpen = open;
                bar.Close();
                return !bar.IsOpen;
            },
            threads: 1);

        await Assert.That(bar.IsOpen).IsFalse();
    }

    /// <summary>Checks <c>Title</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new InfoBar()),
            Gen.String.Null(),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Title = value;
                return EqualityComparer<string?>.Default.Equals(
                    target.Title,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(InfoBar.TitleProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(InfoBar.TitleProperty.Name).IsEqualTo(nameof(InfoBar.Title));
    }

    /// <summary>Checks <c>Message</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Message_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new InfoBar()),
            Gen.String.Null(),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Message = value;
                return EqualityComparer<string?>.Default.Equals(
                    target.Message,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(InfoBar.MessageProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(InfoBar.MessageProperty.Name).IsEqualTo(nameof(InfoBar.Message));
    }

    /// <summary>Checks <c>IsOpen</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsOpen_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new InfoBar()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsOpen = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsOpen,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(InfoBar.IsOpenProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(InfoBar.IsOpenProperty.Name).IsEqualTo(nameof(InfoBar.IsOpen));
    }

    /// <summary>Checks <c>IsClosable</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsClosable_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new InfoBar()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsClosable = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsClosable,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(InfoBar.IsClosableProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(InfoBar.IsClosableProperty.Name).IsEqualTo(nameof(InfoBar.IsClosable));
    }

    /// <summary>Checks <c>Severity</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Severity_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new InfoBar()),
            Gen.OneOf(Enum.GetValues<InfoBarSeverity>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Severity = value;
                return EqualityComparer<InfoBarSeverity>.Default.Equals(
                    target.Severity,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(InfoBar.SeverityProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(InfoBar.SeverityProperty.Name).IsEqualTo(nameof(InfoBar.Severity));
    }

    /// <summary>Checks <c>IsIconVisible</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsIconVisible_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new InfoBar()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsIconVisible = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsIconVisible,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(InfoBar.IsIconVisibleProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(InfoBar.IsIconVisibleProperty.Name).IsEqualTo(nameof(InfoBar.IsIconVisible));
    }
}
