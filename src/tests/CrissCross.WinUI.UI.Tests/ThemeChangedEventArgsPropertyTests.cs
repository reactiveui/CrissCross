// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Appearance;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Appearance;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>ThemeChangedEventArgs</c>.</summary>
public sealed class ThemeChangedEventArgsPropertyTests
{
    /// <summary>The arguments keep the theme and the accent they were made from.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CurrentApplicationThemeAndSystemAccent_KeepTheArguments() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.Select(Gen.Enum<ApplicationTheme>(), UiValues.AnyColor, Drawn.Of),
            static input =>
            {
                var (theme, accent) = input;
                var args = new ThemeChangedEventArgs(theme, accent);
                return args.CurrentApplicationTheme == theme && args.SystemAccent == accent;
            })).IsGreaterThan(0);
}
