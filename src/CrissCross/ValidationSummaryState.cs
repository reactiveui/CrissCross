// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Immutable aggregate validation state for form summary controls and submit gating.</summary>
[System.Diagnostics.DebuggerDisplay("ValidationSummaryState: {Messages}")]
public sealed class ValidationSummaryState
{
    /// <summary>The messages of every summary that has none.</summary>
    private static readonly ReadOnlyCollection<ValidationMessage> NoMessages = new([]);

    /// <summary>Initializes a new instance of the <see cref="ValidationSummaryState"/> class.</summary>
    /// <param name="messages">The validation messages to summarize.</param>
    public ValidationSummaryState(IEnumerable<ValidationMessage>? messages)
    {
        ValidationMessage[] held = messages is null ? [] : [.. messages];
        var errorCount = 0;
        var warningCount = 0;
        var pendingCount = 0;
        foreach (var message in held)
        {
            if (message.Severity == ValidationSeverity.Error)
            {
                errorCount++;
            }
            else if (message.Severity == ValidationSeverity.Warning)
            {
                warningCount++;
            }
            else if (message.Severity == ValidationSeverity.Pending)
            {
                pendingCount++;
            }
        }

        Messages = held.Length == 0 ? NoMessages : new(held);
        ErrorCount = errorCount;
        WarningCount = warningCount;
        PendingCount = pendingCount;
    }

    /// <summary>Gets the summarized validation messages.</summary>
    public IReadOnlyList<ValidationMessage> Messages { get; }

    /// <summary>Gets the number of blocking validation errors.</summary>
    public int ErrorCount { get; }

    /// <summary>Gets the number of non-blocking warnings.</summary>
    public int WarningCount { get; }

    /// <summary>Gets the number of pending async validation checks.</summary>
    public int PendingCount { get; }

    /// <summary>Gets the number of messages that block form submission.</summary>
    public int BlockingCount => ErrorCount;

    /// <summary>Gets a value indicating whether the summary has blocking validation errors.</summary>
    public bool HasErrors => ErrorCount > 0;

    /// <summary>Gets a value indicating whether the summary has validation warnings.</summary>
    public bool HasWarnings => WarningCount > 0;

    /// <summary>Gets a value indicating whether the summary has validation work in progress.</summary>
    public bool IsPending => PendingCount > 0;

    /// <summary>Gets a value indicating whether the summary is valid and has no pending validation work.</summary>
    public bool IsValid => !HasErrors && !IsPending;

    /// <summary>Gets the first blocking error, if one exists.</summary>
    public ValidationMessage? FirstError => FindFirstError();

    /// <summary>Gets a compact summary string suitable for validation summary headers.</summary>
    public string SummaryText
    {
        get
        {
            var text = AddCount(string.Empty, ErrorCount, "error", "errors");
            text = AddCount(text, WarningCount, "warning", "warnings");
            text = AddCount(text, PendingCount, "pending", "pending");
            return text.Length == 0 ? "No validation messages" : text;
        }
    }

    /// <summary>Gets validation messages associated with a stable field key.</summary>
    /// <param name="fieldKey">The field key to match.</param>
    /// <returns>The messages associated with the field.</returns>
    public IReadOnlyList<ValidationMessage> GetMessagesForField(string fieldKey)
    {
        if (string.IsNullOrWhiteSpace(fieldKey))
        {
            return [];
        }

        var normalized = fieldKey.Trim();
        List<ValidationMessage>? matchingMessages = null;
        for (var index = 0; index < Messages.Count; index++)
        {
            var message = Messages[index];
            if (!string.Equals(message.FieldKey, normalized, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            matchingMessages ??= [];
            matchingMessages.Add(message);
        }

        return matchingMessages is null ? [] : matchingMessages;
    }

    /// <summary>Adds a labeled count to the summary text.</summary>
    /// <param name="text">The text of the earlier counts, or empty text when there is none.</param>
    /// <param name="count">The count to add. Zero adds nothing.</param>
    /// <param name="singular">The label for one.</param>
    /// <param name="plural">The label for more than one.</param>
    /// <returns>The text with the count.</returns>
    private static string AddCount(string text, int count, string singular, string plural)
    {
        if (count == 0)
        {
            return text;
        }

        var label = count == 1 ? singular : plural;
        return text.Length == 0 ? $"{count} {label}" : $"{text}, {count} {label}";
    }

    /// <summary>Finds the first blocking validation error.</summary>
    /// <returns>The first error, or <c>null</c> when none exists.</returns>
    private ValidationMessage? FindFirstError()
    {
        for (var index = 0; index < Messages.Count; index++)
        {
            var message = Messages[index];
            if (message.Severity == ValidationSeverity.Error)
            {
                return message;
            }
        }

        return null;
    }
}
