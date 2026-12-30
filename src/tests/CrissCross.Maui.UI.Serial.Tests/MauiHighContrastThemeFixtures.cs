// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiThemeDictionaries;

namespace CrissCross.Maui.UI.Tests;

/// <summary>The setup the maui high contrast theme tests share.</summary>
internal static class MauiHighContrastThemeFixtures
{
    /// <summary>Verifies exactly one concrete MAUI theme override is active.</summary>
    /// <typeparam name="T">The expected concrete MAUI theme resource dictionary type.</typeparam>
    /// <param name="resources">The resources to inspect.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    internal static async Task AssertHasTheme<T>(ResourceDictionary resources)
        where T : ResourceDictionary
    {
        await Assert.That(CountDictionaries<CrissCrossMauiUi>(resources)).IsEqualTo(1);
        await Assert.That(CountDictionaries<T>(resources)).IsEqualTo(1);
        await Assert.That(CountDictionaries<CrissCrossMauiLightTheme>(resources)
            + CountDictionaries<CrissCrossMauiDarkTheme>(resources)
            + CountDictionaries<CrissCrossMauiHighContrastTheme>(resources)).IsEqualTo(1);
    }
}
