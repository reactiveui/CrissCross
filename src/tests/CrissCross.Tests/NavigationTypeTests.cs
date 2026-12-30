// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="NavigationType"/>.</summary>
[System.Diagnostics.DebuggerDisplay("{DebuggerDisplay,nq}")]
public class NavigationTypeTests
{
    /// <summary>Provides the expected enum value for refresh navigation.</summary>
    private const int RefreshNavigationTypeValue = 2;

    /// <summary>Gets a debugger-safe representation of this test fixture.</summary>
    [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Verifies that new, back and refresh navigation retain their numeric enum values.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigationType_Enum_HasCorrectValues()
    {
        var values = new Dictionary<NavigationType, int>();
        foreach (var value in Enum.GetValues<NavigationType>())
        {
            values.Add(value, (int)value);
        }

        // Assert
        await Assert.That(values[NavigationType.New]).IsEqualTo(0);
        await Assert.That(values[NavigationType.Back]).IsEqualTo(1);
        await Assert.That(values[NavigationType.Refresh]).IsEqualTo(RefreshNavigationTypeValue);
    }
}
