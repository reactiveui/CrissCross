// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the combined UI dictionary.</summary>
public sealed class CrissCrossMauiUiPropertyTests
{
    /// <summary>The dictionaries merged by the full UI dictionary.</summary>
    private const int UiDictionaries = 3;

    /// <summary>Checks every light theme color can be found through the combined dictionary.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThemeColors_Resolve()
    {
        string[] keys = [.. new CrissCrossMauiLightTheme().Keys];
        var checks = PropertyCheck.Holds(Gen.OneOf(keys), static key => new CrissCrossMauiUi() is var ui && ui.TryGetValue(key, out _) && ui.MergedDictionaries.Count == UiDictionaries);

        await Assert.That(checks).IsGreaterThan(0);
    }
}
