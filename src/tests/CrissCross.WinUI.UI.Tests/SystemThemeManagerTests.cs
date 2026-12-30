// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Appearance;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Appearance;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>SystemThemeManager</c>.</summary>
public sealed class SystemThemeManagerTests
{
    /// <summary>The themes come from the theme file, or from the color settings when the file names none.</summary>
    /// <param name="file">The name of the theme file.</param>
    /// <param name="apps">The setting of the apps.</param>
    /// <param name="system">The setting of the system.</param>
    /// <param name="expected">The theme.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Cultures("en-US", "tr-TR")]
    [Arguments("Dark.theme", null, null, SystemTheme.Dark)]
    [Arguments("BASIC.THEME", 0, 0, SystemTheme.Light)]
    [Arguments("hcwhite.theme", 0, 0, SystemTheme.HCWhite)]
    [Arguments("own.theme", 0, 1, SystemTheme.Dark)]
    [Arguments("", 1, 0, SystemTheme.Light)]
    [Arguments(null, null, 0, SystemTheme.Dark)]
    [Arguments(null, null, 1, SystemTheme.Light)]
    [Arguments(null, null, null, SystemTheme.Light)]
    public async Task ResolveTheme_ReadsTheFileThenTheSettings(string? file, int? apps, int? system, SystemTheme expected)
    {
        var path = file is { Length: > 0 } ? Path.Combine(AppContext.BaseDirectory, "Themes", file) : file;

        await Assert.That(SystemThemeManager.ResolveTheme(path, apps, system)).IsEqualTo(expected);
    }
}
