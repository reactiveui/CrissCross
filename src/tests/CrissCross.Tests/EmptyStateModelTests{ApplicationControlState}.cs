// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CrissCross.Tests;

/// <summary>Tests <see cref="EmptyStateModel"/>.</summary>
public partial class EmptyStateModelTests
{
    /// <summary>Verifies that an empty state exposes its primary action when the command can run.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task EmptyStateModel_WithPrimaryAction_ReportsActionAvailability()
    {
        var action = new TestCommand();
        var model = new EmptyStateModel(
            "No matching records",
            "Clear filters or create a new record.",
            EmptyStateVariant.NoResults,
            "Clear filters",
            action);

        await Assert.That(model.HasPrimaryAction).IsTrue();
        await Assert.That(model.HasSecondaryAction).IsFalse();
        await Assert.That(model.Variant).IsEqualTo(EmptyStateVariant.NoResults);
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
