// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiBusyOverlayCompositionFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>BusyOverlay</c>.</summary>
public sealed partial class BusyOverlayTests
{
    /// <summary>Verifies the default control template preserves consumer content and layers a non-transparent blocker above it.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Template_PreservesConsumerContentAndCreatesBusyOnlyBlockingLayer()
    {
        var coveredContent = new Label { Text = "Covered content" };
        var overlay = new BusyOverlay { Content = coveredContent };
        var root = CreateTemplateRoot(overlay);
        var blockingLayer = GetBlockingLayer(root);

        await Assert.That(overlay.Content).IsEqualTo(coveredContent);
        await Assert.That(root.Children.Count).IsEqualTo(ExpectedRootChildCount);
        await Assert.That(CountChildrenOfType<ContentPresenter>(root)).IsEqualTo(ExpectedSingleCount);
        await Assert.That(ReferenceEquals(FindChild<ContentPresenter>(root).Content, coveredContent)).IsTrue();
        await Assert.That(blockingLayer.InputTransparent).IsFalse();
        await Assert.That(blockingLayer.IsVisible).IsFalse();
        await Assert.That(FindSingleDescendant<ActivityIndicator>(root).IsRunning).IsFalse();
    }

    /// <summary>Verifies determinate operations show progress, text, and a command-backed cancel action.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Template_DeterminateOperationShowsProgressTextAndCancelCommand()
    {
        var command = new TrackingCommand();
        var overlay = new BusyOverlay { Operation = new(OperationTitle, OperationMessage, DeterminateProgress, command) };
        var root = CreateTemplateRoot(overlay);
        var labels = FindDescendants<Label>(root);
        var progress = FindSingleDescendant<ProgressBar>(root);
        var activity = FindSingleDescendant<ActivityIndicator>(root);
        var cancel = FindSingleDescendant<Button>(root);

        cancel.Command?.Execute(null);

        await Assert.That(overlay.IsBusy).IsTrue();
        await Assert.That(SemanticProperties.GetDescription(overlay)).IsEqualTo("Saving Writing values");
        await Assert.That(labels.Exists(static label => label.Text == OperationTitle)).IsTrue();
        await Assert.That(labels.Exists(static label => label.Text == OperationMessage)).IsTrue();
        await Assert.That(progress.IsVisible).IsTrue();
        await Assert.That(progress.Progress).IsEqualTo(DeterminateProgress);
        await Assert.That(activity.IsVisible).IsFalse();
        await Assert.That(activity.IsRunning).IsFalse();
        await Assert.That(cancel.IsVisible).IsTrue();
        await Assert.That(cancel.Text).IsEqualTo("Cancel");
        await Assert.That(command.ExecutionCount).IsEqualTo(ExpectedSingleCount);
    }

    /// <summary>Verifies indeterminate operations show the activity indicator and hide optional determinate/cancel controls.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <c>FindDescendants&lt;Label&gt;(root).Find(static label =&gt; label.Text?.Length == 0)</c> is <see langword="null"/>.</exception>
    [Test]
    public async Task Template_IndeterminateOperationShowsSpinnerAndHidesOptionalControls()
    {
        var overlay = new BusyOverlay { Operation = new(OperationTitle) };
        var root = CreateTemplateRoot(overlay);
        var progress = FindSingleDescendant<ProgressBar>(root);
        var activity = FindSingleDescendant<ActivityIndicator>(root);
        var cancel = FindSingleDescendant<Button>(root);
        var message = FindDescendants<Label>(root).Find(static label => label.Text?.Length == 0) ?? throw new InvalidOperationException("Expected an empty message label.");

        await Assert.That(activity.IsVisible).IsTrue();
        await Assert.That(activity.IsRunning).IsTrue();
        await Assert.That(progress.IsVisible).IsFalse();
        await Assert.That(cancel.IsVisible).IsFalse();
        await Assert.That(message.IsVisible).IsFalse();
        overlay.Operation = new(" ");
        await Assert.That(activity.IsRunning).IsFalse();
        await Assert.That(overlay.IsBusy).IsFalse();
        await Assert.That(SemanticProperties.GetDescription(overlay)).IsEqualTo("Idle");
    }
}
