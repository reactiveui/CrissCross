// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="ValidationSummaryState"/>.</summary>
public sealed partial class ValidationSummaryStateTests
{
    /// <summary>Provides the expected active filter threshold.</summary>
    private const int PriorityThreshold = 2;

    /// <summary>Verifies empty and plural validation summaries retain their lookup and first-error semantics.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ValidationSummaries_ProjectEmptyPluralAndFieldLookupStates()
    {
        var empty = new ValidationSummaryState(null);
        var error = new ValidationMessage(Email, Email, "Required");
        var summary = new ValidationSummaryState(
            [error, new ValidationMessage("email", Email, "Duplicate"),
                new ValidationMessage("warning", "Warning", "Review", ValidationSeverity.Warning),
                new ValidationMessage("pending", "Pending", "Checking", ValidationSeverity.Pending)]);

        await Assert.That(empty.IsValid).IsTrue();
        await Assert.That(empty.SummaryText).IsEqualTo("No validation messages");
        await Assert.That(empty.FirstError).IsNull();
        await Assert.That(empty.GetMessagesForField(string.Empty)).Count().IsEqualTo(0);
        await Assert.That(summary.SummaryText).IsEqualTo("2 errors, 1 warning, 1 pending");
        await Assert.That(summary.FirstError).IsEqualTo(error);
        await Assert.That(summary.GetMessagesForField(" EMAIL ")).Count().IsEqualTo(PriorityThreshold);
    }
}
