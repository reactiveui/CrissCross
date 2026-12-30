// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>ValidationMessage</c>.</summary>
public sealed partial class ValidationMessageTests
{
    /// <summary>Checks a message without a field shows its trimmed text and offers remediation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MessageWithoutAField_ShowsOnlyItsText()
    {
        var error = new ValidationMessage(null, " ", " Failure ", ValidationSeverity.Error, new DelegateCommand());

        await Assert.That(error.HasField).IsFalse();
        await Assert.That(error.HasRemediation).IsTrue();
        await Assert.That(error.DisplayText).IsEqualTo("Failure");
    }
}
