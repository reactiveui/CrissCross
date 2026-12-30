// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Appearance;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Appearance;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>ThemeChangedEventArgs</c>.</summary>
public sealed class ThemeChangedEventArgsTests
{
    /// <summary>The event data reports what it was made with.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task EventDataAndRegistrations_ReportTheirParts()
    {
        var theme = new ThemeChangedEventArgs(ApplicationTheme.Dark, default);

        await Assert.That(theme.CurrentApplicationTheme).IsEqualTo(ApplicationTheme.Dark);
        await Assert.That(theme.SystemAccent).IsEqualTo(default(Windows.UI.Color));
    }
}
