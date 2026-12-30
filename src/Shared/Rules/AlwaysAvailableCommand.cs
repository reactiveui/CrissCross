// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CrissCross.ControlRules;

/// <summary>A command that can always run and reports a change of availability after each run.</summary>
/// <param name="execute">The action that receives the command parameter.</param>
internal sealed class AlwaysAvailableCommand(Action<object?> execute) : ICommand
{
    /// <inheritdoc/>
    public event EventHandler? CanExecuteChanged;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool CanExecute(object? parameter) => true;

    /// <inheritdoc/>
    public void Execute(object? parameter)
    {
        execute(parameter);
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
