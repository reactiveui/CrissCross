// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using ApplicationThemeManager = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationThemeManager;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ApplicationThemeManager = CrissCross.WinUI.UI.Appearance.ApplicationThemeManager;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>ApplicationThemeManager</c>.</summary>
public sealed class ApplicationThemeManagerPropertyTests
{
    /// <summary>Applying the system theme leaves the application on the theme that matches Windows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplySystemTheme_TakesTheThemeOfWindows() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Bool.Nullable(),
            static (_, accent) =>
            {
                if (accent is { } updateAccent)
                {
                    ApplicationThemeManager.ApplySystemTheme(updateAccent);
                }
                else
                {
                    ApplicationThemeManager.ApplySystemTheme();
                }

                var applied = ApplicationThemeManager.GetAppTheme();
                ApplicationThemeManager.ApplySystemTheme();
                return ApplicationThemeManager.GetAppTheme() == applied && ApplicationThemeManager.IsAppMatchesSystem();
            })).IsTrue();
}
