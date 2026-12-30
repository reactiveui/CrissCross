// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="NumberText"/>.</summary>
public sealed class NumberTextTests
{
    /// <summary>Checks no number writes nothing.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task Format_WritesNothingWithoutANumber() =>
        await Assert.That(NumberText.Format<int>(null, CultureInfo.InvariantCulture)).IsEqualTo(string.Empty);

    /// <summary>Checks text that is not a number reads as none.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task Parse_GivesNoNumberForOtherText()
    {
        await Assert.That(NumberText.ParseDouble("one", CultureInfo.InvariantCulture)).IsNull();
        await Assert.That(NumberText.ParseInt("1.5", CultureInfo.InvariantCulture)).IsNull();
        await Assert.That(NumberText.ParseUInt("-1", CultureInfo.InvariantCulture)).IsNull();
    }
}
