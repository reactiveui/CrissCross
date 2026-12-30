// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.VisualTree;
using ReactiveUI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
#else
using CrissCross.Avalonia.UI.Appearance;
#endif
using static CrissCross.Avalonia.UI.Tests.AvaloniaWorkflowTemplateFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>Stepper</c>.</summary>
public sealed partial class StepperTests
{
    /// <summary>Verifies workflow and validation item templates display model labels and dispatch their commands.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task StepperAndValidation_RenderModelContentAndClearState()
    {
        var prepare = new StepDescriptor("prepare", "Prepare equipment");
        var run = new StepDescriptor("run", "Run equipment");
        var message = new ValidationMessage(PressureField, "Pressure", "Set a safe pressure");
        string? requestedStep = null;
        ValidationMessage? requestedMessage = null;
        using var stepCommand = ReactiveCommand.Create<string>(key => requestedStep = key);
        using var fieldCommand = ReactiveCommand.Create<ValidationMessage>(value => requestedMessage = value);
        var stepper = new Controls.Stepper { State = new([prepare, run], prepare.Key), StepRequestedCommand = stepCommand };
        var validation = new Controls.ValidationSummary { SummaryState = new([message]), NavigateToFieldCommand = fieldCommand };
        var window = new Window { Content = new StackPanel { Children = { stepper, validation } } };
        try
        {
            window.Show();
            window.UpdateLayout();
            await Assert.That(HasText(stepper, prepare.DisplayTitle)).IsTrue();
            await Assert.That(HasText(stepper, run.DisplayTitle)).IsTrue();
            await Assert.That(HasText(validation, message.DisplayText)).IsTrue();
            var next = FindVisual<Button>(stepper, static button => Equals(button.Content, "Next"));
            await Assert.That(next.IsEnabled).IsTrue();
            next.Command!.Execute(next.CommandParameter);
            await Assert.That(requestedStep).IsEqualTo(run.Key);
            var field = FindVisual<Button>(validation, static _ => true);
            field.Command!.Execute(field.CommandParameter);
            await Assert.That(requestedMessage).IsSameReferenceAs(message);
            stepper.State = null;
            validation.SummaryState = null;
            window.UpdateLayout();
            await Assert.That(stepper.CurrentKey).IsNull();
            await Assert.That(stepper.ItemsSource is null).IsTrue();
            await Assert.That(validation.ItemsSource is null).IsTrue();
            await Assert.That(next.IsEnabled).IsFalse();
        }
        finally
        {
            window.Close();
        }
    }
}
