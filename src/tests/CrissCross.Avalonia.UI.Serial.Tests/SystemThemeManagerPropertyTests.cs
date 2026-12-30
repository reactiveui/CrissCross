// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
using Avalonia.Platform;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Appearance;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Appearance;
#endif
using static CrissCross.Avalonia.UI.Tests.AppearancePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>SystemThemeManager</c>.</summary>
public sealed partial class SystemThemeManagerPropertyTests
{
    /// <summary>Checks a reported theme is classified and mapped to an application theme.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task SystemTheme_IsClassified()
    {
        var theme = ApplicationThemeManager.GetAppTheme();
        try
        {
            SystemThemeManager.UpdateSystemThemeCache();
            Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(IsClassified, threads: 1);
            await Assert.That(Enum.GetValues<SystemTheme>()).Contains(SystemThemeManager.GetSystemTheme());
        }
        finally
        {
            SystemThemeManager.UpdateSystemThemeCache();
            ApplicationThemeManager.Apply(theme);
        }
    }
}
