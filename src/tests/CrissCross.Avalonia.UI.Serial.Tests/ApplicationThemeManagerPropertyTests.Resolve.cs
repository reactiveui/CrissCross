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

/// <summary>Tests for <c>ApplicationThemeManager</c>.</summary>
public sealed partial class ApplicationThemeManagerPropertyTests
{
    /// <summary>Checks only a state with no theme takes the theme of the application.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Resolve_ReadsTheThemeOnlyWhenThereIsNone() =>
        await Assert.That(static () => Gen.Select(Gen.Enum<ApplicationTheme>(), Gen.UInt, Drawn.Of).Sample(static (theme, accent) =>
        {
            ApplicationThemeState state = new(theme, Color.FromUInt32(accent));
            var resolved = ApplicationThemeManager.Resolve(state, null);
            var expected = theme == ApplicationTheme.Unknown ? ApplicationTheme.Light : theme;
            return resolved.Theme == expected && resolved.AccentColor == state.AccentColor;
        })).ThrowsNothing();
}
