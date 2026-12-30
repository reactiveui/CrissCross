// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the command button state follows the running flag.</summary>
public sealed class CommandButtonPropertyTests
{
    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var progress = Gen.Double.Unit.Nullable();
        var checks = BindablePropertyCheck.Holds(Gen.Enum<CommandButtonState>(), CommandButton.StateProperty, static (CommandButton c) => c.State, static (c, v) => c.State = v)
            + BindablePropertyCheck.Holds(Gen.Bool, CommandButton.IsExecutingProperty, static (CommandButton c) => c.IsExecuting, static (c, v) => c.IsExecuting = v)
            + BindablePropertyCheck.Holds(progress, CommandButton.ProgressProperty, static (CommandButton c) => c.Progress, static (c, v) => c.Progress = v)
            + BindablePropertyCheck.Holds(Text, CommandButton.ExecutingTextProperty, static (CommandButton c) => c.ExecutingText, static (c, v) => c.ExecutingText = v)
            + BindablePropertyCheck.Holds(Text, CommandButton.ErrorTextProperty, static (CommandButton c) => c.ErrorText, static (c, v) => c.ErrorText = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks any run of flag and state changes matches the documented rule.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsExecuting_DrivesTheState()
    {
        var changes = Gen.Select(Gen.Bool, Gen.Enum<CommandButtonState>(), Gen.Bool, Drawn.Of).List[0, 8];
        var checks = PropertyCheck.Holds(changes, static list =>
        {
            var button = new CommandButton();
            var state = CommandButtonState.Idle;
            var running = false;
            foreach (var (setState, value, flag) in list)
            {
                if (setState)
                {
                    button.State = value;
                    state = value;
                }
                else if (flag != running)
                {
                    button.IsExecuting = flag;
                    running = flag;
                    var ended = state == CommandButtonState.Executing ? CommandButtonState.Idle : state;
                    state = flag ? CommandButtonState.Executing : ended;
                }

                if (button.State != state || button.IsExecuting != running)
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the other properties keep their values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Properties_RoundTrip()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Double[0, 1].Nullable(), Text, Text, Drawn.Of), static input =>
        {
            var (progress, executing, error) = input;
            var button = new CommandButton { Progress = progress, ExecutingText = executing, ErrorText = error };
            return Equals(button.Progress, progress) && button.ExecutingText == executing && button.ErrorText == error;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
