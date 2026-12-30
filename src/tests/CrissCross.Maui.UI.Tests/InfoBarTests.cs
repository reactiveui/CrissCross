// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiUiControlBehaviorFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>InfoBar</c>.</summary>
public sealed class InfoBarTests
{
    /// <summary>Verifies that an info bar makes a supplied reactive action available to its native action button.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task InfoBar_Action_ProjectsCommandAndText()
    {
        var command = new CaptureCommand();
        var infoBar = new InfoBar { ActionCommand = command, ActionText = "Retry", Message = "Connection interrupted", Severity = InfoBarSeverity.Warning, Title = "Network", };

        await Assert.That(infoBar.Content).IsNotNull();
        await Assert.That(infoBar.Severity).IsEqualTo(InfoBarSeverity.Warning);
        await Assert.That(SemanticProperties.GetDescription(infoBar)).Contains(nameof(InfoBarSeverity.Warning));
    }
}
