// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules;

/// <summary>Decides the state of a command button when its command starts or stops.</summary>
internal static class CommandButtonTransitions
{
    /// <summary>Gets the state that follows a change of the executing flag.</summary>
    /// <param name="isExecuting">Whether the command now runs.</param>
    /// <param name="current">The state before the change.</param>
    /// <returns>Executing while the command runs. Idle when it stops, unless an outcome was already set.</returns>
    internal static CommandButtonState Next(bool isExecuting, CommandButtonState current)
    {
        if (isExecuting)
        {
            return CommandButtonState.Executing;
        }

        return current == CommandButtonState.Executing ? CommandButtonState.Idle : current;
    }
}
