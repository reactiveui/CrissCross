// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.UI.Tests;

/// <summary>The setup the maui gallery command tests share.</summary>
internal static class MauiGalleryCommandFixtures
{
    /// <summary>Gets the explicit and system theme transitions exercised by the gallery.</summary>
    internal static IReadOnlyList<ThemeChoice> ThemeChoices => [ThemeChoice.HighContrast, ThemeChoice.Light, ThemeChoice.Dark, ThemeChoice.System];
}
