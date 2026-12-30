// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="BbCodeImageAttributes"/>.</summary>
public sealed class BbCodeImageAttributesPropertyTests
{
    /// <summary>The widest size drawn, some of them beyond the largest allowed.</summary>
    private const double Widest = 10_000;

    /// <summary>The largest size an image may ask for.</summary>
    private const double Largest = 4096;

    /// <summary>A written size is read back, limited to the largest allowed, only when it is positive.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_ThenTryGetDimension_ReadsTheSizeBack() =>
        await Assert.That(static () => Gen.Double[-Widest, Widest].Sample(static size =>
        {
            var attributes = new Dictionary<string, string>(StringComparer.Ordinal);
            BbCodeImageAttributes.Add(attributes, (string[])[$"height={size.ToString("R", CultureInfo.InvariantCulture)}"], false);

            var found = BbCodeImageAttributes.TryGetDimension(attributes, "height", out var value);

            return found == size > 0 && (found ? Math.Abs(value - Math.Min(size, Largest)) < double.Epsilon : double.IsNaN(value));
        })).ThrowsNothing();
}
