// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Styling;
using CrissCross.Avalonia.UI.Appearance;
using static CrissCross.Avalonia.UI.Tests.GalleryPageViewFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ApplicationThemeManager</c>.</summary>
public sealed partial class ApplicationThemeManagerTests
{
    /// <summary>Verifies every gallery page can initialize with the dark variant requested.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GalleryPages_WhenDarkThemeIsRequested_Initialize() => AssertPagesInitializeAsync(ThemeVariant.Dark);

    /// <summary>Verifies every gallery page can initialize with the light variant requested.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GalleryPages_WhenLightThemeIsRequested_Initialize() => AssertPagesInitializeAsync(ThemeVariant.Light);

    /// <summary>Verifies every gallery page inherits the custom high contrast variant.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public Task GalleryPages_WhenHighContrastIsRequested_Initialize() => AssertPagesInitializeAsync(ApplicationThemeManager.HighContrastThemeVariant);
}
