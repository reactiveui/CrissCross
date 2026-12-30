// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Markup;
using NativeContent = Microsoft.UI.Xaml.Controls.ContentPresenter;
using NativeProgress = Microsoft.UI.Xaml.Controls.ProgressBar;
using NativeTemplate = Microsoft.UI.Xaml.Controls.ControlTemplate;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Subject = CrissCross.Reactive.WinUI.UI.Controls.AsyncCommandButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Subject = CrissCross.WinUI.UI.Controls.AsyncCommandButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the state and the progress of <c>AsyncCommandButton</c>.</summary>
public sealed partial class AsyncCommandButtonPropertyTests
{
    /// <summary>A template with the content and the progress parts.</summary>
    private const string PartsTemplate =
        """
        <ControlTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                         xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                         TargetType="Button">
          <StackPanel>
            <ContentPresenter x:Name="ContentPresenter" />
            <ProgressBar x:Name="PART_Progress" />
          </StackPanel>
        </ControlTemplate>
        """;

    /// <summary>The shown content and progress follow the state, the progress and the execution.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StateAndStatePropertyAndProgressAndProgressProperty_DriveTheParts()
    {
        var steps = Gen.Select(
            Gen.Enum<CommandButtonState>(),
            Gen.Bool,
            Gen.Double[0D, 100D].Nullable(),
            Gen.Bool,
            static (state, executing, progress, setState) => new StateStep(state, executing, progress, setState)).Array[1, 8];
        await Assert.That(await ShownSamples.Sample(
            steps,
            static (panel, sequence) =>
            {
                var button = new Subject { Template = (NativeTemplate)XamlReader.Load(PartsTemplate) };
                button.Content = "content";
                button.ExecutingContent = "busy";
                button.ErrorContent = "error";
                _ = ShownSamples.Place(panel, button);
                var presenter = ShownSamples.Descendant<NativeContent>(button)!;
                var bar = ShownSamples.Descendant<NativeProgress>(button)!;
                foreach (var step in sequence)
                {
                    var before = button.State;
                    var expected = step.State;
                    if (step.SetState)
                    {
                        button.State = step.State;
                    }
                    else
                    {
                        var changes = button.IsExecuting != step.Executing;
                        button.IsExecuting = step.Executing;
                        var finished = before == CommandButtonState.Executing ? CommandButtonState.Idle : before;
                        var requested = step.Executing ? CommandButtonState.Executing : finished;
                        expected = changes ? requested : before;
                    }

                    button.Progress = step.Progress;
                    var executing = expected == CommandButtonState.Executing;
                    var content = expected switch
                    {
                        CommandButtonState.Executing => "busy",
                        CommandButtonState.Failed => "error",
                        _ => "content",
                    };
                    if (button.State != expected
                        || !Equals(button.GetValue(Subject.StateProperty), expected)
                        || !Nullable.Equals(button.Progress, step.Progress)
                        || !Equals(button.GetValue(Subject.ProgressProperty), step.Progress)
                        || !Equals(presenter.Content, content)
                        || bar.Visibility != (executing ? Visibility.Visible : Visibility.Collapsed)
                        || bar.IsIndeterminate != (executing && step.Progress is null)
                        || !DoubleComparison.AreClose(bar.Value, step.Progress ?? 0D))
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();
    }

    /// <summary>One thing done to the button.</summary>
    /// <param name="State">The state to set.</param>
    /// <param name="Executing">The execution to set.</param>
    /// <param name="Progress">The progress to set.</param>
    /// <param name="SetState">Whether the state is set, rather than the execution.</param>
    private readonly record struct StateStep(CommandButtonState State, bool Executing, double? Progress, bool SetState);
}
