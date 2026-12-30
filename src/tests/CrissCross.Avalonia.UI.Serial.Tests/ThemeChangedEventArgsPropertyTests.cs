// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
#else
using CrissCross.Avalonia.UI.Appearance;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ThemeChangedEventArgs</c>.</summary>
public sealed class ThemeChangedEventArgsPropertyTests
{
    /// <summary>Checks the theme and accent colour given are kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CurrentThemeAndAccentColor_AreKept() =>
        await Assert.That(static () => Gen.Select(Gen.Enum<ApplicationTheme>(), Gen.UInt, Drawn.Of).Sample(static (theme, raw) =>
        {
            var colour = Color.FromUInt32(raw);
            ThemeChangedEventArgs args = new(theme, colour);
            return args.CurrentTheme == theme && args.AccentColor == colour;
        })).ThrowsNothing();
}
