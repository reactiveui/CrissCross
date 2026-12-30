// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
#else
using CrissCross.WPF.UI.Appearance;
#endif
using Color = System.Windows.Media.Color;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of <see cref="ThemeChangedEventArgs"/>.</summary>
public sealed class ThemeChangedEventArgsPropertyTests
{
    /// <summary>The theme and the accent colour are reported as they were given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThemeAndAccent_AreWhatTheyWereGiven() =>
        await Assert.That(static () => Gen.Select(Gen.Enum<ApplicationTheme>(), Gen.Byte, Gen.Byte, Gen.Byte, Drawn.Of).Sample(static (theme, red, green, blue) =>
        {
            var accent = Color.FromRgb(red, green, blue);
            ThemeChangedEventArgs args = new(theme, accent);
            return args.CurrentApplicationTheme == theme && args.SystemAccent == accent;
        })).ThrowsNothing();
}
