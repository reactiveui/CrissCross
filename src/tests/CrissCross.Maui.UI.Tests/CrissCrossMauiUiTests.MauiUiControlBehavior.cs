// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>CrissCrossMauiUi</c>.</summary>
public sealed partial class CrissCrossMauiUiTests
{
    /// <summary>Verifies every public parameterless MAUI UI element constructs and round-trips its declared state surface.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task PublicMauiControls_WhenConstructed_RoundTripDeclaredProperties()
    {
        var constructedCount = 0;
        var roundTrippedPropertyCount = 0;

        foreach (var entry in ControlCatalog.Entries)
        {
            var element = entry.Create();
            constructedCount++;

            foreach (var roundTrip in entry.RoundTrips)
            {
                roundTrip(element);
                roundTrippedPropertyCount++;
            }
        }

        await Assert.That(constructedCount).IsGreaterThan(0);
        await Assert.That(roundTrippedPropertyCount).IsGreaterThan(0);
    }
}
