// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks each short form opens a message box with the right text and buttons.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class MessageBoxAsyncTests
{
    /// <summary>The title of the message box.</summary>
    private const string Heading = "Unsaved file";

    /// <summary>The caption of the close button.</summary>
    private const string CloseCaption = "Close";

    /// <summary>The longest wait for a result.</summary>
    private static readonly TimeSpan CloseTimeout = TimeSpan.FromSeconds(20);

    /// <summary>Checks the forms without an owner.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShortForms_ShowACloseButton()
    {
        await CheckAsync(MessageBoxAsync.ShowAsync, string.Empty, string.Empty, string.Empty, CloseCaption);
        await CheckAsync(static text => MessageBoxAsync.ShowAsync(text, Heading), Heading, string.Empty, string.Empty, CloseCaption);
    }

    /// <summary>Checks each choice of button.</summary>
    /// <param name="buttons">The button to show.</param>
    /// <param name="primary">The expected first caption.</param>
    /// <param name="secondary">The expected second caption.</param>
    /// <param name="close">The expected caption of the close button.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(MessageBoxButton.Primary, "OK", "", "")]
    [Arguments(MessageBoxButton.Secondary, "", "Cancel", "")]
    [Arguments(MessageBoxButton.Close, "", "", CloseCaption)]
    [Arguments((MessageBoxButton)99, "", "", "")]
    public async Task Button_IsShown(MessageBoxButton buttons, string primary, string secondary, string close)
    {
        await CheckAsync(text => MessageBoxAsync.ShowAsync(text, Heading, buttons), Heading, primary, secondary, close);
        var owner = new Controls.Window();
        owner.Show();
        await CheckAsync(text => MessageBoxAsync.ShowAsync(text, Heading, buttons, owner), Heading, primary, secondary, close);
        owner.Close();
    }

    /// <summary>Opens a message box, checks it, and closes it.</summary>
    /// <param name="show">Opens a message box with some text.</param>
    /// <param name="title">The expected title.</param>
    /// <param name="primary">The expected first caption.</param>
    /// <param name="secondary">The expected second caption.</param>
    /// <param name="close">The expected caption of the close button.</param>
    /// <returns>A task representing the check.</returns>
    private static async Task CheckAsync(Func<string, Task<MessageBoxResult>> show, string title, string primary, string secondary, string close)
    {
        var text = Guid.NewGuid().ToString();
        MessageBox? box = null;
        using var opened = Window.WindowOpenedEvent.AddClassHandler<MessageBox>((opening, _) => box = Equals(opening.Content, text) ? opening : box);
        var result = show(text);

        await Assert.That(box).IsNotNull();
        await Assert.That(box!.Title).IsEqualTo(title);
        await Assert.That(box.PrimaryButtonText).IsEqualTo(primary);
        await Assert.That(box.SecondaryButtonText).IsEqualTo(secondary);
        await Assert.That(box.CloseButtonText).IsEqualTo(close);
        box.Close(MessageBoxResult.Secondary);
        await Assert.That(await result.WaitAsync(CloseTimeout)).IsEqualTo(MessageBoxResult.Secondary);
    }
}
