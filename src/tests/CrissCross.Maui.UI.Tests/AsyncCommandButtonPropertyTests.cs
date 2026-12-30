// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the cancel settings of the asynchronous command button.</summary>
public sealed class AsyncCommandButtonPropertyTests
{
    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var checks = BindablePropertyCheck.Holds(Commands, AsyncCommandButton.CancelCommandProperty, static (AsyncCommandButton c) => c.CancelCommand, static (c, v) => c.CancelCommand = v)
            + BindablePropertyCheck.Holds(Text, AsyncCommandButton.CancelTextProperty, static (AsyncCommandButton c) => c.CancelText, static (c, v) => c.CancelText = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the cancel command and text keep their values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CancelSettings_RoundTrip()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Text, Gen.Bool, Drawn.Of), static input =>
        {
            var (text, hasCommand) = input;
            var command = hasCommand ? new RecordingCommand() : null;
            var button = new AsyncCommandButton { CancelText = text, CancelCommand = command };
            return button.CancelText == text && ReferenceEquals(button.CancelCommand, command);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the state of a command follows whether it runs, and its texts and progress are kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExecutionSettings_RoundTripAndDriveTheState()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Text, Text, Gen.Double[0, 1], Drawn.Of), static input =>
        {
            var (executing, error, progress) = input;
            var button = new AsyncCommandButton { ExecutingText = executing, ErrorText = error, Progress = progress };
            button.IsExecuting = true;
            var running = button.State == CommandButtonState.Executing;
            button.IsExecuting = false;
            return running
                && button.State != CommandButtonState.Executing
                && button.ExecutingText == executing
                && button.ErrorText == error
                && button.Progress.Equals(progress);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each execution setting and its bindable property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExecutionProperties_MatchTheirProperties()
    {
        var checks = BindablePropertyCheck.Holds(Gen.Enum<CommandButtonState>(), AsyncCommandButton.StateProperty, static (AsyncCommandButton c) => c.State, static (c, v) => c.State = v)
            + BindablePropertyCheck.Holds(Gen.Bool, AsyncCommandButton.IsExecutingProperty, static (AsyncCommandButton c) => c.IsExecuting, static (c, v) => c.IsExecuting = v)
            + BindablePropertyCheck.Holds(
                Gen.Double[0, 1].Select(static v => (double?)v),
                AsyncCommandButton.ProgressProperty,
                static (AsyncCommandButton c) => c.Progress,
                static (c, v) => c.Progress = v)
            + BindablePropertyCheck.Holds(Text, AsyncCommandButton.ExecutingTextProperty, static (AsyncCommandButton c) => c.ExecutingText, static (c, v) => c.ExecutingText = v)
            + BindablePropertyCheck.Holds(Text, AsyncCommandButton.ErrorTextProperty, static (AsyncCommandButton c) => c.ErrorText, static (c, v) => c.ErrorText = v);

        await Assert.That(checks).IsGreaterThan(0);
    }
}
