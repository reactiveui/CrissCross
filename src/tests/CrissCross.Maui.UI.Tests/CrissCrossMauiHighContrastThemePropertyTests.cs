// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Graphics;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the high contrast theme.</summary>
public sealed class CrissCrossMauiHighContrastThemePropertyTests
{
    /// <summary>Checks every color of the light theme resolves in the high contrast theme, and nothing is added.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Keys_MatchTheLightTheme()
    {
        string[] keys = [.. new CrissCrossMauiLightTheme().Keys];
        var checks = PropertyCheck.Holds(Gen.OneOf(keys), key => new CrissCrossMauiHighContrastTheme() is var theme && theme[key] is Color && theme.Count == keys.Length);

        await Assert.That(checks).IsGreaterThan(0);
    }
}
