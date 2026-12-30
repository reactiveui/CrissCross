// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiFunctionalControlBehaviorFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>EmptyState</c>.</summary>
public sealed class EmptyStateTests
{
    /// <summary>Verifies the MAUI empty-state default content renders model text and exposes the primary action.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task EmptyState_ModelWithPrimaryAction_RendersDefaultContentAndInvokesCommand()
    {
        var command = new CaptureCommand();
        var model = new EmptyStateModel(
            EmptyStateTitle,
            "Create the first pump before starting acquisition.",
            EmptyStateVariant.NoData,
            "Add pump");
        var target = new EmptyState { Model = model, PrimaryCommand = command };
        var root = (VerticalStackLayout)target.Content!;
        var title = (Label)root.Children[1];
        var message = (Label)root.Children[2];
        var actions = (HorizontalStackLayout)root.Children[3];
        var primary = (Button)actions.Children[0];

        primary.Command!.Execute(null);

        await Assert.That(root.Children.Count).IsEqualTo(EmptyStateDefaultRows);
        await Assert.That(title.Text).IsEqualTo(EmptyStateTitle);
        await Assert.That(message.Text).Contains("Create the first pump");
        await Assert.That(primary.Text).IsEqualTo("Add pump");
        await Assert.That(primary.IsVisible).IsTrue();
        await Assert.That(command.WasExecuted).IsTrue();
        await Assert.That(SemanticProperties.GetDescription(target)).Contains(EmptyStateTitle);
    }
}
