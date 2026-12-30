// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="ValidationSummaryState"/>.</summary>
public partial class ValidationSummaryStateTests
{
    /// <summary>Provides the email field key.</summary>
    private const string EmailFieldKey = "email";

    /// <summary>Gets a symbol for email display-name assertions.</summary>
    private static string Email => nameof(Email);

    /// <summary>Verifies that a validation summary separates errors from warnings and finds messages by field.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ValidationSummaryState_MixedMessages_ReportsValidityCountsAndFieldMessages()
    {
        var messages = new[]
        {
            new ValidationMessage(EmailFieldKey, nameof(Email), "Required"),
            new ValidationMessage("password", "Password", "Weak", ValidationSeverity.Warning),
            new ValidationMessage("profile", "Profile", "Checking availability", ValidationSeverity.Pending),
        };

        var summary = new ValidationSummaryState(messages);
        var emailMessages = summary.GetMessagesForField(EmailFieldKey);

        await Assert.That(summary.IsValid).IsFalse();
        await Assert.That(summary.HasWarnings).IsTrue();
        await Assert.That(summary.IsPending).IsTrue();
        await Assert.That(summary.BlockingCount).IsEqualTo(1);
        await Assert.That(summary.WarningCount).IsEqualTo(1);
        await Assert.That(summary.SummaryText).IsEqualTo("1 error, 1 warning, 1 pending");
        await Assert.That(emailMessages).Count().IsEqualTo(1);
        await Assert.That(emailMessages[0].Message).IsEqualTo("Required");
    }
}
