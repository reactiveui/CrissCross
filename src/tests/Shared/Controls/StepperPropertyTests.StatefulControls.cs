// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;
using Grid = CrissCross.Reactive.WinUI.UI.Controls.Grid;
using IViewFor = ReactiveUI.Binding.Reactive.IViewFor;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;
using Grid = CrissCross.WinUI.UI.Controls.Grid;
using IViewFor = ReactiveUI.Binding.IViewFor;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using IViewFor = ReactiveUI.Binding.Reactive.IViewFor;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using IViewFor = ReactiveUI.Binding.IViewFor;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>Stepper</c>.</summary>
public sealed partial class StepperPropertyTests
{
    /// <summary>The largest number of requests made in one sample.</summary>
    internal const int MostRequests = 12;

    /// <summary>The number of steps used.</summary>
    private const int StepCount = 4;

    /// <summary>Verifies the stepper moves only to available steps and tells the host.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Stepper_MovesBetweenAvailableSteps()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var requests = Gen.Int[-2, StepCount].Array[0, MostRequests];
            Gen.Select(Gen.Bool.Array[StepCount], requests, Drawn.Of).Sample(
                static (enabled, moves) =>
                {
                    var steps = new StepDescriptor[StepCount];
                    for (var i = 0; i < steps.Length; i++)
                    {
                        var options = new StepDescriptorOptions { IsEnabled = i == 0 || enabled[i] };
                        steps[i] = new($"step{i}", "title", options);
                    }

                    var command = new RecordingCommand(true);
                    var stepper = new Stepper { StepRequestedCommand = command, State = new(steps, "step0") };
                    var current = 0;
                    var expected = 0;
                    foreach (var move in moves)
                    {
                        if (move < 0)
                        {
                            var forward = move == -1;
                            var target = current + (forward ? 1 : -1);
                            var can = target is >= 0 and < StepCount && steps[target].IsAvailable
                                && stepper.State!.CurrentIndex == current;
                            var step = forward ? stepper.NextStepCommand : stepper.PreviousStepCommand;
                            if (step.CanExecute(null) && can)
                            {
                                step.Execute(null);
                                current = target;
                                expected++;
                                stepper.State = new(steps, stepper.CurrentKey);
                            }
                        }
                        else if (move < StepCount)
                        {
                            stepper.JumpToStepCommand.Execute(steps[move]);
                            if (steps[move].IsAvailable)
                            {
                                current = move;
                                expected++;
                                stepper.State = new(steps, stepper.CurrentKey);
                            }
                        }
                        else
                        {
                            stepper.RequestStep("  ");
                            stepper.RequestStep("missing");
                        }
                    }

                    return stepper.CurrentKey == steps[current].Key && command.Sent.Count == expected;
                },
                iter: 50,
                threads: 1);
            return true;
        }
    }
}
