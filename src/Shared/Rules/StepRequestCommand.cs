// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Windows.Input;

namespace CrissCross.ControlRules;

/// <summary>A command that asks a stepper to move to the step its parameter names.</summary>
/// <param name="request">Takes the key of the step asked for, or null when the parameter names none.</param>
internal sealed class StepRequestCommand(Action<string?> request) : ICommand
{
    /// <inheritdoc/>
    public event EventHandler? CanExecuteChanged;

    /// <summary>Tells whether the parameter can name a step to move to.</summary>
    /// <param name="parameter">A step, or the key of one.</param>
    /// <returns>True for an available step or for text.</returns>
    public bool CanExecute(object? parameter) => parameter is StepDescriptor { IsAvailable: true } or string;

    /// <summary>Asks for the step the parameter names.</summary>
    /// <param name="parameter">A step, or the key of one.</param>
    public void Execute(object? parameter)
    {
        var key = parameter switch
        {
            StepDescriptor step => step.Key,
            string value => value,
            _ => null,
        };
        request(key);
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
