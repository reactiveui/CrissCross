// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>ValidationSummaryState</c>.</summary>
public sealed partial class ValidationSummaryStateTests
{
    /// <summary>Provides the field key used by expression scenarios.</summary>
    private const string ExpressionFieldKey = "field";

    /// <summary>Provides the display name used by validation scenarios.</summary>
    private const string InvalidDisplayName = "Invalid";

    /// <summary>Provides the display name used by field-validation scenarios.</summary>
    private const string FieldDisplayName = "Field";

    /// <summary>Provides an undefined preset for fallback-label behavior.</summary>
    private const int UndefinedPresetValue = 999;

    /// <summary>Checks a blank field has no messages and the first error is found.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BlankFieldAndFirstError_AreResolved()
    {
        var blocking = new ValidationMessage(ExpressionFieldKey, FieldDisplayName, InvalidDisplayName);
        var pending = new ValidationMessage(ExpressionFieldKey, FieldDisplayName, "Checking", ValidationSeverity.Pending);
        var summary = new ValidationSummaryState([blocking, pending]);
        await Assert.That(summary.GetMessagesForField(" ")).IsEmpty();
        await Assert.That(summary.FirstError).IsEqualTo(blocking);
    }

    /// <summary>Checks only warnings are counted and summarised.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnknownSeverity_IsNotCounted()
    {
        var warning = new ValidationMessage(ExpressionFieldKey, FieldDisplayName, "Warning", ValidationSeverity.Warning);
        var unknownSeverity = new ValidationMessage(ExpressionFieldKey, FieldDisplayName, "Other", (ValidationSeverity)UndefinedPresetValue);
        var summary = new ValidationSummaryState([warning, unknownSeverity]);
        await Assert.That(summary.WarningCount).IsEqualTo(1);
        await Assert.That(summary.SummaryText).IsEqualTo("1 warning");
    }
}
