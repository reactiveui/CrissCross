// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CrissCross.Tests;

/// <summary>Tests <see cref="BusyOperation"/>.</summary>
public partial class BusyOperationTests
{
    /// <summary>Provides the determinate progress value.</summary>
    private const double DeterminateProgress = 0.42;

    /// <summary>Verifies that a busy operation with a progress value reports measurable progress and supports cancellation.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task BusyOperation_DeterminateProgress_IsActiveDeterminateAndCancellable()
    {
        var cancelCommand = new TestCommand();
        var operation = new BusyOperation("Importing", "42 items", DeterminateProgress, cancelCommand);

        await Assert.That(operation.IsActive).IsTrue();
        await Assert.That(operation.IsDeterminate).IsTrue();
        await Assert.That(operation.IsCancellable).IsTrue();
        await Assert.That(operation.Progress).IsEqualTo(DeterminateProgress);
    }

    /// <summary>Supplies an always-available command for control-state tests.</summary>
    private sealed class TestCommand : ICommand
    {
        /// <summary>Occurs when the test command runs.</summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Reports that this test command can always run.</summary>
        /// <param name="parameter">The command argument. This implementation ignores it.</param>
        /// <returns>Always true.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <summary>Raises the command availability event without running application code.</summary>
        /// <param name="parameter">The command argument. This implementation ignores it.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Execute(object? parameter) => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
