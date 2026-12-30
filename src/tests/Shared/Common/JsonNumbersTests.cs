// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json;

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="JsonNumbers"/>.</summary>
public sealed class JsonNumbersTests
{
    /// <summary>A fraction.</summary>
    private const double Fraction = 1.5;

    /// <summary>A fraction is read, and a number too large for a double is infinity.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadDouble_ReadsFractionsAndHugeNumbers()
    {
        using var document = JsonDocument.Parse("[1.5,1e999]");

        await Assert.That(JsonNumbers.ReadDouble(document.RootElement[0])).IsEqualTo((object)Fraction);
        await Assert.That(JsonNumbers.ReadDouble(document.RootElement[1])).IsEqualTo((object)double.PositiveInfinity);
    }
}
