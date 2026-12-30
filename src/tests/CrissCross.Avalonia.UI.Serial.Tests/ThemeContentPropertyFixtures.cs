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

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the theme content tests share.</summary>
internal static class ThemeContentPropertyFixtures
{
    /// <summary>The number of samples of the properties which show a window.</summary>
    internal const int Samples = 30;

    /// <summary>The most items.</summary>
    internal const int Most = 3;

#if REACTIVELIST_REACTIVE
    /// <summary>The assembly holding the themes.</summary>
    internal const string Library = "avares://CrissCross.Avalonia.UI.Reactive/Resources/Theme/";
#else
    /// <summary>The assembly holding the themes.</summary>
    internal const string Library = "avares://CrissCross.Avalonia.UI/Resources/Theme/";
#endif

    /// <summary>Words of one to six letters.</summary>
    internal static readonly Gen<string[]> Words = Gen.String[Gen.Char['a', 'z'], 1, 6].Array[1, Most];

    /// <summary>Loads one colour theme.</summary>
    /// <param name="name">The theme.</param>
    /// <returns>Its resources.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static ResourceDictionary Load(string name) => (ResourceDictionary)AvaloniaXamlLoader.Load(new($"{Library}{name}.axaml"));

    /// <summary>Builds one resource.</summary>
    /// <param name="resources">The theme.</param>
    /// <param name="key">The key.</param>
    /// <returns><see langword="true"/> when it has a value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool Builds(ResourceDictionary resources, object key) => resources.TryGetResource(key, null, out var value) && value is not null;

    /// <summary>Shows a control in a theme and reads the texts drawn.</summary>
    /// <param name="control">The control.</param>
    /// <param name="variant">Which theme.</param>
    /// <returns>Each visible text.</returns>
    internal static HashSet<string> Texts(Control control, int variant)
    {
        ThemeVariant[] variants = [ThemeVariant.Light, ThemeVariant.Dark, ApplicationThemeManager.HighContrastThemeVariant];
        using ControlHost host = new(control);
        host.Window.RequestedThemeVariant = variants[variant];
        host.Window.UpdateLayout();
        HashSet<string> texts = [with(StringComparer.Ordinal)];
        foreach (var visual in control.GetVisualDescendants())
        {
            if (visual is TextBlock { Text: { } text, IsEffectivelyVisible: true })
            {
                _ = texts.Add(text);
            }
        }

        return texts;
    }
}
