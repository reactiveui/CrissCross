// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CrissCross.Tests;

/// <summary>Tests <see cref="ValidationMessage"/>.</summary>
public partial class ValidationMessageTests
{
    /// <summary>Provides the email field key.</summary>
    private const string EmailFieldKey = "email";

    /// <summary>Verifies that an error blocks validation and uses the supplied display text.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ValidationMessage_Error_IsBlockingAndUsesExplicitDisplayText()
    {
        var action = new TestCommand();
        var message = new ValidationMessage(
            EmailFieldKey,
            "Email address",
            "Enter a valid email address.",
            ValidationSeverity.Error,
            action);

        await Assert.That(message.IsBlocking).IsTrue();
        await Assert.That(message.HasRemediation).IsTrue();
        await Assert.That(message.DisplayText).IsEqualTo("Email address: Enter a valid email address.");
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
