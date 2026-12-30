// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A command that accepts chosen parameters and records what it ran with.</summary>
/// <param name="acceptsItems">True when a parameter is accepted.</param>
/// <param name="acceptsNothing">True when no parameter is accepted.</param>
[DebuggerDisplay("SelectiveCommand: {Executions.Count} executions")]
internal sealed class SelectiveCommand(bool acceptsItems, bool acceptsNothing) : ICommand
{
    /// <inheritdoc/>
    public event EventHandler? CanExecuteChanged
    {
        add => _ = value;
        remove => _ = value;
    }

    /// <summary>Gets the parameters the command ran with.</summary>
    internal List<object?> Executions { get; } = [];

    /// <inheritdoc/>
    public bool CanExecute(object? parameter) => parameter is null ? acceptsNothing : acceptsItems;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Execute(object? parameter) => Executions.Add(parameter);
}
