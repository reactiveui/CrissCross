// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using C = CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Appearance;
using C = CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.ThemeContentPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ApplicationThemeManager</c>.</summary>
public sealed partial class ApplicationThemeManagerPropertyTests
{
    /// <summary>Checks every colour theme defines the same keys and each builds its value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ColourThemes_DefineTheSameKeys()
    {
        var light = Load("Light");
        var dark = Load("Dark");
        var contrast = Load("HighContrast");

        await Assert.That(light.Count).IsGreaterThan(0);
        await Assert.That(dark.Count).IsEqualTo(light.Count);
        await Assert.That(contrast.Count).IsEqualTo(light.Count);

        object[] keys = [.. light.Keys];
        Gen.Int[0, keys.Length - 1].Sample(
            index => Builds(light, keys[index]) && Builds(dark, keys[index]) && Builds(contrast, keys[index]),
            iter: keys.Length * Most * Most,
            threads: 1);

        foreach (var key in keys)
        {
            await Assert.That(Builds(light, key) && Builds(dark, key) && Builds(contrast, key)).IsTrue();
        }
    }
}
