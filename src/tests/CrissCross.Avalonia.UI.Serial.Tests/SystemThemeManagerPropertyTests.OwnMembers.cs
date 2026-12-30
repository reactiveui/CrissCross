// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
#else
using CrissCross.Avalonia.UI.Appearance;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>SystemThemeManager</c>.</summary>
public sealed partial class SystemThemeManagerPropertyTests
{
    /// <summary>Checks each question about the system theme agrees with the theme read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task IsDarkAndIsLightAndIsHighContrast_AgreeWithTheSystemTheme() =>
        await Assert.That(static () => Gen.Int[0, Registration.Greatest].Sample(
            static _ =>
            {
                var theme = SystemThemeManager.GetSystemTheme();
                return SystemThemeManager.IsDark() == SystemThemeManager.IsDark(theme)
                    && SystemThemeManager.IsLight() == SystemThemeManager.IsLight(theme)
                    && SystemThemeManager.IsHighContrast() == SystemThemeManager.IsHighContrast(theme);
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
