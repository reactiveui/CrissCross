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

/// <summary>Tests for <c>ContentDialog</c>.</summary>
public sealed class ContentDialogTests
{
    /// <summary>Checks a click runs the button's command and closes the dialog with its result.</summary>
    /// <param name="caption">The caption of the button.</param>
    /// <param name="button">The button reported by the event.</param>
    /// <param name="expected">The result of the dialog.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(SaveCaption, ContentDialogButton.Primary, ContentDialogResult.Primary)]
    [Arguments(DiscardCaption, ContentDialogButton.Secondary, ContentDialogResult.Secondary)]
    [Arguments(CloseCaption, ContentDialogButton.Close, ContentDialogResult.None)]
    public async Task DialogButton_ClosesTheDialog(string caption, ContentDialogButton button, ContentDialogResult expected)
    {
        var command = new RecordingCommand();
        var dialog = CreateDialog();
        dialog.PrimaryButtonCommand = command;
        dialog.SecondaryButtonCommand = command;
        dialog.CloseButtonCommand = command;
        List<ContentDialogButton> clicked = [];
        List<ContentDialogResult> closed = [];
        dialog.ButtonClicked += (_, e) => clicked.Add(e.Button);
        dialog.Closed += (_, e) => closed.Add(e.Result);
        using var host = new ControlHost(dialog.ContentPresenter!);
        var result = Show(dialog);
        host.Click(FindButton(dialog, caption));
        await Assert.That(await result.WaitAsync(CloseTimeout)).IsEqualTo(expected);
        await Assert.That(clicked.SequenceEqual([button])).IsTrue();
        await Assert.That(closed.SequenceEqual([expected])).IsTrue();
        await Assert.That(command.Parameters.Count).IsEqualTo(1);
        await Assert.That(dialog.ContentPresenter!.Content).IsNull();
    }

    /// <summary>Checks the Enter key presses the default button.</summary>
    /// <param name="button">The default button.</param>
    /// <param name="expected">The result of the dialog.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    [Arguments(ContentDialogButton.Primary, ContentDialogResult.Primary)]
    [Arguments(ContentDialogButton.Secondary, ContentDialogResult.Secondary)]
    [Arguments(ContentDialogButton.Close, ContentDialogResult.None)]
    public async Task EnterKey_PressesTheDefaultButton(ContentDialogButton button, ContentDialogResult expected)
    {
        var dialog = CreateDialog();
        dialog.DefaultButton = button;
        using var host = new ControlHost(dialog.ContentPresenter!);
        var result = Show(dialog);
        host.Window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);
        await Assert.That(await result.WaitAsync(CloseTimeout)).IsEqualTo(expected);
    }

    /// <summary>Checks buttons inside the dialog's content do not close it, and a handler can keep it open.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Dialog_StaysOpenUntilItMayClose()
    {
        var inner = new Button { Name = "PART_PrimaryButton", Content = "Inner" };
        var dialog = CreateDialog();
        dialog.Content = inner;
        var isOpened = false;
        var mayClose = false;
        dialog.Opened += (_, _) => isOpened = true;
        dialog.Closing += (_, e) => e.Cancel = !mayClose;
        using var host = new ControlHost(dialog.ContentPresenter!);
        var result = Show(dialog);
        await Assert.That(isOpened).IsTrue();
        mayClose = true;
        host.Click(inner);
        await Assert.That(result.IsCompleted).IsFalse();
        mayClose = false;
        dialog.Hide();
        await Assert.That(result.IsCompleted).IsFalse();
        mayClose = true;
        dialog.Hide();
        await Assert.That(await result.WaitAsync(CloseTimeout)).IsEqualTo(ContentDialogResult.None);
    }

    /// <summary>Checks cancelling takes the dialog away, and a dialog without a place to go is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task CancelledDialog_IsRemoved()
    {
        using var cancellation = new CancellationTokenSource();
        var dialog = CreateDialog();
        using var host = new ControlHost(dialog.ContentPresenter!);
        var result = dialog.ShowAsync(cancellation.Token);
        await cancellation.CancelAsync();
        await Assert.That(async () => await result.WaitAsync(CloseTimeout)).Throws<OperationCanceledException>();
        await Assert.That(dialog.ContentPresenter!.Content).IsNull();
        await Assert.That(static async () => await new ContentDialog().ShowAsync()).Throws<InvalidOperationException>();
    }
}
