// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace CrissCross.Tests;

/// <summary>Tests <see cref="PropertyDescriptorModel"/>.</summary>
public partial class PropertyDescriptorModelTests
{
    /// <summary>Provides the connection category name.</summary>
    private const string ConnectionCategory = "Connection";

    /// <summary>Provides the modified property value.</summary>
    private const int ModifiedPropertyValue = 5;

    /// <summary>Provides the original property value.</summary>
    private const int OriginalPropertyValue = 3;

    /// <summary>Verifies that an invalid property can remain editable while reporting a change and validation errors.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task PropertyDescriptorModel_ModifiedInvalidDescriptor_ReportsEditableState()
    {
        var messages = new[] { new ValidationMessage("retryCount", "Retry count", "Must be between 1 and 3") };
        var resetCommand = new TestCommand();
        var descriptor = new PropertyDescriptorModel(
            "retryCount",
            "Retry count",
            new PropertyDescriptorOptions
            {
                Category = ConnectionCategory,
                EditorKind = PropertyEditorKind.Number,
                Value = ModifiedPropertyValue,
                OriginalValue = OriginalPropertyValue,
                ResetCommand = resetCommand,
                ValidationMessages = messages,
            });

        await Assert.That(descriptor.HasValue).IsTrue();
        await Assert.That(descriptor.ValueDisplayText).IsEqualTo("5");
        await Assert.That(descriptor.IsModified).IsTrue();
        await Assert.That(descriptor.IsInvalid).IsTrue();
        await Assert.That(descriptor.CanEdit).IsTrue();
        await Assert.That(descriptor.CanReset).IsTrue();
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
