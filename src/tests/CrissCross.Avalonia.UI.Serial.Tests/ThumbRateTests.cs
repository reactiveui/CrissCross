// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Button = Avalonia.Controls.Button;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the thumbs set the rating, take it back, and report it.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class ThumbRateTests
{
    /// <summary>Checks clicking a thumb rates, and clicking it again takes the rating back.</summary>
    /// <param name="part">The name of the button.</param>
    /// <param name="expected">The rating.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("PART_ThumbUp", ThumbRateState.Liked)]
    [Arguments("PART_ThumbDown", ThumbRateState.Disliked)]
    public async Task Click_TogglesTheRating(string part, ThumbRateState expected)
    {
        var control = new ThumbRate();
        var states = new List<ThumbRateState>();
        control.StateChanged += (_, _) => states.Add(control.State);
        using var host = new ControlHost(control);
        var button = host.Find<Button>(part);

        host.Click(button);
        host.Click(button);

        await Assert.That(string.Join(' ', states)).IsEqualTo($"{expected} {ThumbRateState.None}");
    }

    /// <summary>Checks a command gets the rating after the change was reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Commands_GetTheRating()
    {
        var log = new List<string>();
        var control = new ThumbRate { ThumbUpCommand = new LogCommand(log), ThumbDownCommand = new LogCommand(log) };
        control.StateChanged += (_, _) => log.Add("changed");

        control.ThumbUp();
        control.ThumbDown();

        await Assert.That(string.Join(' ', log)).IsEqualTo("changed Liked changed Disliked");
    }

    /// <summary>Checks a rating set from code is reported once, and only when it differs.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RatingFromCode_IsReported()
    {
        var control = new ThumbRate();
        var count = 0;
        control.StateChanged += (_, _) => count++;

        control.State = ThumbRateState.Liked;
        control.State = ThumbRateState.Liked;

        await Assert.That(count).IsEqualTo(1);
    }

    /// <summary>A command that writes down its parameter.</summary>
    /// <param name="log">The place to write to.</param>
    private sealed class LogCommand(List<string> log) : System.Windows.Input.ICommand
    {
        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Execute(object? parameter) => log.Add($"{parameter}");
    }
}
