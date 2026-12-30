// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the info badge severity values.</summary>
public sealed class InfoBadgeSeverityPropertyTests
{
    /// <summary>Checks the names and numbers, which callers may store, stay as they are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NamesAndNumbers_AreStable()
    {
        string[] names = ["Informational", "Success", "Warning", "Error"];
        var checks = PropertyCheck.Holds(Gen.Enum<InfoBadgeSeverity>(), severity => names[(int)severity] == severity.ToString());

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(Enum.GetValues<InfoBadgeSeverity>().Length).IsEqualTo(names.Length);
    }
}
