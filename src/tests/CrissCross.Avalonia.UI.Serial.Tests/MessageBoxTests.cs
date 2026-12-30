// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.DialogFixtures;
using Button = Avalonia.Controls.Button;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>MessageBox</c>.</summary>
public sealed class MessageBoxTests
{
    /// <summary>Checks a message box shows its text and closes with the button that was clicked.</summary>
    /// <param name="caption">The caption of the button.</param>
    /// <param name="expected">The result of the message box.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(SaveCaption, MessageBoxResult.Primary)]
    [Arguments(DiscardCaption, MessageBoxResult.Secondary)]
    [Arguments(CloseCaption, MessageBoxResult.None)]
    public async Task MessageBoxButton_ClosesTheMessageBox(string caption, MessageBoxResult expected)
    {
        var box = CreateMessageBox();
        var result = box.ShowDialogAsync();
        Dispatcher.UIThread.RunJobs();
        await Assert.That(HasText(box, Question)).IsTrue();
        await Assert.That(HasText(box, Heading)).IsTrue();
        ControlHost.Click(box, FindButton(box, caption), MouseButton.Left);
        await Assert.That(await result.WaitAsync(CloseTimeout)).IsEqualTo(expected);
        await Assert.That(box.IsVisible).IsFalse();
    }

    /// <summary>Checks the title and buttons that are not wanted are left out.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task UnwantedParts_AreHidden()
    {
        var box = new MessageBox { Title = Heading, ShowTitle = false, IsSecondaryButtonEnabled = false, SecondaryButtonText = DiscardCaption };
        var result = box.ShowDialogAsync();
        Dispatcher.UIThread.RunJobs();
        await Assert.That(HasText(box, Heading)).IsFalse();
        await Assert.That(FindButton(box, string.Empty).IsVisible).IsFalse();
        await Assert.That(FindButton(box, DiscardCaption).IsEffectivelyEnabled).IsFalse();
        box.Close(MessageBoxResult.Secondary);
        await Assert.That(await result.WaitAsync(CloseTimeout)).IsEqualTo(MessageBoxResult.Secondary);
    }

    /// <summary>Checks closing the window counts as no choice, with and without an owner.</summary>
    /// <param name="hasOwner">Whether another window owns the message box.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task ClosedWindow_GivesNoChoice(bool hasOwner)
    {
        var owner = new Controls.Window();
        owner.Show();
        try
        {
            var box = CreateMessageBox();
            var result = box.ShowDialogAsync(hasOwner ? owner : null);
            box.Close();
            await Assert.That(await result.WaitAsync(CloseTimeout)).IsEqualTo(MessageBoxResult.None);
        }
        finally
        {
            owner.Close();
        }
    }

    /// <summary>Checks cancelling closes the message box, with and without an owner.</summary>
    /// <param name="hasOwner">Whether another window owns the message box.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task CancelledMessageBox_Closes(bool hasOwner)
    {
        using var cancellation = new CancellationTokenSource();
        var owner = new Controls.Window();
        owner.Show();
        try
        {
            var box = CreateMessageBox();
            var result = hasOwner ? box.ShowDialogAsync(owner, cancellation.Token) : box.ShowDialogAsync(cancellation.Token);
            await cancellation.CancelAsync();
            await Assert.That(async () => await result.WaitAsync(CloseTimeout)).Throws<OperationCanceledException>();
            await Assert.That(box.IsVisible).IsFalse();
            var late = CreateMessageBox();
            await Assert.That(async () => await late.ShowDialogAsync(cancellation.Token)).Throws<OperationCanceledException>();
            await Assert.That(late.IsVisible).IsFalse();
        }
        finally
        {
            owner.Close();
        }
    }
}
