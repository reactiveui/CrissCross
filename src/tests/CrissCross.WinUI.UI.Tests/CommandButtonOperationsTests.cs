// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what a command button shows in each state.</summary>
public sealed class CommandButtonOperationsTests
{
    /// <summary>The content at rest.</summary>
    private const string Rest = "rest";

    /// <summary>The content while executing.</summary>
    private const string Busy = "busy";

    /// <summary>The content after a failure.</summary>
    private const string Failure = "error";

    /// <summary>A state without content of its own shows the resting content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectContent_FallsBackToTheContent()
    {
        await Assert.That(CommandButtonOperations.SelectContent(CommandButtonState.Executing, Rest, null, Failure)).IsEqualTo(Rest);
        await Assert.That(CommandButtonOperations.SelectContent(CommandButtonState.Failed, Rest, Busy, null)).IsEqualTo(Rest);
    }

    /// <summary>Without template parts there is nothing to change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Show_WithoutParts_DoesNothing()
    {
        var parts = default(CommandButtonControlState);
        await Assert.That(() => CommandButtonOperations.Show(in parts, CommandButtonState.Executing, null, Rest, Busy, Failure)).ThrowsNothing();
    }

    /// <summary>An executing command without progress shows a moving bar, and hides it afterwards.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Show_MovesTheBarWhileExecuting()
    {
        var parts = new CommandButtonControlState { Presenter = new(), ProgressBar = new() };
        CommandButtonOperations.Show(in parts, CommandButtonState.Executing, null, Rest, Busy, Failure);
        var busy = parts.ProgressBar.IsIndeterminate && parts.ProgressBar.Visibility == Visibility.Visible && Equals(parts.Presenter.Content, Busy);
        CommandButtonOperations.Show(in parts, CommandButtonState.Failed, null, Rest, Busy, Failure);
        await Assert.That((busy && !parts.ProgressBar.IsIndeterminate && parts.ProgressBar.Visibility == Visibility.Collapsed && Equals(parts.Presenter.Content, Failure))).IsTrue();
    }
}
