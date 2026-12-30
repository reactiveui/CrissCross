// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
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

/// <summary>Properties of <see cref="AlarmBanner"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class AlarmBannerPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>IsActive</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsActive_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AlarmBanner()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsActive = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsActive,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AlarmBanner.IsActiveProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AlarmBanner.IsActiveProperty.Name).IsEqualTo(nameof(AlarmBanner.IsActive));
    }

    /// <summary>Checks <c>IsClosable</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsClosable_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AlarmBanner()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsClosable = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsClosable,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AlarmBanner.IsClosableProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AlarmBanner.IsClosableProperty.Name).IsEqualTo(nameof(AlarmBanner.IsClosable));
    }

    /// <summary>Checks <c>Message</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Message_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AlarmBanner()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Message = value;
                return EqualityComparer<string>.Default.Equals(
                    target.Message,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AlarmBanner.MessageProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AlarmBanner.MessageProperty.Name).IsEqualTo(nameof(AlarmBanner.Message));
    }

    /// <summary>Checks <c>Severity</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Severity_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AlarmBanner()),
            Gen.OneOf(Enum.GetValues<InfoBarSeverity>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Severity = value;
                return EqualityComparer<InfoBarSeverity>.Default.Equals(
                    target.Severity,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AlarmBanner.SeverityProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AlarmBanner.SeverityProperty.Name).IsEqualTo(nameof(AlarmBanner.Severity));
    }

    /// <summary>Checks <c>AcknowledgeText</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AcknowledgeText_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AlarmBanner()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.AcknowledgeText = value;
                return EqualityComparer<string>.Default.Equals(
                    target.AcknowledgeText,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AlarmBanner.AcknowledgeTextProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AlarmBanner.AcknowledgeTextProperty.Name).IsEqualTo(nameof(AlarmBanner.AcknowledgeText));
    }

    /// <summary>Checks <c>IsAcknowledgeVisible</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsAcknowledgeVisible_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new AlarmBanner()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsAcknowledgeVisible = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsAcknowledgeVisible,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(AlarmBanner.IsAcknowledgeVisibleProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(AlarmBanner.IsAcknowledgeVisibleProperty.Name).IsEqualTo(nameof(AlarmBanner.IsAcknowledgeVisible));
    }

    /// <summary>Checks the alarm commands clear the alarm.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AlarmCommands_ClearTheAlarm()
    {
        var banner = new AlarmBanner();
        Gen.Bool.Sample(
            acknowledge =>
            {
                banner.IsActive = true;
                var command = acknowledge ? banner.AcknowledgeCommand : banner.CloseCommand;
                ((ICommand)command).Execute(new());
                return !banner.IsActive;
            },
            threads: 1);

        await Assert.That(banner.IsActive).IsFalse();
    }
}
