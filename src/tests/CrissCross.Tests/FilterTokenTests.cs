// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="FilterToken"/>.</summary>
[System.Diagnostics.DebuggerDisplay("{DebuggerDisplay,nq}")]
public class FilterTokenTests
{
    /// <summary>Gets a debugger-safe representation of this test fixture.</summary>
    [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Verifies that a removable filter token keeps both its display text and a key derived from the filter.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task FilterToken_RemovableToken_UsesDisplayTextAndStableKey()
    {
        var token = new FilterToken("area", FilterOperator.Contains, "north", "Area contains north");

        await Assert.That(token.Key).IsEqualTo("area:Contains:north");
        await Assert.That(token.DisplayText).IsEqualTo("Area contains north");
        await Assert.That(token.IsRemovable).IsTrue();
    }
}
