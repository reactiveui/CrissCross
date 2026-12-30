// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>AlarmBanner</c>.</summary>
public sealed class AlarmBannerTests
{
    /// <summary>Verifies default transient controls expose and execute their close behaviors.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task TransientControls_DefaultCommandsHideTheirVisibleState()
    {
        var alarm = new AlarmBanner { IsActive = true, Message = "Disk space is low", };
        var snackbar = new Snackbar { Title = "Saved", Message = "Changes were stored", };

        snackbar.Show();
        alarm.AcknowledgeCommand!.Execute(null);
        snackbar.CloseCommand!.Execute(null);

        await Assert.That(alarm.IsActive).IsFalse();
        await Assert.That(snackbar.IsShown).IsFalse();
        await Assert.That(SemanticProperties.GetDescription(alarm)).Contains(nameof(InfoBarSeverity.Error));
        await Assert.That(SemanticProperties.GetDescription(snackbar)).Contains("Saved");
    }
}
