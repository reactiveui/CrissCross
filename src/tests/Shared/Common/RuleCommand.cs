// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CrissCross.ControlRules.Tests;

/// <summary>A command that records what it was run with and accepts only the parameters it is told to.</summary>
/// <param name="accepts">Decides which parameters the command accepts.</param>
internal sealed class RuleCommand(Func<object?, bool> accepts) : ICommand
{
    /// <summary>The parameters the command ran with.</summary>
    private readonly List<object?> _runs = [];

    /// <inheritdoc/>
    public event EventHandler? CanExecuteChanged
    {
        add => _ = value;
        remove => _ = value;
    }

    /// <summary>Gets the parameters the command ran with.</summary>
    public IReadOnlyList<object?> Runs => _runs;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool CanExecute(object? parameter) => accepts(parameter);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Execute(object? parameter) => _runs.Add(parameter);
}
