// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;

#if CRISSCROSS_WINUI && REACTIVE_SHIM

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM

namespace CrissCross.Reactive.WPF.UI.Tests;
#else

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A command that records what it is given.</summary>
/// <param name="allowed">Whether it can run.</param>
internal sealed class RecordingCommand(bool allowed) : ICommand
{
    /// <inheritdoc/>
    public event EventHandler? CanExecuteChanged
    {
        add => _ = value;
        remove => _ = value;
    }

    /// <summary>Gets the parameters the command ran with.</summary>
    internal List<object?> Sent { get; } = [];

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool CanExecute(object? parameter) => allowed;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Execute(object? parameter) => Sent.Add(parameter);
}
