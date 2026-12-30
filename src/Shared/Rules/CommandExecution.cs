// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;

namespace CrissCross.ControlRules;

/// <summary>Runs the commands that controls are given, in the same way on every UI framework.</summary>
internal static class CommandExecution
{
    /// <summary>Records a value on its owner, then runs a command with it if the command accepts it.</summary>
    /// <typeparam name="TOwner">The type that keeps the value.</typeparam>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="owner">The owner.</param>
    /// <param name="value">The value.</param>
    /// <param name="record">Stores the value.</param>
    /// <param name="command">The command.</param>
    internal static void RecordAndExecute<TOwner, TValue>(TOwner owner, TValue value, Action<TOwner, TValue> record, ICommand? command)
    {
        record(owner, value);
        _ = TryExecute(command, value);
    }

    /// <summary>Runs a command when there is one and it accepts the parameter.</summary>
    /// <param name="command">The command, or null when none is set.</param>
    /// <param name="parameter">The command parameter.</param>
    /// <returns><see langword="true"/> when the command ran.</returns>
    internal static bool TryExecute(ICommand? command, object? parameter)
    {
        if (command?.CanExecute(parameter) != true)
        {
            return false;
        }

        command.Execute(parameter);
        return true;
    }

    /// <summary>Runs a command with the parameter, or with no parameter when the command rejects it.</summary>
    /// <param name="command">The command, or null when none is set.</param>
    /// <param name="parameter">The preferred command parameter.</param>
    /// <returns><see langword="true"/> when the command ran.</returns>
    internal static bool TryExecuteWithFallback(ICommand? command, object? parameter) =>
        TryExecute(command, parameter) || TryExecute(command, null);
}
