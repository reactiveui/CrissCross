// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>InfoBadge</c>.</summary>
public sealed class InfoBadgeTests
{
    /// <summary>Verifies that an information badge includes its semantic severity in accessible output.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task InfoBadge_Severity_UpdatesAccessibleDescription()
    {
        var badge = new InfoBadge { Text = "Disconnected", Severity = InfoBadgeSeverity.Error };

        await Assert.That(SemanticProperties.GetDescription(badge)).Contains(nameof(InfoBadgeSeverity.Error));
    }
}
