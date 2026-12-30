// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Text.Json;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="JsonNumbers"/>.</summary>
public sealed class JsonNumbersPropertyTests
{
    /// <summary>Every finite number reads back as written.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadDouble_ReadsBackFiniteNumbers() =>
        await Assert.That(static () => Gen.Double.Where(double.IsFinite).Sample(static number =>
        {
            using var document = JsonDocument.Parse(number.ToString("R", CultureInfo.InvariantCulture));
            return JsonNumbers.ReadDouble(document.RootElement) is double read && BitConverter.DoubleToInt64Bits(read) == BitConverter.DoubleToInt64Bits(number);
        })).ThrowsNothing();
}
