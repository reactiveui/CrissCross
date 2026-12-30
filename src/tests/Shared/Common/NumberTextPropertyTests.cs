// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="NumberText"/>.</summary>
public sealed class NumberTextPropertyTests
{
    /// <summary>A written whole number reads back.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task FormatReadsBack() =>
        await Assert.That(static () => Gen.Select(Gen.Int, Gen.UInt, Gen.Double[-1_000_000D, 1_000_000D], Drawn.Of).Sample(static (signed, unsigned, real) =>
        {
            var culture = CultureInfo.InvariantCulture;
            return NumberText.ParseInt(NumberText.Format<int>(signed, culture), culture) == signed
                && NumberText.ParseUInt(NumberText.Format<uint>(unsigned, culture), culture) == unsigned
                && NumberText.ParseDouble(NumberText.Format<double>(real, culture), culture) is { } read
                && read.CompareTo(real) == 0;
        })).ThrowsNothing();
}
