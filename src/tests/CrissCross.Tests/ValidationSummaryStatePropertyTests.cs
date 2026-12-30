// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks message counts and field lookup.</summary>
public sealed class ValidationSummaryStatePropertyTests
{
    /// <summary>The most messages.</summary>
    private const int MaximumMessages = 8;

    /// <summary>The largest number of properties or messages to generate.</summary>
    private const int MaximumItems = 4;

    /// <summary>Validation messages of every severity.</summary>
    private static readonly Gen<ValidationMessage> Message = Gen.Enum<ValidationSeverity>()
        .Select(static severity => new ValidationMessage("field", "Field", "message", severity));

    /// <summary>Checks the counts, the first error and lookup by field.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_CountsEachSeverity()
    {
        var message = Gen.Select(
            Gen.OneOf(null, " ", "name", " Name "),
            Gen.Enum<ValidationSeverity>(),
            static (field, severity) => new ValidationMessage(field, null, "message", severity));
        var inputs = Gen.Select(message.Array[0, MaximumMessages], Gen.OneOf("name", " NAME", " ", "other"), Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (messages, field) = input;
            var state = new ValidationSummaryState(messages);
            var matches = Array.FindAll(messages, candidate => candidate.FieldKey is { } key && key.Equals(field.Trim(), StringComparison.OrdinalIgnoreCase));
            return state.ErrorCount == Count(messages, ValidationSeverity.Error)
                && state.WarningCount == Count(messages, ValidationSeverity.Warning)
                && state.PendingCount == Count(messages, ValidationSeverity.Pending)
                && state.IsValid == !Array.Exists(messages, static candidate => candidate.Severity is ValidationSeverity.Error or ValidationSeverity.Pending)
                && ReferenceEquals(state.FirstError, Array.Find(messages, static candidate => candidate.Severity == ValidationSeverity.Error))
                && state.GetMessagesForField(field).SequenceEqual(matches);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a summary states each non-zero count, and finds messages by field.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Summary_StatesEachCount()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Message.Array[0, MaximumItems + MaximumItems], Generators.BlankText, Gen.Bool, Drawn.Of), static input =>
        {
            var (messages, blank, lazy) = input;
            var state = new ValidationSummaryState(lazy ? new Queue<ValidationMessage>(messages) : messages);
            var errors = Count(messages, ValidationSeverity.Error);
            var warnings = Count(messages, ValidationSeverity.Warning);
            var pending = Count(messages, ValidationSeverity.Pending);
            List<string> parts = [];
            if (errors > 0)
            {
                parts.Add(Plural(errors, "error"));
            }

            if (warnings > 0)
            {
                parts.Add(Plural(warnings, "warning"));
            }

            if (pending > 0)
            {
                parts.Add($"{pending} pending");
            }

            return state.Messages.SequenceEqual(messages)
                && state.BlockingCount == errors
                && state.HasErrors == errors > 0
                && state.HasWarnings == warnings > 0
                && state.IsPending == pending > 0
                && state.SummaryText == (parts.Count == 0 ? "No validation messages" : string.Join(", ", parts))
                && state.GetMessagesForField(blank!).Count == 0
                && new ValidationSummaryState(null) is { IsValid: true, Messages.Count: 0, FirstError: null };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a missing field key finds no messages.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullFieldKey_FindsNoMessages()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.RequiredText, static text =>
            new ValidationSummaryState([new(text, text, text)]).GetMessagesForField(null!).Count == 0);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Counts the messages of one severity.</summary>
    /// <param name="messages">The messages.</param>
    /// <param name="severity">The severity.</param>
    /// <returns>The count.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int Count(ValidationMessage[] messages, ValidationSeverity severity) =>
        Array.FindAll(messages, candidate => candidate.Severity == severity).Length;

    /// <summary>States a count of a countable noun.</summary>
    /// <param name="count">The count.</param>
    /// <param name="noun">The singular noun.</param>
    /// <returns>The text.</returns>
    private static string Plural(int count, string noun) => count == 1 ? $"1 {noun}" : $"{count} {noun}s";
}
