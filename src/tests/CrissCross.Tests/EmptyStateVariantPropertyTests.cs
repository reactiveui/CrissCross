// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Checks the empty state variants.</summary>
public sealed class EmptyStateVariantPropertyTests
{
    /// <summary>Checks every value keeps its name and number.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Values_KeepTheirNumbers() =>
        await Assert.That(EnumContract.Holds<EmptyStateVariant>("NoData NoResults Error Offline PermissionRequired")).IsGreaterThan(0);
}
