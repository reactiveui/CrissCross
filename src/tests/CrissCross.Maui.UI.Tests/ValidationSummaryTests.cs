// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiFunctionalControlBehaviorFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>ValidationSummary</c>.</summary>
public sealed class ValidationSummaryTests
{
    /// <summary>Verifies the MAUI validation summary renders actual message rows from the shared state.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ValidationSummary_State_RendersMessagesWithSeverityText()
    {
        var state = new ValidationSummaryState(
            [
                new ValidationMessage("name", "Name", "is required", ValidationSeverity.Error),
                new ValidationMessage("flow", "Flow", "is above nominal", ValidationSeverity.Warning),
            ]);
        var target = new ValidationSummary { SummaryState = state };
        var root = (VerticalStackLayout)target.Content!;
        var heading = (Label)root.Children[0];
        var messages = (VerticalStackLayout)root.Children[1];
        var firstMessage = (Label)messages.Children[0];
        var secondMessage = (Label)messages.Children[1];

        await Assert.That(heading.Text).IsEqualTo("1 error, 1 warning");
        await Assert.That(messages.Children.Count).IsEqualTo(ValidationMessageCount);
        await Assert.That(firstMessage.Text).IsEqualTo("Error: Name: is required");
        await Assert.That(secondMessage.Text).IsEqualTo("Warning: Flow: is above nominal");
        await Assert.That(SemanticProperties.GetDescription(target)).IsEqualTo("1 error, 1 warning");
    }
}
