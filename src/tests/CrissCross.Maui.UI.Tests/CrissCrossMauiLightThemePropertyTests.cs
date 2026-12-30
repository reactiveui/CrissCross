// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Graphics;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the light theme.</summary>
public sealed class CrissCrossMauiLightThemePropertyTests
{
    /// <summary>Checks every key holds a color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EveryKey_IsAColor()
    {
        string[] keys = [.. new CrissCrossMauiLightTheme().Keys];
        var checks = PropertyCheck.Holds(Gen.OneOf(keys), static key => new CrissCrossMauiLightTheme()[key] is Color);

        await Assert.That(checks).IsGreaterThan(0);
    }
}
