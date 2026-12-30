// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
#else
using CrissCross.Avalonia.UI.Appearance;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the data of a theme change.</summary>
public sealed class ThemeChangedEventArgsTests
{
    /// <summary>Checks the theme and accent color are kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_KeepsBothValues()
    {
        var changed = new ThemeChangedEventArgs(ApplicationTheme.Dark, Colors.CornflowerBlue);

        await Assert.That(changed.CurrentTheme).IsEqualTo(ApplicationTheme.Dark);
        await Assert.That(changed.AccentColor).IsEqualTo(Colors.CornflowerBlue);
    }
}
