// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the info bar mirrors its properties.</summary>
public sealed class InfoBarPropertyTests
{
    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var checks = BindablePropertyCheck.Holds(Text, InfoBar.TitleProperty, static (InfoBar c) => c.Title, static (c, v) => c.Title = v)
            + BindablePropertyCheck.Holds(Text, InfoBar.MessageProperty, static (InfoBar c) => c.Message, static (c, v) => c.Message = v)
            + BindablePropertyCheck.Holds(Gen.Enum<InfoBarSeverity>(), InfoBar.SeverityProperty, static (InfoBar c) => c.Severity, static (c, v) => c.Severity = v)
            + BindablePropertyCheck.Holds(Text, InfoBar.ActionTextProperty, static (InfoBar c) => c.ActionText, static (c, v) => c.ActionText = v)
            + BindablePropertyCheck.Holds(Commands, InfoBar.ActionCommandProperty, static (InfoBar c) => c.ActionCommand, static (c, v) => c.ActionCommand = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the text, action and description follow the properties.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Properties_AreShown()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Text, Text, Text, Gen.Bool, Gen.Enum<InfoBarSeverity>(), Drawn.Of), static input =>
        {
            var (title, message, action, hasCommand, severity) = input;
            var command = hasCommand ? new RecordingCommand() : null;
            var bar = new InfoBar { Title = title, Message = message, ActionText = action, ActionCommand = command, Severity = severity };
            var labels = Find<Label>(bar);
            return bar.Title == title
                && bar.Message == message
                && bar.ActionText == action
                && bar.Severity == severity
                && ReferenceEquals(bar.ActionCommand, command)
                && labels[0].IsVisible == !string.IsNullOrWhiteSpace(title)
                && Find<Button>(bar)[0].IsVisible == (hasCommand && !string.IsNullOrWhiteSpace(action))
                && SemanticProperties.GetDescription(bar) == $"{severity}: {title} {message}".Trim();
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
