// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what the box publishes without a click.</summary>
public sealed partial class CheckBoxModernTests
{
    /// <summary>Loading publishes the state the box starts with, and disposing twice is safe.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Loading_PublishesTheInitialState()
    {
        var box = new CheckBoxModern { Checked = true };
        var published = new List<CheckBoxResultEventArgs>();
        using var subscription = box.IsChecked.Subscribe(new Collector(published));

        await TestWindow.Show(box, async () => _ = await TestWindow.WaitUntil(() => published.Count > 0));
        box.Dispose();
        box.Dispose();

        await Assert.That($"{published[0].Checked} {published[0].UserClicked}").IsEqualTo("True False");
    }

    /// <summary>A disabled box still runs its command with the parameter, and stays clear when disabling must not check it.</summary>
    /// <param name="triggerDisabled">Whether disabling leaves the box clear.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Disabled_RunsTheCommandWithItsParameter(bool triggerDisabled)
    {
        var command = new RecordingCommand(true);
        var parameter = new object();
        using var box = new CheckBoxModern { Command = command, CommandParameter = parameter, DisabledState = DisabledState.Checked, TriggerDisabled = triggerDisabled };
        var published = new List<CheckBoxResultEventArgs>();
        using var subscription = box.IsChecked.Subscribe(new Collector(published));
        var seen = string.Empty;

        await TestWindow.Show(box, async () =>
        {
            _ = await TestWindow.WaitUntil(() => published.Count > 0);
            published.Clear();
            box.IsEnabled = false;
            _ = await TestWindow.WaitUntil(() => published.Count > 0);
            seen = $"{box.Checked} {published[0].Checked} {published[0].UserClicked} {command.Sent.Count} {ReferenceEquals(command.Sent[0], parameter)}";
        });

        await Assert.That(seen).IsEqualTo($"{!triggerDisabled} True False 1 True");
    }

    /// <summary>Records what a box publishes.</summary>
    /// <param name="published">Where each result goes.</param>
    private sealed class Collector(List<CheckBoxResultEventArgs> published) : IObserver<CheckBoxResultEventArgs>
    {
        /// <inheritdoc/>
        public void OnCompleted()
        {
            // The box completes the sequence when it is disposed.
        }

        /// <inheritdoc/>
        public void OnError(Exception error) => throw error;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void OnNext(CheckBoxResultEventArgs value) => published.Add(value);
    }
}
