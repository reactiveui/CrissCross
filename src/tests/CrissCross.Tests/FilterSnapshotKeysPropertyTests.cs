// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Property tests for <see cref="FilterSnapshotKeys"/>.</summary>
public sealed class FilterSnapshotKeysPropertyTests
{
    /// <summary>The largest number of filters tried, which writes more text than the buffer on the stack holds.</summary>
    private const int Largest = 40;

    /// <summary>The number of characters in the longest field.</summary>
    private const int FieldLength = 20;

    /// <summary>The key joins the keys of the filters.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Create_JoinsTheKeysOfTheFilters() =>
        await Assert.That(static () => Gen.Select(
            Gen.String[Gen.Char.AlphaNumeric, 0, FieldLength],
            Gen.Enum<FilterOperator>(),
            Gen.Double,
            Gen.Bool,
            static (field, comparison, value, hasValue) => new FilterToken(field, comparison, hasValue ? value : null, field)).Array[0, Largest].Sample(static filters =>
                string.Equals(
                    FilterSnapshotKeys.Create(filters),
                    string.Join("|", Array.ConvertAll(filters, static filter => filter.Key)),
                    StringComparison.Ordinal))).ThrowsNothing();
}
