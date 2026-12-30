// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using ApplicationAccentColorManager = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationAccentColorManager;
using ApplicationThemeManager = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationThemeManager;
using SystemThemeManager = CrissCross.Reactive.WinUI.UI.Appearance.SystemThemeManager;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ApplicationAccentColorManager = CrissCross.WinUI.UI.Appearance.ApplicationAccentColorManager;
using ApplicationThemeManager = CrissCross.WinUI.UI.Appearance.ApplicationThemeManager;
using SystemThemeManager = CrissCross.WinUI.UI.Appearance.SystemThemeManager;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>SystemThemeManager</c>.</summary>
public sealed class SystemThemeManagerPropertyTests
{
    /// <summary>The cached theme is the current one after any number of updates, and the glass color follows Windows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdateSystemThemeCacheAndGetCachedSystemThemeAndGlassColor_FollowWindows() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Int[1, 3],
            static (_, updates) =>
            {
                for (var index = 0; index < updates; index++)
                {
                    SystemThemeManager.UpdateSystemThemeCache();
                }

                return SystemThemeManager.GetCachedSystemTheme() == ApplicationThemeManager.GetSystemTheme()
                    && SystemThemeManager.GlassColor == ApplicationAccentColorManager.GetColorizationColor()
                    && ApplicationThemeManager.IsSystemHighContrast() == new Windows.UI.ViewManagement.AccessibilitySettings().HighContrast;
            })).IsTrue();
}
