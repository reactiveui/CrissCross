// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Tests;

/// <summary>Tests <see cref="PropertyGridState"/>.</summary>
public sealed partial class PropertyGridStateTests
{
    /// <summary>Provides the expected active filter threshold.</summary>
    private const int PriorityThreshold = 2;

    /// <summary>Verifies property descriptor formatting, update snapshots, grouping, and every grid summary branch.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task PropertyInspector_ProjectsFormattingValidationAndSummaryBranches()
    {
        var reset = new TestCommand();
        var valid = new PropertyDescriptorModel(
            " enabled ",
            " Enabled ",
            new PropertyDescriptorOptions { Category = "  General ", Value = true, OriginalValue = false, ResetCommand = reset, TemplateKey = " editor ", Choices = [true, false] });
        var pending = new PropertyDescriptorModel(
            "when",
            "When",
            new PropertyDescriptorOptions
            {
                Category = "Timing", Value = new DateTimeOffset(2026, 7, 26, 14, 30, 0, TimeSpan.Zero),
                OriginalValue = null, IsReadOnly = true,
                ValidationMessages = [new ValidationMessage("when", "When", "Loading", ValidationSeverity.Pending)],
            });
        var invalid = new PropertyDescriptorModel(
            "name",
            "Name",
            new PropertyDescriptorOptions { Value = string.Empty, OriginalValue = string.Empty, ValidationMessages = [new ValidationMessage("name", "Name", "Required")] });
        var group = new PropertyDescriptorGroup(string.Empty, [valid, invalid]);
        var empty = new PropertyGridState();
        var modified = new PropertyGridState([valid]);
        var errors = new PropertyGridState([valid, invalid], " general ");
        var committing = new PropertyGridState([valid], null, true);

        await Assert.That(valid.Key).IsEqualTo("enabled");
        await Assert.That(valid.DisplayName).IsEqualTo("Enabled");
        await Assert.That(valid.CategoryKey).IsEqualTo("General:enabled");
        await Assert.That(valid.ValueDisplayText).IsEqualTo("True");
        await Assert.That(valid.HasChoices).IsTrue();
        await Assert.That(valid.CanReset).IsTrue();
        await Assert.That(valid.WithValue(false).IsModified).IsFalse();
        await Assert.That(pending.ValueDisplayText).IsEqualTo("2026-07-26 14:30");
        await Assert.That(pending.IsPending).IsTrue();
        await Assert.That(pending.CanEdit).IsFalse();
        await Assert.That(invalid.HasValue).IsFalse();
        await Assert.That(invalid.IsInvalid).IsTrue();
        await Assert.That(group.Name).IsEqualTo("General");
        await Assert.That(group.HasValidationErrors).IsTrue();
        await Assert.That(group.HasModifiedDescriptors).IsTrue();
        await Assert.That(empty.SummaryText).IsEqualTo("No properties");
        await Assert.That(modified.SummaryText).IsEqualTo("1 properties, 1 modified");
        await Assert.That(modified.CanCommit).IsTrue();
        await Assert.That(modified.CanReset).IsTrue();
        await Assert.That(errors.SummaryText).IsEqualTo("2 properties, 1 invalid");
        await Assert.That(errors.VisibleDescriptorCount).IsEqualTo(PriorityThreshold);
        await Assert.That(errors.GetDescriptor(MissingKey)).IsNull();
        await Assert.That(committing.CanCommit).IsFalse();
        await Assert.That(committing.CanReset).IsFalse();
    }

    /// <summary>Provides a command with the simple always-enabled behavior used by immutable state tests.</summary>
    private sealed class TestCommand : System.Windows.Input.ICommand
    {
        /// <summary>Occurs when command execution availability changes.</summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Determines whether the command may execute.</summary>
        /// <param name="parameter">The optional command parameter.</param>
        /// <returns><c>true</c>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <summary>Executes the command and publishes its reactive event boundary.</summary>
        /// <param name="parameter">The optional command parameter.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Execute(object? parameter) => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
