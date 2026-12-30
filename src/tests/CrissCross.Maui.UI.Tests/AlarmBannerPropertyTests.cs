// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the alarm banner mirrors its properties.</summary>
public sealed class AlarmBannerPropertyTests
{
    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var checks = BindablePropertyCheck.Holds(Gen.Bool, AlarmBanner.IsActiveProperty, static (AlarmBanner c) => c.IsActive, static (c, v) => c.IsActive = v)
            + BindablePropertyCheck.Holds(Gen.Bool, AlarmBanner.IsClosableProperty, static (AlarmBanner c) => c.IsClosable, static (c, v) => c.IsClosable = v)
            + BindablePropertyCheck.Holds(Text, AlarmBanner.MessageProperty, static (AlarmBanner c) => c.Message, static (c, v) => c.Message = v)
            + BindablePropertyCheck.Holds(Gen.Enum<InfoBarSeverity>(), AlarmBanner.SeverityProperty, static (AlarmBanner c) => c.Severity, static (c, v) => c.Severity = v)
            + BindablePropertyCheck.Holds(Text, AlarmBanner.AcknowledgeTextProperty, static (AlarmBanner c) => c.AcknowledgeText, static (c, v) => c.AcknowledgeText = v)
            + BindablePropertyCheck.Holds(Gen.Bool, AlarmBanner.IsAcknowledgeVisibleProperty, static (AlarmBanner c) => c.IsAcknowledgeVisible, static (c, v) => c.IsAcknowledgeVisible = v)

            // A new banner supplies its own commands, which dismiss it.
            + BindablePropertyCheck.Holds(
                Commands,
                AlarmBanner.AcknowledgeCommandProperty,
                static (AlarmBanner c) => c.AcknowledgeCommand,
                static (c, v) => c.AcknowledgeCommand = v,
                static c => Dismisses(c, c.AcknowledgeCommand))
            + BindablePropertyCheck.Holds(
                Commands,
                AlarmBanner.CloseCommandProperty,
                static (AlarmBanner c) => c.CloseCommand,
                static (c, v) => c.CloseCommand = v,
                static c => Dismisses(c, c.CloseCommand));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks visibility, text and buttons follow the properties.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Properties_AreShown()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Bool.Array[5], Text, Text, Gen.Enum<InfoBarSeverity>(), Drawn.Of), static input =>
        {
            var (flags, message, acknowledgeText, severity) = input;
            var acknowledge = flags[0] ? new RecordingCommand() : null;
            var close = flags[1] ? new RecordingCommand() : null;
            var banner = new AlarmBanner
            {
                IsActive = flags[2],
                IsClosable = flags[3],
                IsAcknowledgeVisible = flags[4],
                Message = message,
                AcknowledgeText = acknowledgeText,
                Severity = severity,
                AcknowledgeCommand = acknowledge,
                CloseCommand = close,
            };
            var buttons = Find<Button>(banner);
            return banner.IsActive == flags[2]
                && banner.IsVisible == flags[2]
                && banner.IsClosable == flags[3]
                && banner.IsAcknowledgeVisible == flags[4]
                && banner.Message == message
                && banner.AcknowledgeText == acknowledgeText
                && banner.Severity == severity
                && ReferenceEquals(banner.AcknowledgeCommand, acknowledge)
                && ReferenceEquals(banner.CloseCommand, close)
                && buttons[0].IsVisible == (flags[4] && flags[0])
                && buttons[1].IsVisible == (flags[3] && flags[1])
                && SemanticProperties.GetDescription(banner) == $"{severity}: {message}";
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks both default commands hide the banner.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DefaultCommands_Dismiss()
    {
        var first = new AlarmBanner();
        var second = new AlarmBanner();
        first.AcknowledgeCommand!.Execute(null);
        second.CloseCommand!.Execute(null);

        await Assert.That(first.IsVisible).IsFalse();
        await Assert.That(second.IsActive).IsFalse();
    }

    /// <summary>Checks a command of a banner hides it.</summary>
    /// <param name="banner">The banner.</param>
    /// <param name="command">The command to run.</param>
    /// <returns>Whether the banner was dismissed.</returns>
    private static bool Dismisses(AlarmBanner banner, System.Windows.Input.ICommand? command)
    {
        command!.Execute(null);
        return !banner.IsActive;
    }
}
