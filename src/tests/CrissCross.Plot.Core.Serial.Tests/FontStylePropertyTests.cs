// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>FontStyle</c>.</summary>
[TestExecutor<FontSettingsExecutor>]
public sealed class FontStylePropertyTests
{
    /// <summary>The largest font size drawn.</summary>
    private const int Most = 30;

    /// <summary>Checks fonts always give a typeface, even when a resolver offers none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontStyles_AlwaysFindATypeface()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, Most], static size =>
        {
            using var plot = new Plot();
            var before = Fonts.Default;
            var typeface = plot.Font.Set($"no font is called {size}");
            Fonts.Default = before;
            return typeface is not null && typeface.FamilyName.Length > 0;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
