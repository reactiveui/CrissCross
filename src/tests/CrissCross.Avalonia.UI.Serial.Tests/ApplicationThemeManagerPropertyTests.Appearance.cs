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

/// <summary>Tests for <c>ApplicationThemeManager</c>.</summary>
public sealed partial class ApplicationThemeManagerPropertyTests
{
    /// <summary>Checks applying themes and accents through the manager and the service.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ThemeAndAccent_FollowAModel()
    {
        var theme = ApplicationThemeManager.GetAppTheme();
        var accent = ApplicationThemeManager.AccentColor;
        try
        {
            var step = Gen.Select(Gen.Int[0, Kinds - 1], Gen.Enum<ApplicationTheme>(), Gen.UInt, Drawn.Of);
            step.Array[0, Operations].Sample(Follows, threads: 1);
            await Assert.That(Follows([])).IsTrue();
        }
        finally
        {
            ApplicationThemeManager.Apply(theme, accent);
        }
    }
}
