// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using CsCheck;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Interop;
using CrissCross.Reactive.WPF.UI.Win32;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Interop;
using CrissCross.WPF.UI.Win32;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>SystemThemeManager</c>.</summary>
public sealed class SystemThemeManagerPropertyTests
{
    /// <summary>Values the registry can hold for the theme file.</summary>
    private static readonly object?[] ThemeFiles = [null, string.Empty, 1, "custom.theme", Path.Combine(Path.GetTempPath(), "Themes", "dark.theme")];

    /// <summary>Values the registry can hold for a color setting.</summary>
    private static readonly object?[] Settings = [null, 0, 1, "0"];

    /// <summary>Verifies the theme file decides, and the color settings only when it names no theme.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ResolveSystemTheme_UsesTheFileThenTheSettings() =>
        await Assert.That(static () => Gen.Select(
            Gen.Int[0, ThemeFiles.Length - 1],
            Gen.Int[0, Settings.Length - 1],
            Gen.Int[0, Settings.Length - 1],
            Drawn.Of).Sample(static (fileIndex, appsIndex, systemIndex) =>
        {
            var file = ThemeFiles[fileIndex];
            var apps = Settings[appsIndex];
            var system = Settings[systemIndex];
            var fromFile = file is string { Length: > 0 } path
                ? SystemThemeManager.GetThemeFromPath(path)
                : SystemTheme.Unknown;
            var expected = fromFile == SystemTheme.Unknown ? SystemThemeManager.GetThemeFromSettings(apps, system) : fromFile;
            return SystemThemeManager.ResolveSystemTheme(file, apps, system) == expected;
        })).ThrowsNothing();
}
